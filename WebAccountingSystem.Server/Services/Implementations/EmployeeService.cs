using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Exceptions.BadRequest;
using AccountingSystem.Exceptions.NotFound;
using AccountingSystem.Extensions;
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
using WebAccountingSystem.Server.Exceptions;
using WebAccountingSystem.Server.Exceptions.BadRequest;
using WebAccountingSystem.Server.Extensions;

namespace AccountingSystem.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<Employee> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILoggerManager _logger;

        public EmployeeService(
            IUnitOfWork unitOfWork,
            UserManager<Employee> userManager,
            IHttpContextAccessor httpContextAccessor,
            ILoggerManager logger)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public Task<PagedResultDto<EmployeeDto, EmployeeFilterDto>> GetPagedEmployeesAsync(EmployeeFilterDto filter)
        {
            var now = DateTime.Now;
            var query = _unitOfWork.Repository<Employee>().NoTrackingSelect();

            query = query.Where(employee => employee.Group != null && !employee.Group.IsDeleted);

            if (filter.Search?.Trim() is { Length: > 0 } search)
                query = query.Where(employee => employee.FirstName.Contains(search) ||
                    employee.LastName.Contains(search) || employee.UserName.Contains(search));
            if (filter.GroupName?.Trim() is { Length: > 0 } groupName)
                query = query.Where(employee => employee.Group.GroupName.Contains(groupName));
            if (filter.IsActive is bool isActive)
                query = query.Where(employee => (employee.EmployeeEndingDate == null || employee.EmployeeEndingDate > now) == isActive);

            var ordered = filter.SortBy switch
            {
                "firstName" => query.OrderByDirection(employee => employee.FirstName, filter.SortOrder),
                "lastName" => query.OrderByDirection(employee => employee.LastName, filter.SortOrder),
                "userName" => query.OrderByDirection(employee => employee.UserName, filter.SortOrder),
                "group.groupName" => query.OrderByDirection(employee => employee.Group.GroupName, filter.SortOrder),
                "phoneNumber" => query.OrderByDirection(employee => employee.PhoneNumber, filter.SortOrder),
                "email" => query.OrderByDirection(employee => employee.Email, filter.SortOrder),
                "employeeStartingDate" => query.OrderByDirection(employee => employee.EmployeeStartingDate, filter.SortOrder),
                "employeeEndingDate" => query.OrderByDirection(employee => employee.EmployeeEndingDate, filter.SortOrder),
                "isActive" => query.OrderByDirection(employee => employee.EmployeeEndingDate == null || employee.EmployeeEndingDate > now, filter.SortOrder),
                _ => query.OrderBy(employee => employee.FirstName)
            };

            return ordered.ToPagedResultAsync(filter, employee => new EmployeeDto
            {
                Id = employee.Id,
                CreatedUserId = employee.CreatedById ?? Guid.Empty,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                UserName = employee.UserName,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                EmployeeStartingDate = employee.EmployeeStartingDate,
                EmployeeEndingDate = employee.EmployeeEndingDate,
                Group = new GroupDto
                {
                    Id = employee.Group.Id,
                    CreatedUserId = employee.Group.CreatedById ?? Guid.Empty,
                    GroupName = employee.Group.GroupName
                },
                Notes = employee.Notes,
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
                CreatedUserId = employee.CreatedById ?? Guid.Empty,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                PhoneNumber = employee.PhoneNumber,
                EmployeeStartingDate = employee.EmployeeStartingDate,
                EmployeeEndingDate = employee.EmployeeEndingDate,
                UserName = employee.UserName,
                Email = employee.Email,
                GroupGuid = employee.GroupGuid,
                Group = employee.Group == null ? null : new GroupDto
                {
                    Id = employee.Group.Id,
                    CreatedUserId = employee.Group.CreatedById ?? Guid.Empty,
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

            //var isDuplicate = await _unitOfWork.Repository<Employee>()
            //    .NoTrackingSelect()
            //    .AnyAsync(e =>
            //        !e.EmployeeEndingDate.HasValue &&
            //        (e.Email == model.Email ||
            //         e.UserName == model.UserName),
            //        cancellationToken);

            //if (isDuplicate)
            //{
            //    _logger.LogWarn("EmployeeService: Employee was not created because an active employee with the same email or username already exists.");
            //    throw new EmployeeCreationException();
            //}

            var group = await _unitOfWork.Repository<Group>()
                .NoTrackingSelect()
                .FirstOrDefaultAsync(g => g.Id == model.GroupGuid, model.CancellationToken);

            if (group is null)
            {
                _logger.LogWarn($"EmployeeService: Employee was not created because group with ID {model.GroupGuid} was not found.");
                throw new GroupNotFoundException(model.GroupGuid);
            }
            var phoneExists = await _unitOfWork.Repository<Employee>()
                              .NoTrackingSelect()
                              .AnyAsync(e => e.PhoneNumber == model.PhoneNumber, model.CancellationToken);

            if (phoneExists)
            {
                throw new ConflictException("رقم الهاتف مستخدم من قبل موظف آخر.");
            }

            var employee = new Employee
            {
                CreatedById = _httpContextAccessor.HttpContext?.User.GetUserId()
                    ?? throw new InvalidOperationException("تعذر تحديد معرّف منشئ حساب الموظف."),
                UserName = model.UserName,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                EmployeeStartingDate = model.EmployeeStartingDate.Date,
                EmployeeEndingDate = model.EmployeeEndingDate?.Date,
                PhoneNumber = model.PhoneNumber,
                GroupGuid = model.GroupGuid,
                Notes = model.Notes
            };

            var result = await _userManager.CreateAsync(employee, model.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.ToArray();
                var message = string.Join("، ", errors.Select(error => error.Description));

                _logger.LogWarn($"EmployeeService: Employee creation failed. {message}");

                var hasDuplicate = errors.Any(error =>
                    error.Code == nameof(IdentityErrorDescriber.DuplicateUserName) ||
                    error.Code == nameof(IdentityErrorDescriber.DuplicateEmail));

                if (hasDuplicate)
                {
                    throw new ConflictException(message);
                }

                throw new EmployeeCreationException(errors);
            }

            _logger.LogInfo(
                $"EmployeeService: Employee with ID {employee.Id} created successfully.");

            return await GetEmployeeByIdAsync(employee.Id, model.CancellationToken);
        }

        public async Task<EmployeeDto> UpdateEmployeeAsync(
            Guid id, UpdateEmployeeDto model)
        {
            if (model is null)
            {
                _logger.LogWarn("EmployeeService: UpdateEmployeeAsync received a null model.");
                throw new ArgumentNullException(
                    nameof(model),
                    "بيانات الموظف مطلوبة.");
            }

            _logger.LogDebug($"EmployeeService: UpdateEmployeeAsync started for employee ID {id}.");

            var employee = await _unitOfWork.Repository<Employee>()
                .Select()
                .FirstOrDefaultAsync(e => e.Id == id, model.CancellationToken);

            if (employee is null)
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {id} was not found for update.");
                throw new EmployeeNotFoundException(id);
            }
            var phoneExists = await _unitOfWork.Repository<Employee>()
               .NoTrackingSelect()
                  .AnyAsync(e =>
                   e.Id != id &&
                   e.PhoneNumber == model.PhoneNumber,
                   model.CancellationToken);

            if (phoneExists)
            {
                throw new ConflictException(
                    "رقم الهاتف مستخدم من قبل موظف آخر.");
            }
            var group = await _unitOfWork.Repository<Group>()
                .NoTrackingSelect()
                .FirstOrDefaultAsync(g => g.Id == model.GroupGuid, model.CancellationToken);

            if (group is null)
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {id} was not updated because group with ID {model.GroupGuid} was not found.");
                throw new GroupNotFoundException(model.GroupGuid);
            }


            employee.UserName = model.UserName;
            employee.Email = model.Email;
            employee.FirstName = model.FirstName;
            employee.LastName = model.LastName;
            employee.EmployeeStartingDate = model.EmployeeStartingDate.Date;
            employee.EmployeeEndingDate = model.EmployeeEndingDate?.Date;
            employee.PhoneNumber = model.PhoneNumber;
            employee.GroupGuid = model.GroupGuid;
            employee.Notes = model.Notes;

            IdentityResult result;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                employee.RefreshToken = null;
                employee.RefreshTokenExpiryTime = DateTime.MinValue;

                var token = await _userManager
                    .GeneratePasswordResetTokenAsync(employee);

                result = await _userManager.ResetPasswordAsync(
                    employee, token, model.Password);
            }
            else
            {
                result = await _userManager.UpdateAsync(employee);
            }

            if (!result.Succeeded)
            {
                var errors = result.Errors.ToArray();

                var message = string.Join("، ",
                    errors.Select(error => error.Description));

                _logger.LogWarn($"EmployeeService: Update failed. {message}");

                var hasDuplicate = errors.Any(error =>
                    error.Code == nameof(IdentityErrorDescriber.DuplicateUserName) ||
                    error.Code == nameof(IdentityErrorDescriber.DuplicateEmail));

                if (hasDuplicate)
                    throw new ConflictException(message);

                throw new BadRequestException(message);
            }
            _logger.LogInfo($"EmployeeService: Employee with ID {employee.Id} updated successfully.");
            return await GetEmployeeByIdAsync(employee.Id, model.CancellationToken);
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

            if (employee.EmployeeEndingDate <= DateTime.Now)
            {
                _logger.LogWarn($"EmployeeService: Employee with ID {id} is already terminated.");
                return false;
            }

            employee.EmployeeEndingDate = DateTime.Now.Date;
            employee.RefreshToken = null;
            employee.RefreshTokenExpiryTime = DateTime.MinValue;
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

            var currentUserId = _httpContextAccessor.HttpContext?.User.GetUserId();
            if (currentUserId is null || currentUserId == Guid.Empty)
                throw new BadRequestException("تعذّر تحديد هوية الموظف الحالي.");

            if (id == currentUserId)
                throw new ConflictException("لا يمكنك حذف حسابك الشخصي.");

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
                throw new ConflictException("لا يمكن حذف موظف ينتمي إلى مجموعة المسؤولين.");
            }

            if (employee.EmployeeEndingDate == null || employee.EmployeeEndingDate > DateTime.Now)
            {
                employee.EmployeeEndingDate = DateTime.Now.Date;
            }

            var deletedEmployee = ToDto(employee);

            employee.RefreshToken = null;
            employee.RefreshTokenExpiryTime = DateTime.MinValue;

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
