using AccountingSystem.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AccountingSystem.Interfaces
{
    public interface IAuthService
    {
        Task<bool> LoginAsync(LoginDto model);
        Task LogoutAsync();
    }
}
