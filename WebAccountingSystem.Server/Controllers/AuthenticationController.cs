using AccountingSystem.DTOs;
using AccountingSystem.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAccountingSystem.Server.Extensions;
using WebAccountingSystem.Server.Filters;
using WebAccountingSystem.Server.Validators;

namespace AccountingSystem.Controllers
{
    [ApiController]
    [ServiceFilter(typeof(ValidateOriginFilter))]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthenticationController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto model,
            [FromServices] IValidator<LoginDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }
            if (!await _authService.ValidateUser(model)) return Unauthorized();

            var token = await _authService.CreateToken(populateExp: true);
            Response.SetRefreshTokenCookie(token);
            Response.Headers["Cache-Control"] = "no-store";
            return Ok(new
            {
                token.AccessToken
            });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            var refreshToken = Request.GetRefreshTokenCookie();
            if(!string.IsNullOrEmpty(refreshToken))
            {
                await _authService.LogoutAsync(refreshToken, cancellationToken);
            }
            Response.DeleteRefreshTokenCookie();
            return NoContent();
        }
    }
}
