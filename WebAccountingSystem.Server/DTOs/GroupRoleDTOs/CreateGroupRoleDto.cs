
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingSystem.DTOs
{
    public class CreateGroupRoleDto : BaseCommand
    {
        public Guid RoleGuid { get; set; }
        public Guid GroupGuid { get; set; }
    }
}
