namespace WebAccountingSystem.Server.DTOs.CategoryDTOs
{
    public class CategoryFilterDto : PagedFilterDto
    {
        public string Notes { get; set; } = string.Empty;

        public bool? IsActive { get; set; }
    }
}
