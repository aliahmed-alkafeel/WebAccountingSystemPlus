
using AccountingSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class CreateVoucherDto : BaseCommand
    {
        public Guid? AccountTreeGuid { get; set; }
        public string VoucherType { get; set; } = null!;
        public decimal? Amount { get; set; }
        public Guid CurrencyGuid { get; set; }
    }
}

