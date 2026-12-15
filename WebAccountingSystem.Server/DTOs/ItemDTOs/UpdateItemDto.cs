
using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class UpdateItemDto : BaseCommand
    {
        public string Notes { get; set; } = string.Empty;

        public Guid CategoryGuid { get; set; }
        public string Name { get; set; } = null!;
        public string Barcode { get; set; } = null!;
        public decimal? Price { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
