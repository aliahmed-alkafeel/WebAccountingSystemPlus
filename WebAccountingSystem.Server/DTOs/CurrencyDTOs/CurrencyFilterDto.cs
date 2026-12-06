namespace WebAccountingSystem.Server.DTOs.CurrencyDTOs
{
    public class CurrencyFilterDto : PagedFilterDto
    {
        public bool? IsActive { get; set; }
        public bool? IsMain { get; set; }
    }
}
