using System.Text.Json.Serialization;

namespace AccountingSystem.DTOs
{
    public class BaseQuery : Payload
    {
        [JsonIgnore]
        public CancellationToken CancellationToken { get; set; }
    }
}
