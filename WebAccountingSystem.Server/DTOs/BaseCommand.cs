using WebAccountingSystem.Server.DTOs;

namespace AccountingSystem.DTOs
{
    public class BaseCommand : Payload
    {
        public CancellationToken CancellationToken { get; set; }
    }
}
