namespace WebAccountingSystem.Server.Entities.ConfigurationModels
{
    public class JwtConfiguration
    {
        public string Section { get; set; } = "JwtSettings2";
        public string? ValidIssuer { get; set; }
        public string? ValidAudience { get; set; }
        public string? expiresInMinutes { get; set; }
    }
}
