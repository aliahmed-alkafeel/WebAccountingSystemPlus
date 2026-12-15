using AccountingSystem.DTOs;

namespace WebAccountingSystem.Server.DTOs
{
    public class TokenDto
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public DateTimeOffset RefreshTokenExpiryTime { get; set; }

    }
}
