namespace WebAccountingSystem.Server.DTOs.VouchersDTOs
{
    public class VoucherFilterDto : PagedFilterDto
    {
        public string Notes { get; set; } = string.Empty;

        public string? VoucherType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? MinAmount { get; set; }
    }
}
