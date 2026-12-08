
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using AccountingSystem.Interfaces;
using AccountingSystem.Repositories.Interfaces;
using AccountingSystem.Entities;
using AccountingSystem.Exceptions.NotFound;
using AccountingSystem.DTOs;
using AccountingSystem.Services.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AccountingSystem.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<Employee> _userManager;
        private readonly IPasswordHasher<Employee> _passwordHasher;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILoggerManager _logger;
        public AuthService(
            IUnitOfWork unitOfWork,
            UserManager<Employee> userManager,
            IPasswordHasher<Employee> passwordHasher,
            IHttpContextAccessor httpContextAccessor,
            ILoggerManager logger)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _passwordHasher = passwordHasher;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task<bool> LoginAsync(LoginDto loginViewModel)
        {
            _logger.LogDebug("AuthService: LoginAsync started.");

            var employee = await _unitOfWork.Repository<Employee>().NoTrackingSelect()
                .Include(e => e.Group)
                .Where(e => e.Group != null && !e.Group.IsDeleted)
                .FirstOrDefaultAsync(e => e.UserName == loginViewModel.UserName, loginViewModel.CancellationToken);

            if (employee is null)
            {
                _logger.LogWarn("AuthService: Login failed for the supplied credentials.");
                return false;
            }

            if (employee.EmployeeEndingDate.HasValue)
            {
                _logger.LogWarn($"AuthService: Login failed because employee with ID {employee.Id} is no longer active.");
                return false;
            }

            var result = _passwordHasher.VerifyHashedPassword(employee, employee.PasswordHash, loginViewModel.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                _logger.LogWarn($"AuthService: Login failed for employee with ID {employee.Id} due to invalid credentials.");
                return false;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
                new Claim(ClaimTypes.Name, employee.UserName),
            };

            var group = await _unitOfWork.Repository<Group>().
                NoTrackingSelect().
                Include(g => g.GroupRoles.Where(gr => !gr.IsDeleted))
                .ThenInclude(gr => gr.Role)
                .FirstOrDefaultAsync(g => g.Id == employee.GroupGuid, loginViewModel.CancellationToken);

            if (group is null)
            {
                _logger.LogWarn($"AuthService: Login failed because the group for employee with ID {employee.Id} was not found.");
                throw new GroupNotFoundException(employee.GroupGuid);
            }

            claims.AddRange(group.GroupRoles.Select(role => new Claim(ClaimTypes.Role, role.Role.RoleName.ToString())));

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            var properties = new AuthenticationProperties { IsPersistent = loginViewModel.RememberMe };

            await _httpContextAccessor.HttpContext!.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);

            _logger.LogInfo($"AuthService: Employee with ID {employee.Id} logged in successfully.");
            return true;
        }

        public async Task LogoutAsync()
        {
            _logger.LogDebug("AuthService: LogoutAsync started.");

            await _httpContextAccessor.HttpContext!.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            _logger.LogInfo("AuthService: User logged out successfully.");
        }
    }
}
