namespace WebAccountingSystem.Server.DTOs.CategoryDTOs
{
    public class CategoryFilterDto : PagedFilterDto
    {
        public bool? IsActive { get; set; }
    }
}
