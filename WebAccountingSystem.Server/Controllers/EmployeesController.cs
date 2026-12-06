using AccountingSystem.DTOs;
using AccountingSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAccountingSystem.Server.DTOs.EmployeeDTOs;

namespace AccountingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _employeeService.GetAllEmployeesAsync(cancellationToken);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetPaged")]
        public async Task<IActionResult> GetPaged([FromQuery] EmployeeFilterDto filter, CancellationToken cancellationToken)
        {
            filter.CancellationToken = cancellationToken;
            return Ok(await _employeeService.GetPagedEmployeesAsync(filter));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _employeeService.GetEmployeeByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeDto model)
        {
            var employee = await _employeeService.CreateEmployeeAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateEmployeeDto model)
        {
            await _employeeService.UpdateEmployeeAsync(model);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            await _employeeService.DeleteEmployeeAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
