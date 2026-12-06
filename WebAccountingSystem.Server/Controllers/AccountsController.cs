using AccountingSystem.DTOs;
using AccountingSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAccountingSystem.Server.DTOs.AccountsTreeDTOs;

namespace AccountingSystem.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountsTreeService _accountsTreeService;

        public AccountsController(IAccountsTreeService accountsTreeService)
        {
            _accountsTreeService = accountsTreeService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _accountsTreeService.GetAllAccountsAsync(cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetPaged")]
        public async Task<IActionResult> GetPaged([FromQuery] AccountsTreeFilterDto filter, CancellationToken cancellationToken)
        {
            filter.CancellationToken = cancellationToken;
            return Ok(await _accountsTreeService.GetPagedAccountsAsync(filter));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAccountsTreeDto model)
        {
            var account = await _accountsTreeService.CreateAccountAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateAccountsTreeDto model)
        {
            await _accountsTreeService.UpdateAccountAsync(model);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            await _accountsTreeService.DeleteAccountAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
