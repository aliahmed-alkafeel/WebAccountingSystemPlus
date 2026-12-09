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
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AccountingSystem.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<Employee> _userManager;
        private readonly IConfiguration _configuration;
        private Employee? _employee;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILoggerManager _logger;
        public AuthService(
            UserManager<Employee> userManager,
            IConfiguration configuration,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            ILoggerManager logger)
        {
            _userManager = userManager;
            _configuration = configuration;
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task<bool> ValidateUser(LoginDto loginViewModel)
        {
            _employee = await _userManager.FindByNameAsync(loginViewModel.UserName);
            var result = (_employee != null
                && await _userManager.CheckPasswordAsync(_employee, loginViewModel.Password));
            if (!result)
            {
                _logger.LogWarn($"AuthService: LoginAsync failed for user {loginViewModel.UserName}.");
                return false;
            }
            return result;
        }
        public async Task LogoutAsync()
        {
            _logger.LogDebug("AuthService: LogoutAsync started.");
            
            await _httpContextAccessor.HttpContext!.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            _logger.LogInfo("AuthService: User logged out successfully.");
        }
        public async Task<string> CreateToken()
        {
            var signinCredentials = GetSigningCredentials();
            var claims = await GetClaims();
            var tokenOptions = GenerateTokenOptions(signinCredentials, claims);
            return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        }
        private SigningCredentials GetSigningCredentials()
        {
            var key = Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("SECRET")!);
            var secret = new SymmetricSecurityKey(key);
            return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
        }
        private async Task<List<Claim>> GetClaims()
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, _employee!.UserName!)
            };
            var group = await _unitOfWork.Repository<Group>()
                .NoTrackingSelect()
                .Include(g => g.GroupRoles.Where(gr =>
                    !gr.IsDeleted && !gr.Role.IsDeleted))
                .ThenInclude(gr => gr.Role)
                .FirstOrDefaultAsync(g =>
                    g.Id == _employee.GroupGuid && !g.IsDeleted);

            if (group is null)
                throw new GroupNotFoundException(_employee.GroupGuid);

            var roles = group.GroupRoles.Select(gr => gr.Role.RoleName);

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            return claims;
        }
        private JwtSecurityToken GenerateTokenOptions(SigningCredentials signingCredentials, List<Claim> claims)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var tokenOptions = new JwtSecurityToken(
                issuer: jwtSettings["validIssuer"],
                audience: jwtSettings["validAudience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings["expiresInMinutes"])),
                signingCredentials: signingCredentials
                );
            return tokenOptions;
        }

    }
}
