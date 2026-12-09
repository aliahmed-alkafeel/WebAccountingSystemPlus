using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class CurrencyDto : BaseDto
    {
        public Guid Id { get; set; }

        public string Notes { get; set; } = string.Empty;

        public string CurrencyName { get; set; } = null!;

        public string CurrencySymbol { get; set; } = null!;

        public decimal CurrencyEqual { get; set; }
        public bool IsMain { get; set; }
        public bool IsActive { get; set; }
        public ICollection<BillDto> Bills { get; set; } = new HashSet<BillDto>(); 
        public ICollection<VoucherDto> Vouchers { get; set; } = new HashSet<VoucherDto>();
    }
}
