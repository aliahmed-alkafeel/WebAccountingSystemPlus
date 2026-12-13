using AccountingSystem.DTOs;

namespace WebAccountingSystem.Server.DTOs
{
    public class RequestTokenDto : BaseQuery
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
    }
}
