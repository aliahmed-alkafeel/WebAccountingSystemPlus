using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAccountingSystem.Server.DTOs.BillDTOs;
using WebAccountingSystem.Server.Validators;

namespace AccountingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BillsController : ControllerBase
    {
        private readonly IBillService _billService;

        public BillsController(IBillService billService)
        {
            _billService = billService;
        }

        [Authorize(Roles = UserRole.AccessBills)]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _billService.GetAllBillsAsync(cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = UserRole.AccessBills)]
        [HttpGet("GetPaged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] BillFilterDto filter,
            [FromServices] IValidator<BillFilterDto> validator)
        {
            var result = await validator.ValidateAsync(filter, filter.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            return Ok(await _billService.GetPagedBillsAsync(filter));
        }

        [Authorize(Roles = UserRole.AccessBills)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _billService.GetBillByIdAsync(id, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = UserRole.AccessBills)]
        [HttpGet("number/{billNumber:int:min(1)}")]
        public async Task<IActionResult> GetByNumber(
            [FromRoute] int billNumber,
            CancellationToken cancellationToken)
        {
            var bill = await _billService.GetBillByNumberAsync(billNumber, cancellationToken);
            return bill == null ? NotFound() : Ok(bill);
        }

        [Authorize(Roles = UserRole.AccessBills)]
        [HttpGet("browse")]
        public async Task<IActionResult> Browse(
            [FromQuery] Guid? currentId,
            [FromQuery] bool next,
            CancellationToken cancellationToken)
        {
            var bill = await _billService.BrowseBillsAsync(currentId, next, cancellationToken);
            return bill == null ? NoContent() : Ok(bill);
        }

        [Authorize(Roles = UserRole.ManageBills)]
        [HttpGet("next-number")]
        public async Task<IActionResult> GetNextNumber(CancellationToken cancellationToken)
        {
            return Ok(await _billService.GetNextBillNumberAsync(cancellationToken));
        }

        [Authorize(Roles = UserRole.ManageBills)]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateBillDto model,
            [FromServices] IValidator<CreateBillDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            var bill = await _billService.CreateBillAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = bill.Id }, bill);
        }

        [Authorize(Roles = UserRole.ManageBills)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateBillDto model,
            [FromServices] IValidator<UpdateBillDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid || id == Guid.Empty)
            {
                return this.InvalidRequest(result, routeId: id);
            }

            await _billService.UpdateBillAsync(id, model);
            return NoContent();
        }

        [Authorize(Roles = UserRole.ManageBills)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            await _billService.DeleteBillAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
