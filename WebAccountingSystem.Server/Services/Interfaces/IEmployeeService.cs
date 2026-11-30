using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AccountingSystem.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllEmployeesAsync(CancellationToken cancellationToken = default);
        Task<EmployeeDto> GetEmployeeByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto model);
        Task<EmployeeDto> UpdateEmployeeAsync(UpdateEmployeeDto model);
        Task<EmployeeDto> DeleteEmployeeAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
