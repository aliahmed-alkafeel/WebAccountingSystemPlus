
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class CreateCurrencyDto : BaseCommand
    {
        public string Notes { get; set; } = string.Empty;

        public string CurrencyName { get; set; } = null!;

        public string CurrencySymbol { get; set; } = null!;

        public decimal CurrencyEqual { get; set; }

        public bool IsMain { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
