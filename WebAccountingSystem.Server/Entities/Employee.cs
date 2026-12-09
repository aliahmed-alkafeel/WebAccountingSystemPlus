using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccountingSystem.Entities
{
    public class Employee : IdentityUser<Guid>, IBaseEntity
    {
        public Guid GroupGuid { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public DateTime EmployeeStartingDate { get; set; }
        public DateTime? EmployeeEndingDate { get; set; }
        [ForeignKey(nameof(GroupGuid))]
        public Group Group { get; set; } = null!;
        public Guid? CreatedById { get; set; } = Guid.Empty;

        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        public Guid? ModifiedById { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public bool IsDeleted { get; set; }

        public Guid? DeletedById { get; set; }

        public DateTime? DeletedAt { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
