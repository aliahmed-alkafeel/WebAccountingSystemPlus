namespace WebAccountingSystem.Server.DTOs.GroupDTOs
{
    public class GroupFilterDto : PagedFilterDto
    {
        public string Notes { get; set; } = string.Empty;

        public string? RoleName { get; set; }
    }
}
