using System.ComponentModel.DataAnnotations;

namespace WebAccountingSystem.Server.DTOs.ItemDTOs
{
    public class ItemFilterDto : PagedFilterDto
    {
        public Guid? CategoryId { get; set; }
        public bool? IsActive { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Minimum price cannot be negative.")]
        public decimal? MinPrice { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Maximum price cannot be negative.")]
        public decimal? MaxPrice { get; set; }

        public bool? IsAvailable { get; set; }
        public bool? IsValid { get; set; }
    }
}
