using AccountingSystem.Services.Interfaces;
using AccountingSystem.Repositories.Interfaces;
using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Exceptions.NotFound;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.GroupDTOs;
using WebAccountingSystem.Server.Extensions;

namespace RestaurantManagement.Areas.Dashboard.Services
{
    public class GroupService : IGroupService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggerManager _logger;

        public GroupService(
            IUnitOfWork unitOfWork,
            ILoggerManager logger)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(
                    nameof(unitOfWork),
                    "وحدة العمل مطلوبة.");
            _logger = logger;
        }

        public async Task<GroupDto> CreateGroupAsync(CreateGroupDto model)
        {
            if (model is null)
            {
                _logger.LogWarn("GroupService: CreateGroupAsync received a null model.");
                throw new ArgumentNullException(
                    nameof(model),
                    "بيانات المجموعة مطلوبة.");
            }

            if (string.IsNullOrWhiteSpace(model.GroupName))
            {
                _logger.LogWarn("GroupService: CreateGroupAsync received an empty group name.");
                throw new ArgumentException("اسم المجموعة مطلوب");
            }

            _logger.LogDebug($"GroupService: CreateGroupAsync started for group '{model.GroupName}'.");

            var hasRepeatedName = await _unitOfWork.Repository<Group>()
                .NoTrackingSelect()
                .AnyAsync(g => g.GroupName == model.GroupName, model.CancellationToken);

            if (hasRepeatedName)
            {
                _logger.LogWarn($"GroupService: Group '{model.GroupName}' was not created because the name already exists.");
                throw new InvalidOperationException("لا يمكن إضافة المجموعة لأن الاسم مستخدم بالفعل.");
            }

            var roleIds = model.GroupRoles
                .Select(gr => gr.RoleGuid)
                .Distinct()
                .ToList();

            var roles = await _unitOfWork.Repository<Role>()
                .NoTrackingSelect()
                .Where(r => roleIds.Contains(r.Id))
                .ToListAsync(model.CancellationToken);

            var group = new Group
            {
                Id = Guid.NewGuid(),
                GroupName = model.GroupName,
                Notes = model.Notes
            };

            await _unitOfWork.Repository<Group>().AddAsync(group, model.CancellationToken);

            foreach (var role in roles)
            {
                await _unitOfWork.Repository<GroupRole>().AddAsync(new GroupRole
                {
                    GroupGuid = group.Id,
                    RoleGuid = role.Id
                }, model.CancellationToken);
            }

            var created = await _unitOfWork.SaveChangesAsync(model.CancellationToken) > 0;

            if (created)
            {
                _logger.LogInfo($"GroupService: Group with ID {group.Id} created successfully with {roles.Count} roles.");
            }
            else
            {
                _logger.LogWarn($"GroupService: Group '{model.GroupName}' was not created because no changes were saved.");
            }

            return await GetGroupByIdAsync(group.Id, model.CancellationToken);
        }

        public async Task<GroupDto> DeleteGroupAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"GroupService: DeleteGroupAsync started for group ID {id}.");

            var group = await _unitOfWork.Repository<Group>().GetByIdAsync(id, cancellationToken);

            if (group is null)
            {
                _logger.LogWarn($"GroupService: Group with ID {id} was not found for deletion.");
                throw new GroupNotFoundException(id);
            }

            if (group.GroupName == InitUserGroup.Administrator)
            {
                _logger.LogWarn($"GroupService: Group with ID {id} cannot be deleted because it is the administrator group.");
                throw new InvalidOperationException("لا يمكن حذف مجموعة المسؤولين.");
            }

            var hasEmployees = await _unitOfWork.Repository<Employee>()
                .NoTrackingSelect()
                .AnyAsync(e => e.GroupGuid == id, cancellationToken);

            if (hasEmployees)
            {
                _logger.LogWarn($"GroupService: Group with ID {id} cannot be deleted because it has employees.");
                throw new InvalidOperationException("لا يمكن حذف المجموعة لوجود موظفين مرتبطين بها.");
            }


            var hasGroupRoles = await _unitOfWork.Repository<GroupRole>()
                .NoTrackingSelect()
                .AnyAsync(gr => gr.GroupGuid == id, cancellationToken);

            if (hasGroupRoles)
            {
                _logger.LogWarn($"GroupService: Group with ID {id} cannot be deleted because it has assigned roles.");
                throw new InvalidOperationException("لا يمكن حذف المجموعة لوجود أدوار مرتبطة بها.");
            }

            var deletedGroup = await GetGroupByIdAsync(id, cancellationToken);

            _unitOfWork.Repository<Group>().Delete(group);

            var deleted = await _unitOfWork.SaveChangesAsync(cancellationToken) > 0;

            if (deleted)
            {
                _logger.LogInfo($"GroupService: Group with ID {id} deleted successfully.");
            }
            else
            {
                _logger.LogWarn($"GroupService: Group with ID {id} was not deleted because no changes were saved.");
            }

            return deletedGroup;
        }

        public Task<PagedResultDto<GroupDto, GroupFilterDto>> GetPagedGroupsAsync(GroupFilterDto filter)
        {
            var query = _unitOfWork.Repository<Group>().NoTrackingSelect();

            if (filter.Search?.Trim() is { Length: > 0 } search)
                query = query.Where(group => group.GroupName.Contains(search));
            if (filter.RoleName?.Trim() is { Length: > 0 } roleName)
                query = query.Where(group => group.GroupRoles.Any(link =>
                    !link.IsDeleted && !link.Role.IsDeleted && link.Role.RoleName.Contains(roleName)));

            var ordered = filter.SortBy switch
            {
                "groupName" => query.OrderByDirection(group => group.GroupName, filter.SortOrder),
                "groupRoles" => query.OrderByDirection(group => group.GroupRoles
                    .Where(link => !link.IsDeleted && !link.Role.IsDeleted)
                    .Select(link => link.Role.RoleName).Distinct().Count(), filter.SortOrder),
                "notes" => query.OrderByDirection(group => group.Notes, filter.SortOrder),
                _ => query.OrderBy(group => group.GroupName)
            };

            return ordered.ToPagedResultAsync(filter, group => new GroupDto
            {
                Id = group.Id,
                CreatedUserId = group.CreatedById ?? Guid.Empty,
                GroupName = group.GroupName,
                Notes = group.Notes,
                GroupRoles = group.GroupRoles
                    .Where(link => !link.IsDeleted && !link.Role.IsDeleted)
                    .OrderBy(link => link.Role.RoleName)
                    .Select(link => new GroupRoleDto
                    {
                        Id = link.Id,
                        CreatedUserId = link.CreatedById ?? Guid.Empty,
                        Role = new RoleDto
                        {
                            Id = link.Role.Id,
                            CreatedUserId = link.Role.CreatedById ?? Guid.Empty,
                            RoleName = link.Role.RoleName
                        }
                    })
                    .ToList()
            });
        }

        public async Task<List<GroupDto>> GetAllGroupsAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("GroupService: GetAllGroupsAsync started.");

            var groups = await _unitOfWork.Repository<Group>()
                .NoTrackingSelect()
                .Include(g => g.GroupRoles)
                .ThenInclude(gr => gr.Role)
                .ToListAsync(cancellationToken);

            _logger.LogInfo($"GroupService: Retrieved {groups.Count} groups successfully.");
            return groups.Select(ToDto).ToList();
        }

        public async Task<List<RoleDto>> GetAllRolesAsync(CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("GroupService: GetAllRolesAsync started.");

            var roles = await _unitOfWork.Repository<Role>()
                .NoTrackingSelect()
                .ToListAsync(cancellationToken);

            var distinctRoles = roles
                .GroupBy(r => r.RoleName)
                .Select(g => g.First())
                .Select(r => new RoleDto
                {
                    Id = r.Id,
                    CreatedUserId = r.CreatedById ?? Guid.Empty,
                    RoleName = r.RoleName,
                    Notes = r.Notes
                })
                .ToList();

            _logger.LogInfo($"GroupService: Retrieved {distinctRoles.Count} distinct roles successfully.");
            return distinctRoles;
        }

        public async Task<GroupDto> GetGroupByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            _logger.LogDebug($"GroupService: GetGroupByIdAsync started for group ID {id}.");

            var group = await _unitOfWork.Repository<Group>()
                .NoTrackingSelect()
                .Include(g => g.GroupRoles)
                    .ThenInclude(gr => gr.Role)
                .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);

            if (group is null)
            {
                _logger.LogWarn($"GroupService: Group with ID {id} was not found.");
                throw new GroupNotFoundException(id);
            }

            _logger.LogInfo($"GroupService: Group with ID {id} retrieved successfully.");

            return ToDto(group);
        }

        public async Task<GroupDto> UpdateGroupAsync(Guid id, UpdateGroupDto model)
        {
            if (model is null)
            {
                _logger.LogWarn("GroupService: UpdateGroupAsync received a null model.");
                throw new ArgumentNullException(
                    nameof(model),
                    "بيانات المجموعة مطلوبة.");
            }

            if (string.IsNullOrWhiteSpace(model.GroupName))
            {
                _logger.LogWarn($"GroupService: UpdateGroupAsync received an empty group name for group ID {id}.");
                throw new ArgumentException("اسم المجموعة مطلوب.");
            }

            _logger.LogDebug($"GroupService: UpdateGroupAsync started for group ID {id}.");

            var group = await _unitOfWork.Repository<Group>()
                .GetByIdAsync(id, model.CancellationToken);

            if (group is null)
            {
                _logger.LogWarn($"GroupService: Group with ID {id} was not found for update.");
                throw new GroupNotFoundException(id);
            }

            var administratorGroupName =
                InitUserGroup.Administrator;

            if (group.GroupName == administratorGroupName ||
                model.GroupName == administratorGroupName)
            {
                _logger.LogWarn($"GroupService: Group with ID {id} cannot be updated because it involves the administrator group.");
                throw new InvalidOperationException("لا يمكن تعديل مجموعة المسؤولين.");
            }

            var hasRepeatedName = await _unitOfWork.Repository<Group>()
                .NoTrackingSelect()
                .AnyAsync(g =>
                    g.Id != id &&
                    g.GroupName == model.GroupName,
                    model.CancellationToken);

            if (hasRepeatedName)
            {
                _logger.LogWarn($"GroupService: Group with ID {id} was not updated because the name '{model.GroupName}' already exists.");
                throw new InvalidOperationException("لا يمكن تعديل المجموعة لأن الاسم مستخدم بالفعل.");
            }

            group.GroupName = model.GroupName;
            group.Notes = model.Notes;

            var roleIds = (model.GroupRoles)
    .Select(gr => gr.RoleGuid)
    .Distinct()
    .ToList();

            var roles = await _unitOfWork.Repository<Role>()
                .NoTrackingSelect()
                .Where(r => roleIds.Contains(r.Id))
                .ToListAsync(model.CancellationToken);

            var oldGroupRoles = await _unitOfWork.Repository<GroupRole>()
                .Select()
                .Where(gr => gr.GroupGuid == group.Id)
                .ToListAsync(model.CancellationToken);

            var rolesToDelete = oldGroupRoles
                .Where(gr => !roles.Any(r => r.Id == gr.RoleGuid))
                .ToList();

            if (rolesToDelete.Count > 0)
            {
                _logger.LogDebug($"GroupService: Removing {rolesToDelete.Count} roles from group ID {group.Id}.");
                _unitOfWork.Repository<GroupRole>().DeleteRange(rolesToDelete);
            }

            foreach (var role in roles)
            {
                var exists = oldGroupRoles
                    .Any(gr => gr.RoleGuid == role.Id);

                if (!exists)
                {
                    _logger.LogDebug($"GroupService: Adding role with ID {role.Id} to group ID {group.Id}.");
                    await _unitOfWork.Repository<GroupRole>().AddAsync(new GroupRole
                    {
                        GroupGuid = group.Id,
                        RoleGuid = role.Id
                    }, model.CancellationToken);
                }
            }

            _unitOfWork.Repository<Group>().Update(group);

            await _unitOfWork.SaveChangesAsync(model.CancellationToken);

            _logger.LogInfo($"GroupService: Group with ID {group.Id} updated successfully.");
            return await GetGroupByIdAsync(group.Id, model.CancellationToken);
        }

        private static GroupDto ToDto(Group group)
        {
            var groupRoles = group.GroupRoles
                .Where(gr => !gr.IsDeleted)
                .Select(gr => new GroupRoleDto
                {
                    Id = gr.Id,
                    CreatedUserId = gr.CreatedById ?? Guid.Empty,
                    GroupGuid = gr.GroupGuid,
                    RoleGuid = gr.RoleGuid,
                    Role = gr.Role == null ? null : new RoleDto
                    {
                        Id = gr.Role.Id,
                        CreatedUserId = gr.Role.CreatedById ?? Guid.Empty,
                        RoleName = gr.Role.RoleName
                    }
                })
                .ToList();

            return new GroupDto
            {
                Id = group.Id,
                CreatedUserId = group.CreatedById ?? Guid.Empty,
                GroupName = group.GroupName,
                Notes = group.Notes,
                GroupRoles = groupRoles
            };
        }
    }

}
