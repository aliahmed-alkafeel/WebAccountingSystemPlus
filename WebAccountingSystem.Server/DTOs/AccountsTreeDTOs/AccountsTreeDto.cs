using AccountingSystem.DTOs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class AccountsTreeDto : BaseDto
    {
        public Guid Id { get; set; }

        public string Notes { get; set; } = string.Empty;

        public Guid? ParentGuid { get; set; }

        public string AccountCode { get; set; } = null!;

        public string AccountName { get; set; } = null!;

        public bool IsLeaf { get; set; }

        public bool IsActive { get; set; }
        public AccountsTreeDto? Parent { get; set; }

        public ICollection<BillDto> Bills { get; set; } = new HashSet<BillDto>();
        public ICollection<VoucherDto> Vouchers { get; set; } = new HashSet<VoucherDto>();
    }
}
