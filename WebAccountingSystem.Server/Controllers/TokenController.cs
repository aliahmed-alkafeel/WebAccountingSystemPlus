using AccountingSystem.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using NLog.Filters;
using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.BillDTOs;
using WebAccountingSystem.Server.Extensions;
using WebAccountingSystem.Server.Filters;
using WebAccountingSystem.Server.Validators;

namespace WebAccountingSystem.Server.Controllers
{
    [ApiController]
    [ServiceFilter(typeof(ValidateOriginFilter))]
    [Route("api/[controller]")]
    public class TokenController : ControllerBase
    {
        private readonly IAuthService _authService;

        public TokenController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken(CancellationToken cancellationToken)
        {
            var refreshToken = Request.GetRefreshTokenCookie();
            if (string.IsNullOrEmpty(refreshToken)) return Unauthorized();
            var newToken = await _authService.RefreshToken(refreshToken, cancellationToken);
            Response.SetRefreshTokenCookie(newToken);           
            Response.Headers["Cache-Control"] = "no-store";
            return Ok(new {
                accessToken = newToken.AccessToken
            });
        }
    }
}
