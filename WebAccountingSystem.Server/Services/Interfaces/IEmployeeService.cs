using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.EmployeeDTOs;

namespace AccountingSystem.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllEmployeesAsync(CancellationToken cancellationToken = default);
        Task<PagedResultDto<EmployeeDto, EmployeeFilterDto>> GetPagedEmployeesAsync(EmployeeFilterDto filter);
        Task<EmployeeDto> GetEmployeeByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto model);
        Task<EmployeeDto> UpdateEmployeeAsync(Guid id, UpdateEmployeeDto model);
        Task<EmployeeDto> DeleteEmployeeAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
