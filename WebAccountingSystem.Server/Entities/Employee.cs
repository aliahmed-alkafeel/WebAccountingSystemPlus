using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingSystem.Entities
{
    public class Employee : BaseEntity
    {
        public Guid GroupGuid { get; set; }
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;
        public DateTime EmployeeStartingDate { get; set; }
        public DateTime? EmployeeEndingDate { get; set; }

        public string Email { get; set; } = null!;

        public string Username { get; set; } = null!;
         
        public string Password { get; set; } = null!;
        [ForeignKey(nameof(GroupGuid))]
        public Group Group { get; set; } = null!;
        public string PasswordHash { get; internal set; }
    }
}
