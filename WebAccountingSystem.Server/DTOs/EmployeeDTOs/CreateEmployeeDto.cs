
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class CreateEmployeeDto : BaseCommand
    {
        public string Notes { get; set; } = string.Empty;

        public Guid GroupGuid { get; set; }
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string PhoneNumber { get; set; } = null!;
        public DateTime EmployeeStartingDate { get; set; } = DateTime.Now;
        public DateTime? EmployeeEndingDate { get; set; }

        public string Email { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public string Password { get; set; } = null!;
    }
}
