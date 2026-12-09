
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class CreateBillItemDto : BaseCommand
    {
        public string Notes { get; set; } = string.Empty;

        public Guid BillGuid { get; set; }

        public Guid ItemGuid { get; set; }

        public int Qty { get; set; }

        public decimal Price { get; set; }
    }
}
