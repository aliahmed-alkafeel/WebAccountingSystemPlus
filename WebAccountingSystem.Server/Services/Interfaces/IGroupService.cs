using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.GroupDTOs;

namespace AccountingSystem.Services.Interfaces
{
    public interface IGroupService
    {
        Task<List<GroupDto>> GetAllGroupsAsync(CancellationToken cancellationToken = default);
        Task<PagedResultDto<GroupDto, GroupFilterDto>> GetPagedGroupsAsync(GroupFilterDto filter);
        Task<GroupDto> GetGroupByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<RoleDto>> GetAllRolesAsync(CancellationToken cancellationToken = default);
        Task<GroupDto> CreateGroupAsync(CreateGroupDto model);
        Task<GroupDto> UpdateGroupAsync(Guid id, UpdateGroupDto model);
        Task<GroupDto> DeleteGroupAsync(Guid modelId, CancellationToken cancellationToken = default);
    }
}
