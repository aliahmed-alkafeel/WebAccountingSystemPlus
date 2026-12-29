using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingSystem.DTOs
{
    public class EmployeeDto : BaseDto
    {
        public Guid Id { get; set; }

        public string Notes { get; set; } = string.Empty;

        public Guid GroupGuid { get; set; }
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;
        public DateTime EmployeeStartingDate { get; set; }
        public DateTime? EmployeeEndingDate { get; set; }
        public bool IsActive => EmployeeEndingDate == null || EmployeeEndingDate > DateTime.Now;

        public string Email { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public string Password { get; set; } = null!;
        public GroupDto Group { get; set; } = null!;

        public string FullName => $"{FirstName} {LastName}".Trim();

        public string GroupName => Group?.GroupName!;
    }
}
