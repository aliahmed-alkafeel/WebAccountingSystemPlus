namespace WebAccountingSystem.Server.DTOs.GroupDTOs
{
    public class GroupFilterDto : PagedFilterDto
    {
        public string? RoleName { get; set; }
    }
}
