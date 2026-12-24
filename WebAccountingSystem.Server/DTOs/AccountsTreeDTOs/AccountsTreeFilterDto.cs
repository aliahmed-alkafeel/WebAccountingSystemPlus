namespace WebAccountingSystem.Server.DTOs.AccountsTreeDTOs
{
    public class AccountsTreeFilterDto : PagedFilterDto
    {
        public bool? IsActive { get; set; }
        public bool? IsLeaf { get; set; }
        public bool Tree { get; set; }
        public Guid? ParentGuid { get; set; }
    }
}
