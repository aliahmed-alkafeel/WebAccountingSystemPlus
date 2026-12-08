using AccountingSystem.DTOs;
using AccountingSystem.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAccountingSystem.Server.DTOs.GroupDTOs;
using WebAccountingSystem.Server.Validators;

namespace AccountingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GroupsController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupsController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _groupService.GetAllGroupsAsync(cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetPaged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] GroupFilterDto filter,
            [FromServices] IValidator<GroupFilterDto> validator)
        {
            var result = await validator.ValidateAsync(filter, filter.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            return Ok(await _groupService.GetPagedGroupsAsync(filter));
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
            [FromBody] CreateGroupDto model,
            [FromServices] IValidator<CreateGroupDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            var group = await _groupService.CreateGroupAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = group.Id }, group);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateGroupDto model,
            [FromServices] IValidator<UpdateGroupDto> validator)
        {
            var result = await validator.ValidateUpdateAsync(model, id);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            await _groupService.UpdateGroupAsync(model);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            await _groupService.DeleteGroupAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
