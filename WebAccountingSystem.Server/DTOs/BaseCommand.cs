using WebAccountingSystem.Server.DTOs;

namespace AccountingSystem.DTOs
{
    public class BaseCommand : CommandAndDtoWrapper
    {
        public CancellationToken CancellationToken { get; set; }
    }
}