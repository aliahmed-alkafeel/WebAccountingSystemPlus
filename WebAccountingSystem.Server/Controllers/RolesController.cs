using AccountingSystem.Entities;
using AccountingSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AccountingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public RolesController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        [Authorize(Roles = UserRole.ManageGroups)]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await _groupService.GetAllRolesAsync(cancellationToken));
        }
    }
}
