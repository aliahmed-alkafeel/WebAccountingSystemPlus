
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AccountingSystem.DTOs;
using AccountingSystem.Entities;

namespace AccountingSystem.DTOs
{
    public class UpdateRoleDto : BaseCommand
    {
        public string Notes { get; set; } = string.Empty;

        public string RoleName { get; set; } = null!;
    }
}
