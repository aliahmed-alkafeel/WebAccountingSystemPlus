namespace WebAccountingSystem.Server.DTOs.BillDTOs
{
    public class BillFilterDto : PagedFilterDto
    {
        public string? BillType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
