namespace WebAccountingSystem.Server.DTOs.VouchersDTOs
{
    public class VoucherFilterDto : PagedFilterDto
    {
        public string? VoucherType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public decimal? MinAmount { get; set; }
    }
}
