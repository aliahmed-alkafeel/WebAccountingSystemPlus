using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AccountingSystem.DTOs
{
    public class LoginDto
    {
        [Required]
        public string Username { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; } = true;

        [JsonIgnore]
        public CancellationToken CancellationToken { get; set; }
    }
}
