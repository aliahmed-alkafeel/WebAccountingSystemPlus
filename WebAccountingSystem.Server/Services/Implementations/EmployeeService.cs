using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Exceptions.NotFound;
using AccountingSystem.Repositories.Interfaces;
using AccountingSystem.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.EmployeeDTOs;
using WebAccountingSystem.Server.Extensions;

namespace AccountingSystem.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher<Employee> _passwordHasher;
        private readonly ILoggerManager _logger;

        public EmployeeService(
            IUnitOfWork unitOfWork,
            IPasswordHasher<Employee> passwordHasher,
            ILoggerManager logger)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public Task<PagedResultDto<EmployeeDto, EmployeeFilterDto>> GetPagedEmployeesAsync(EmployeeFilterDto filter)
        {
            var query = _unitOfWork.Repository<Employee>().NoTrackingSelect();

            query = query.Where(employee => employee.Group != null && !employee.Group.IsDeleted);

            if (filter.Search?.Trim() is { Length: > 0 } search)
                query = query.Where(employee => employee.FirstName.Contains(search) ||
                    employee.LastName.Contains(search) || employee.Username.Contains(search));
            if (filter.GroupName?.Trim() is { Length: > 0 } groupName)
                query = query.Where(employee => employee.Group.GroupName.Contains(groupName));
            if (filter.IsActive is bool isActive)
                query = query.Where(employee => (employee.EmployeeEndingDate == null) == isActive);

            var ordered = filter.Sort switch
            {
                "firstName_desc" => query.OrderByDescending(employee => employee.FirstName),
                "lastName_asc" => query.OrderBy(employee => employee.LastName),
                "lastName_desc" => query.OrderByDescending(employee => employee.LastName),
                "group.groupName_asc" => query.OrderBy(employee => employee.Group.GroupName),
                "group.groupName_desc" => query.OrderByDescending(employee => employee.Group.GroupName),
                _ => query.OrderBy(employee => employee.FirstName)
            };

            return ordered.ThenBy(employee => employee.Id).ToPagedResultAsync(filter, employee => new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                Username = employee.Username,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                EmployeeStartingDate = employee.EmployeeStartingDate,
                EmployeeEndingDate = employee.EmployeeEndingDate,
                Group = new GroupDto { Id = employee.Group.Id, GroupName = employee.Group.GroupName }
            });
        }

        public async Task<List<EmployeeDto>> GetAllEmployeesAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("EmployeeService: GetAllEmployeesAsync started.");
            var employees = await _unitOfWork.Repository<Employee>()
                .NoTrackingSelect()
                .Include(e => e.Group)
                .Where(e => e.Group != null && !e.Group.IsDeleted)
                .ToListAsync(cancellationToken);

            _logger.LogInfo($"EmployeeService: Retrieved {employees.Count} employees successfully.");
            return employees.Select(e => ToDto(e)).ToList();
        }

        public async Task<EmployeeDto> GetEmployeeByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"EmployeeService: GetEmployeeByIdAsync started for employee ID {id}.");

            var employee = await _unitOfWork.Repository<Employee>()
                .NoTrackingSelect()
                .Include(e => e.Group)
                .FirstOrDefaultAsync(e =>
                    e.Id == id &&
                    e.Group != null &&
                    !e.Group.IsDeleted,
                    cancellationToken);

            if (employee is null)
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {id} was not found or their group is unavailable.");
                throw new EmployeeNotFoundException(id);
            }

            _logger.LogInfo($"EmployeeService: Employee with ID {id} retrieved successfully.");
            return ToDto(employee);
        }

        private static EmployeeDto ToDto(Employee employee)
        {
            return new EmployeeDto
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                PhoneNumber = employee.PhoneNumber,
                EmployeeStartingDate = employee.EmployeeStartingDate,
                EmployeeEndingDate = employee.EmployeeEndingDate,
                Username = employee.Username,
                Email = employee.Email,
                GroupGuid = employee.GroupGuid,
                Group = employee.Group == null ? null : new GroupDto
                {
                    Id = employee.Group.Id,
                    GroupName = employee.Group.GroupName
                },
            };
        }



        public async Task<EmployeeDto> CreateEmployeeAsync(
            CreateEmployeeDto model)
        {
            if (model is null)
            {
                _logger.LogWarn("EmployeeService: CreateEmployeeAsync received a null model.");
                throw new ArgumentNullException(
                    nameof(model),
                    "بيانات الموظف مطلوبة.");
            }

            _logger.LogDebug($"EmployeeService: CreateEmployeeAsync started for group ID {model.GroupGuid}.");

            var cancellationToken = model.CancellationToken;

            var isDuplicate = await _unitOfWork.Repository<Employee>()
                .NoTrackingSelect()
                .AnyAsync(e =>
                    e.Id != model.Id &&
                    !e.EmployeeEndingDate.HasValue &&
                    (e.Email == model.Email ||
                     e.Username == model.Username),
                    cancellationToken);

            if (isDuplicate)
            {
                _logger.LogWarn("EmployeeService: Employee was not created because an active employee with the same email or username already exists.");
                throw new InvalidOperationException("لا يمكن إضافة الموظف لوجود موظف نشط بنفس البريد الإلكتروني أو اسم المستخدم.");
            }

            var group = await _unitOfWork.Repository<Group>()
                .NoTrackingSelect()
                .FirstOrDefaultAsync(g => g.Id == model.GroupGuid, cancellationToken);

            if (group is null)
            {
                _logger.LogWarn($"EmployeeService: Employee was not created because group with ID {model.GroupGuid} was not found.");
                throw new GroupNotFoundException(model.GroupGuid);
            }


            var employee = new Employee
            {
                Id = model.Id,
                Username = model.Username,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Password = model.Password,
                EmployeeStartingDate = model.EmployeeStartingDate.Date,
                EmployeeEndingDate = model.EmployeeEndingDate?.Date,
                PhoneNumber = model.PhoneNumber,
                GroupGuid = model.GroupGuid
            };
            employee.PasswordHash = _passwordHasher.HashPassword(
    employee,
    model.Password
);
            await _unitOfWork.Repository<Employee>().AddAsync(employee, cancellationToken);

            var created = await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;

            if (created)
            {
                _logger.LogInfo($"EmployeeService: Employee with ID {employee.Id} created successfully.");
            }
            else
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {employee.Id} was not created because no changes were saved.");
            }

            return await GetEmployeeByIdAsync(employee.Id, cancellationToken);
        }

        public async Task<EmployeeDto> UpdateEmployeeAsync(
            UpdateEmployeeDto model)
        {
            if (model is null)
            {
                _logger.LogWarn("EmployeeService: UpdateEmployeeAsync received a null model.");
                throw new ArgumentNullException(
                    nameof(model),
                    "بيانات الموظف مطلوبة.");
            }

            _logger.LogDebug($"EmployeeService: UpdateEmployeeAsync started for employee ID {model.Id}.");

            var cancellationToken = model.CancellationToken;

            var employee = await _unitOfWork.Repository<Employee>()
                .Select()
                .FirstOrDefaultAsync(e => e.Id == model.Id, cancellationToken);

            if (employee is null)
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {model.Id} was not found for update.");
                throw new EmployeeNotFoundException(model.Id);
            }

            var isDuplicate = await _unitOfWork.Repository<Employee>()
                .NoTrackingSelect()
                .AnyAsync(e =>
                    e.Id != model.Id &&
                    (e.Email == model.Email ||
                     e.Username == model.Username),
                    cancellationToken);

            if (isDuplicate)
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {model.Id} was not updated because another employee uses the same email or username.");
                throw new InvalidOperationException("لا يمكن تعديل الموظف لأن موظفاً آخر يستخدم نفس البريد الإلكتروني أو اسم المستخدم.");
            }

            var group = await _unitOfWork.Repository<Group>()
                .NoTrackingSelect()
                .FirstOrDefaultAsync(g => g.Id == model.GroupGuid, cancellationToken);

            if (group is null)
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {model.Id} was not updated because group with ID {model.GroupGuid} was not found.");
                throw new GroupNotFoundException(model.GroupGuid);
            }


            employee.Username = model.Username;
            employee.Email = model.Email;
            employee.FirstName = model.FirstName;
            employee.LastName = model.LastName;
            employee.EmployeeStartingDate = model.EmployeeStartingDate.Date;
            employee.EmployeeEndingDate = model.EmployeeEndingDate?.Date;
            employee.PhoneNumber = model.PhoneNumber;
            employee.GroupGuid = model.GroupGuid;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                employee.Password = model.Password;
            }


            _unitOfWork.Repository<Employee>().Update(employee);

            // الحفظ بدون تغيير فعلي لا يُعد فشلاً؛ الأخطاء الحقيقية تُرمى كاستثناءات.
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInfo($"EmployeeService: Employee with ID {employee.Id} updated successfully.");
            return await GetEmployeeByIdAsync(employee.Id, cancellationToken);
        }

        public async Task<bool> TerminateEmployeeAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"EmployeeService: TerminateEmployeeAsync started for employee ID {id}.");

            var employee = await _unitOfWork.Repository<Employee>()
                .Select()
                .Include(e => e.Group)
                .FirstOrDefaultAsync(e =>
                    e.Id == id &&
                    e.Group != null &&
                    !e.Group.IsDeleted,
                    cancellationToken);

            if (employee is null)
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {id} was not found for termination.");
                return false;
            }

            if (employee.Group.GroupName ==
                InitUserGroup.Administrator)
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {id} cannot be terminated because they belong to the administrator group.");
                return false;
            }

            if (employee.EmployeeEndingDate.HasValue)
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {id} is already terminated.");
                return false;
            }

            employee.EmployeeEndingDate = DateTime.Now.Date;

            var terminated = await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;

            if (terminated)
            {
                _logger.LogInfo($"EmployeeService: Employee with ID {id} terminated successfully.");
            }
            else
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {id} was not terminated because no changes were saved.");
            }

            return terminated;
        }

        public async Task<EmployeeDto> DeleteEmployeeAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"EmployeeService: DeleteEmployeeAsync started for employee ID {id}.");

            var employee = await _unitOfWork.Repository<Employee>()
                .Select()
                .Include(e => e.Group)
                .FirstOrDefaultAsync(e =>
                    e.Id == id &&
                    e.Group != null &&
                    !e.Group.IsDeleted,
                    cancellationToken);

            if (employee is null)
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {id} was not found for deletion.");
                throw new EmployeeNotFoundException(id);
            }

            if (employee.Group?.GroupName ==
                InitUserGroup.Administrator)
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {id} cannot be deleted because they belong to the administrator group.");
                throw new InvalidOperationException("لا يمكن حذف موظف ينتمي إلى مجموعة المسؤولين.");
            }

            if (!employee.EmployeeEndingDate.HasValue)
            {
                employee.EmployeeEndingDate = DateTime.Now.Date;
            }

            var deletedEmployee = ToDto(employee);

            _unitOfWork.Repository<Employee>().Delete(employee);

            var deleted = await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;

            if (deleted)
            {
                _logger.LogInfo($"EmployeeService: Employee with ID {id} deleted successfully.");
            }
            else
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {id} was not deleted because no changes were saved.");
            }

            return deletedEmployee;
        }
    }
}
