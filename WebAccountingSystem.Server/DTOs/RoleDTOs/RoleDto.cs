using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AccountingSystem.DTOs;
using AccountingSystem.Entities;

namespace AccountingSystem.DTOs
{
    public class RoleDto : BaseDto
    {
        public string RoleName { get; set; } = null!;
    }
}