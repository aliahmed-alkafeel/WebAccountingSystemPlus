using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Exceptions.NotFound;
using AccountingSystem.Interfaces;
using AccountingSystem.Repositories.Interfaces;
using AccountingSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.Entities.ConfigurationModels;
using WebAccountingSystem.Server.Exceptions.BadRequest;

namespace AccountingSystem.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<Employee> _userManager;
        private readonly JwtConfiguration _jwtConfiguration;
        private Employee? _employee;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggerManager _logger;
        public AuthService(
            UserManager<Employee> userManager,
            IOptionsMonitor<JwtConfiguration> configuration,
            IUnitOfWork unitOfWork,
            ILoggerManager logger)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _jwtConfiguration = configuration.Get("JwtSettings2");
        }

        public async Task<bool> ValidateUser(LoginDto loginViewModel)
        {
            _employee = await _userManager.FindByNameAsync(loginViewModel.UserName);
            var result = (_employee != null
                && await _userManager.CheckPasswordAsync(_employee, loginViewModel.Password)
                && !_employee.IsDeleted
                && (_employee.EmployeeEndingDate == null || _employee.EmployeeEndingDate > DateTime.Now));
            if (!result)
            {
                _logger.LogWarn($"AuthService: LoginAsync failed for user {loginViewModel.UserName}.");
                return false;
            }
            return result;
        }
        public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken)
        {
            _logger.LogDebug("AuthService: LogoutAsync started.");

            var hashedToken = HashRefreshToken(refreshToken);

            var employee = await _userManager.Users
                .SingleOrDefaultAsync(x => x.RefreshToken == hashedToken, cancellationToken);

            if (employee == null)
            {
            _logger.LogWarn("AuthService: User have not logged in try to logout.");
            return;
            }
            employee.RefreshToken = null;
            employee.RefreshTokenExpiryTime = DateTime.MinValue;
            var result = await _userManager.UpdateAsync(employee);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Failed to clear refresh token.");
            }
            _logger.LogInfo("AuthService: User logged out successfully.");
        }
        public async Task<TokenDto> CreateToken(bool populateExp)
        {
            var signinCredentials = GetSigningCredentials();
            var claims = await GetClaims();
            var tokenOptions = GenerateTokenOptions(signinCredentials, claims);

            var refreshToken = GenerateRefreshToken();
            _employee!.RefreshToken = HashRefreshToken(refreshToken);
            if (populateExp)
            {
                _employee.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);
            }
            var result = await _userManager.UpdateAsync(_employee);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Failed to save refresh token.");
            }

            var accessToken = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
            return new TokenDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                RefreshTokenExpiryTime = _employee.RefreshTokenExpiryTime
            };
        }
        private SigningCredentials GetSigningCredentials()
        {
            var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("SECRET")!);
            var secret = new SymmetricSecurityKey(key);
            return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
        }
        private async Task<List<Claim>> GetClaims()
        {
            var group = await _unitOfWork.Repository<Group>()
                .NoTrackingSelect()
                .Include(g => g.GroupRoles.Where(gr =>
                    !gr.IsDeleted && !gr.Role.IsDeleted))
                .ThenInclude(gr => gr.Role)
                .FirstOrDefaultAsync(g =>
                    g.Id == _employee!.GroupGuid && !g.IsDeleted);

            if (group is null)
                throw new GroupNotFoundException(_employee!.GroupGuid);

            var claims = new List<Claim> {
                new Claim(JwtRegisteredClaimNames.Sub, _employee!.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, _employee.UserName!),
                new Claim("fullName", $"{_employee.FirstName} {_employee.LastName}"),
                new Claim("group", group.GroupName)
            };

            var roles = group.GroupRoles
                .Select(gr => gr.Role.RoleName)
                .Distinct();

            claims.AddRange(roles.Select(role =>
                new Claim("role", role)));

            return claims;
        }
        private JwtSecurityToken GenerateTokenOptions(SigningCredentials signingCredentials, List<Claim> claims)
        {
            var tokenOptions = new JwtSecurityToken(
                issuer: _jwtConfiguration.ValidIssuer,
                audience: _jwtConfiguration.ValidAudience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(_jwtConfiguration.expiresInMinutes)),
                signingCredentials: signingCredentials
                );
            return tokenOptions;
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }
        //private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        //{
        //    var jwtSettings = _configuration.GetSection("JwtSettings");
        //    var tokenValidationParameters = new TokenValidationParameters
        //    {
        //        ValidateIssuer = true,
        //        ValidateAudience = true,
        //        ValidateIssuerSigningKey = true,
        //        IssuerSigningKey = new SymmetricSecurityKey
        //        (Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("SECRET")!)),
        //        ValidateLifetime = false,
        //        ValidIssuer = jwtSettings["validIssuer"],
        //        ValidAudience = jwtSettings["validAudience"],
        //    };
        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var principal = tokenHandler.ValidateToken
        //        (token, tokenValidationParameters, out SecurityToken securityToken);
        //    var jwtSecurityToken = securityToken as JwtSecurityToken;
        //    if(jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(
        //        SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        //    {
        //        _logger.LogWarn("AuthService: Invalid token.");
        //        throw new SecurityTokenException("Invalid token");
        //    }
        //    return principal;
        //}

        public async Task<TokenDto> RefreshToken(string refreshToken, CancellationToken cancellationToken)
        {
            var hashedToken = HashRefreshToken(refreshToken);
            var employee = await _userManager.Users
                .SingleOrDefaultAsync(x => x.RefreshToken == hashedToken, cancellationToken);
            if (employee == null ||
                employee.IsDeleted ||
                employee.EmployeeEndingDate <= DateTime.Now ||
                employee.RefreshTokenExpiryTime <= DateTime.Now)
            {
                _logger.LogWarn("AuthService: Invalid or expired refresh token.");
                throw new RefreshTokenBadRequest();
            }
            _employee = employee;
            return await CreateToken(populateExp: false);
        }
        private string HashRefreshToken(string token)
        {
            var bytes = Encoding.UTF8.GetBytes(token);
            var hash = SHA256.HashData(bytes);

            return Convert.ToHexString(hash);
        }


        
    }
}
