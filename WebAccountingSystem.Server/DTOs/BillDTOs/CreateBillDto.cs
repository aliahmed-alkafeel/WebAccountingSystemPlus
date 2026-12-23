
using AccountingSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class CreateBillDto : BaseCommand
    {
        public string Notes { get; set; } = string.Empty;

        public int? BillNumber { get; set; }
        public string BillType { get; set; } = null!;
        public Guid AccountTreeGuid { get; set; }
        public Guid CurrencyGuid { get; set; }
        public decimal CurrencyEqualValue { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public ICollection<CreateBillItemDto> BillItems { get; set; } = new HashSet<CreateBillItemDto>();
    }
}
