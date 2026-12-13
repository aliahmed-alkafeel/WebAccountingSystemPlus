using AccountingSystem.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using NLog.Filters;
using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.BillDTOs;
using WebAccountingSystem.Server.Validators;

namespace WebAccountingSystem.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TokenController : ControllerBase
    {
        private readonly IAuthService _authService;

        public TokenController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RequestTokenDto tokenDto
            , [FromServices] IValidator<RequestTokenDto> validator)
        {
            var result = await validator.ValidateAsync(tokenDto, tokenDto.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }
            var newToken = await _authService.RefreshToken(tokenDto);
            return Ok(newToken);
        }
    }
}
