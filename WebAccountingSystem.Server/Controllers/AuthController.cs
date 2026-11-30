using AccountingSystem.DTOs;
using AccountingSystem.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AccountingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model, CancellationToken cancellationToken)
        {
            model.CancellationToken = cancellationToken;
            if (!await _authService.LoginAsync(model))
            {
                return Unauthorized();
            }

            return NoContent();
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            throw new NotImplementedException();
        }
    }
}
