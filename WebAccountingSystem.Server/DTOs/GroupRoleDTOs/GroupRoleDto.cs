using System;
using System.ComponentModel.DataAnnotations.Schema;
namespace AccountingSystem.DTOs
{
    public class GroupRoleDto : BaseDto
    {
        public Guid Id { get; set; }

        public string Notes { get; set; } = string.Empty;

        public Guid RoleGuid { get; set; }  
        public Guid GroupGuid { get; set; }
        [ForeignKey(nameof(GroupGuid))]
        public GroupDto Group { get; set; } = null!;
        [ForeignKey(nameof(RoleGuid))]
        public RoleDto Role { get; set; } = null!;
    }
}
