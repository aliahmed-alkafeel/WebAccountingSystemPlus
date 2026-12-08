using AccountingSystem.DTOs;

namespace WebAccountingSystem.Server.DTOs
{
    public class CommandAndDtoWrapper : Payload
    {
        public Guid Id { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
