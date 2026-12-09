
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class CreateAccountsTreeDto : BaseCommand
    {
        public string Notes { get; set; } = string.Empty;

        public Guid? ParentGuid { get; set; }

        public string AccountCode { get; set; } = null!;

        public string AccountName { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}
