using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Services.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAccountingSystem.Server.DTOs.AccountsTreeDTOs;
using WebAccountingSystem.Server.Validators;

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

        [Authorize(Roles = UserRole.AccessAccountsTree)]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _accountsTreeService.GetAllAccountsAsync(cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = UserRole.AccessAccountsTree)]
        [HttpGet("GetValidParentAccounts")]
        public async Task<IActionResult> GetValidParentAccounts(
            [FromQuery] bool isChildActive,
            CancellationToken cancellationToken)
        {
            return Ok(await _accountsTreeService.GetValidParentAccountsAsync(isChildActive, cancellationToken));
        }

        [Authorize(Roles = UserRole.AccessAccountsTree)]
        [HttpGet("GetPaged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] AccountsTreeFilterDto filter,
            [FromServices] IValidator<AccountsTreeFilterDto> validator)
        {
            var result = await validator.ValidateAsync(filter, filter.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            return Ok(await _accountsTreeService.GetPagedAccountsAsync(filter));
        }

        [Authorize(Roles = UserRole.AccessAccountsTree)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _accountsTreeService.GetAccountByIdAsync(id, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = UserRole.ManageAccountsTree)]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateAccountsTreeDto model,
            [FromServices] IValidator<CreateAccountsTreeDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            var account = await _accountsTreeService.CreateAccountAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
        }

        [Authorize(Roles = UserRole.ManageAccountsTree)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateAccountsTreeDto model,
            [FromServices] IValidator<UpdateAccountsTreeDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (id != Guid.Empty && model.ParentGuid == id)
            {
                result.Errors.Add(new ValidationFailure(nameof(UpdateAccountsTreeDto.ParentGuid),
                    "لا يمكن أن يكون الحساب أباً لنفسه."));
            }

            if (!result.IsValid || id == Guid.Empty)
            {
                return this.InvalidRequest(result, routeId: id);
            }

            await _accountsTreeService.UpdateAccountAsync(id, model);
            return NoContent();
        }

        [Authorize(Roles = UserRole.ManageAccountsTree)]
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
