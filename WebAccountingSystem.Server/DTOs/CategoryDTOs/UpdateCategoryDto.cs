
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.DTOs
{
    public class UpdateCategoryDto : BaseCommand
    {
        public string Notes { get; set; } = string.Empty;

        public string Name { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }
}
