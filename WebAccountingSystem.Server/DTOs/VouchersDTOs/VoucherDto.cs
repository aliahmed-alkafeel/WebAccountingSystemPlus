using AccountingSystem.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class VoucherDto : BaseDto
    {
        public Guid Id { get; set; }

        public string Notes { get; set; } = string.Empty;

        public Guid AccountTreeGuid { get; set; }

        public string VoucherNumber { get; set; } = null!;

        public string VoucherType { get; set; } = null!;

        public int Amount { get; set; }

        public Guid CurrencyGuid { get; set; }

        public decimal CurrencyEqualValue { get; set; }

        public DateTime Date { get; set; }

        public AccountsTreeDto AccountTree { get; set; } = null!;

        public CurrencyDto Currency { get; set; } = null!;
    }

}
