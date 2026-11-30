using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.Entities
{
    public class Voucher : BaseEntity
    {
        public Guid AccountTreeGuid { get; set; }

        public string VoucherNumber { get; set; } = null!;

        public string VoucherType { get; set; } = null!;

        public decimal Amount { get; set; }

        public Guid CurrencyGuid { get; set; }

        public decimal CurrencyEqualValue { get; set; }

        public DateTime Date { get; set; }
        [ForeignKey(nameof(AccountTreeGuid))]
        public AccountsTree AccountTree { get; set; } = null!;
        [ForeignKey(nameof(CurrencyGuid))]
        public Currency Currency { get; set; } = null!;
    }
    public static class VoucherType
    {
        public const string Receipt = "سند قبض";
        public const string Payment = "سند صرف";

        public static readonly string[] All = { Receipt, Payment };
    }
}
