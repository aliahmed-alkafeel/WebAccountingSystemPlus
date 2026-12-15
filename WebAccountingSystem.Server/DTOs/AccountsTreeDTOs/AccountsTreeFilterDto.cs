namespace WebAccountingSystem.Server.DTOs.AccountsTreeDTOs
{
    public class AccountsTreeFilterDto : PagedFilterDto
    {
        public string Notes { get; set; } = string.Empty;

        public bool? IsActive { get; set; }
        public bool? IsLeaf { get; set; }
        public bool Tree { get; set; }
        public Guid? ParentGuid { get; set; }
    }
}
