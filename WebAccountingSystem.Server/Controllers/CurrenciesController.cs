using AccountingSystem.DTOs;
using AccountingSystem.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAccountingSystem.Server.DTOs.CurrencyDTOs;
using WebAccountingSystem.Server.Validators;

namespace AccountingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CurrenciesController : ControllerBase
    {
        private readonly ICurrencyService _currencyService;

        public CurrenciesController(ICurrencyService currencyService)
        {
            _currencyService = currencyService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _currencyService.GetAllCurrenciesAsync(cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetPaged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] CurrencyFilterDto filter,
            [FromServices] IValidator<CurrencyFilterDto> validator)
        {
            var result = await validator.ValidateAsync(filter, filter.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            return Ok(await _currencyService.GetPagedCurrenciesAsync(filter));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateCurrencyDto model,
            [FromServices] IValidator<CreateCurrencyDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            var currency = await _currencyService.CreateCurrencyAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = currency.Id }, currency);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateCurrencyDto model,
            [FromServices] IValidator<UpdateCurrencyDto> validator)
        {
            var result = await validator.ValidateUpdateAsync(model, id);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            await _currencyService.UpdateCurrencyAsync(model);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            await _currencyService.DeleteCurrencyAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
