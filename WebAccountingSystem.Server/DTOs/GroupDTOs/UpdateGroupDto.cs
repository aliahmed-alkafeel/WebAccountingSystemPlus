
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccountingSystem.DTOs
{
    public class UpdateGroupDto : BaseCommand
    {
        public string Notes { get; set; } = string.Empty;

        public string GroupName { get; set; } = null!;
        public ICollection<UpdateGroupRoleDto> GroupRoles { get; set; } = new HashSet<UpdateGroupRoleDto>();
    }
}
