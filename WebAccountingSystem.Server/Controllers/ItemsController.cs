using AccountingSystem.DTOs;
using AccountingSystem.Services.Implementations;
using AccountingSystem.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAccountingSystem.Server.DTOs.ItemDTOs;
using WebAccountingSystem.Server.Validators;

namespace AccountingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _itemService;

        public ItemsController(IItemService itemService)
        {
            _itemService = itemService;
        }

        //[Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _itemService.GetAllItemsAsync(cancellationToken);
            return Ok(result);
        }

        [HttpGet("GetPaged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] ItemFilterDto filter,
            [FromServices] IValidator<ItemFilterDto> validator)
        {
            var result = await validator.ValidateAsync(filter, filter.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            var dto = await _itemService.GetPagedItemsAsync(filter);

            return Ok(dto);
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
            [FromBody] CreateItemDto model,
            [FromServices] IValidator<CreateItemDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            var item = await _itemService.CreateItemAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateItemDto model,
            [FromServices] IValidator<UpdateItemDto> validator)
        {
            var result = await validator.ValidateUpdateAsync(model, id);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            await _itemService.UpdateItemAsync(model);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            await _itemService.DeleteItemAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
