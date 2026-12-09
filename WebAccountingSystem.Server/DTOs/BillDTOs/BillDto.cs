using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class BillDto : BaseDto
    {
        public Guid Id { get; set; }

        public string Notes { get; set; } = string.Empty;

        public int BillNumber { get; set; }
        public string BillType { get; set; } = null!;
        public Guid AccountTreeGuid { get; set; }
        public Guid CurrencyGuid { get; set; }
        public decimal CurrencyEqualValue { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public decimal? TotalAmount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public AccountsTreeDto AccountTree { get; set; } = null!;
        public CurrencyDto Currency { get; set; } = null!;
        public ICollection<BillItemDto> BillItems { get; set; } = new HashSet<BillItemDto>();
    }
}
