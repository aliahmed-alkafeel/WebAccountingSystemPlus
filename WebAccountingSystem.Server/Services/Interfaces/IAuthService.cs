using AccountingSystem.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AccountingSystem.Interfaces
{
    public interface IAuthService
    {
        Task<bool> ValidateUser(LoginDto loginViewModel);
        Task<string> CreateToken();
        Task LogoutAsync();
    }
}
