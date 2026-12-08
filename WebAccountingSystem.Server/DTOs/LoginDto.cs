using System.Text.Json.Serialization;

namespace AccountingSystem.DTOs
{
    public class LoginDto : BaseQuery
    {
        public string UserName { get; set; } = null!;

        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; } = true;

    }
}
