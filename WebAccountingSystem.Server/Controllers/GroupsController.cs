using AccountingSystem.DTOs;
using AccountingSystem.Entities;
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

        [Authorize(Roles = UserRole.AccessGroups)]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _groupService.GetAllGroupsAsync(cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = UserRole.AccessGroups)]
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

        [Authorize(Roles = UserRole.AccessGroups)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _groupService.GetGroupByIdAsync(id, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = UserRole.ManageGroups)]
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

        [Authorize(Roles = UserRole.ManageGroups)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateGroupDto model,
            [FromServices] IValidator<UpdateGroupDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid || id == Guid.Empty)
            {
                return this.InvalidRequest(result, routeId: id);
            }

            await _groupService.UpdateGroupAsync(id, model);
            return NoContent();
        }

        [Authorize(Roles = UserRole.ManageGroups)]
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
