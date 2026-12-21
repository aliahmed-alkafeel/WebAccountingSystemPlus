using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class ItemDto : BaseDto
    {
        public Guid Id { get; set; }

        public string Notes { get; set; } = string.Empty;

        public Guid CategoryGuid { get; set; }
        public string Name { get; set; } = null!;
        public string Barcode { get; set; } = null!;
        public decimal Price { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? StockQuantity { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey(nameof(CategoryGuid))]
        public CategoryDto Category { get; set; } = null!;
        public ICollection<BillItemDto> BillItems { get; set; } = new HashSet<BillItemDto>();
    }
}
