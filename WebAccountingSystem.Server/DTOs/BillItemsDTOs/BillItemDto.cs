using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class BillItemDto : BaseDto
    {
        public Guid Id { get; set; }

        public string Notes { get; set; } = string.Empty;

        public Guid BillGuid { get; set; }

        public Guid ItemGuid { get; set; }

        public int Qty { get; set; }

        public decimal Price { get; set; }
        public BillDto Bill { get; set; } = null!;
        public ItemDto Item { get; set; } = null!;
    }
}
