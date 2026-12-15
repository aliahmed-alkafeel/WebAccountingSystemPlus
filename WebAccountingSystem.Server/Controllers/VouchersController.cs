using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAccountingSystem.Server.DTOs.VouchersDTOs;
using WebAccountingSystem.Server.Validators;

namespace AccountingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VouchersController : ControllerBase
    {
        private readonly IVoucherService _voucherService;

        public VouchersController(IVoucherService voucherService)
        {
            _voucherService = voucherService;
        }

        [Authorize(Roles = UserRole.AccessVoucher)]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _voucherService.GetAllVouchersAsync(cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = UserRole.AccessVoucher)]
        [HttpGet("GetPaged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] VoucherFilterDto filter,
            [FromServices] IValidator<VoucherFilterDto> validator)
        {
            var result = await validator.ValidateAsync(filter, filter.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            return Ok(await _voucherService.GetPagedVouchersAsync(filter));
        }

        [Authorize(Roles = UserRole.AccessVoucher)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _voucherService.GetVoucherByIdAsync(id, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = UserRole.ManageVoucher)]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateVoucherDto model,
            [FromServices] IValidator<CreateVoucherDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            var voucher = await _voucherService.CreateVoucherAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = voucher.Id }, voucher);
        }

        [Authorize(Roles = UserRole.ManageVoucher)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateVoucherDto model,
            [FromServices] IValidator<UpdateVoucherDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid || id == Guid.Empty)
            {
                return this.InvalidRequest(result, routeId: id);
            }

            await _voucherService.UpdateVoucherAsync(id, model);
            return NoContent();
        }

        [Authorize(Roles = UserRole.ManageVoucher)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            await _voucherService.DeleteVoucherAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
