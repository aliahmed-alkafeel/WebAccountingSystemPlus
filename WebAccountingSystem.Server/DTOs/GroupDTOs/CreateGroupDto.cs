using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AccountingSystem.DTOs
{
    public class CreateGroupDto : BaseCommand
    {
        public string Notes { get; set; } = string.Empty;

        public string GroupName { get; set; } = null!;
        public ICollection<GroupRoleDto> GroupRoles { get; set; } = new HashSet<GroupRoleDto>();
    }
}
