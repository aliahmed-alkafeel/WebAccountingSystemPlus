using AccountingSystem.DTOs;
using Microsoft.AspNetCore.Mvc;
using WebAccountingSystem.Server.DTOs;

namespace AccountingSystem.Interfaces
{
    public interface IAuthService
    {
        Task<bool> ValidateUser(LoginDto loginViewModel);
        Task<TokenDto> CreateToken(bool populateExp);
        Task<TokenDto> RefreshToken(RequestTokenDto tokenDto);
        Task LogoutAsync();
    }
}