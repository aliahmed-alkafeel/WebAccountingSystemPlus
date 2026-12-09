
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingSystem.DTOs
{
    public class UpdateGroupRoleDto : BaseCommand
    {
        public string Notes { get; set; } = string.Empty;

        public Guid Id { get; set; }

        public Guid RoleGuid { get; set; }
        public Guid GroupGuid { get; set; }
    }
}
