namespace WebAccountingSystem.Server.DTOs.ItemDTOs
{
    public class ItemFilterDto : PagedFilterDto
    {
        public string Notes { get; set; } = string.Empty;

        public Guid? CategoryId { get; set; }
        public bool? IsActive { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public bool? IsAvailable { get; set; }
        public bool? IsValid { get; set; }
    }
}
