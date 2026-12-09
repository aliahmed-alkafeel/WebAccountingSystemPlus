namespace WebAccountingSystem.Server.DTOs.CurrencyDTOs
{
    public class CurrencyFilterDto : PagedFilterDto
    {
        public string Notes { get; set; } = string.Empty;

        public bool? IsActive { get; set; }
        public bool? IsMain { get; set; }
    }
}
