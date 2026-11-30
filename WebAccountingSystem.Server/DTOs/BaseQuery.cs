namespace AccountingSystem.DTOs
{
    public class BaseQuery : Payload
    {
        public CancellationToken CancellationToken { get; set; }
    }
}
