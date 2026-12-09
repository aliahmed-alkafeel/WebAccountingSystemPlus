using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAccountingSystem.Server.DTOs.EmployeeDTOs;
using WebAccountingSystem.Server.Validators;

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

        [Authorize(Roles = UserRole.AccessEmployees)]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _employeeService.GetAllEmployeesAsync(cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = UserRole.AccessEmployees)]
        [HttpGet("GetPaged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] EmployeeFilterDto filter,
            [FromServices] IValidator<EmployeeFilterDto> validator)
        {
            var result = await validator.ValidateAsync(filter, filter.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            return Ok(await _employeeService.GetPagedEmployeesAsync(filter));
        }

        [Authorize(Roles = UserRole.AccessEmployees)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _employeeService.GetEmployeeByIdAsync(id);
            return Ok(result);
        }

        //[Authorize(Roles = UserRole.ManageEmployees)]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateEmployeeDto model,
            [FromServices] IValidator<CreateEmployeeDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            var employee = await _employeeService.CreateEmployeeAsync(model);
            if(employee == null)
            {
                return BadRequest("تعذر إنشاء الموظف.");
            }
            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
        }

        //[Authorize(Roles = UserRole.ManageEmployees)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateEmployeeDto model,
            [FromServices] IValidator<UpdateEmployeeDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid || id == Guid.Empty)
            {
                return this.InvalidRequest(result, routeId: id);
            }

            await _employeeService.UpdateEmployeeAsync(id, model);
            return NoContent();
        }

        [Authorize(Roles = UserRole.ManageEmployees)]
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
