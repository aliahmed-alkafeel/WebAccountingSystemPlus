namespace AccountingSystem.DTOs
{
    public class BaseCommand : BaseDto
    {
        public CancellationToken CancellationToken { get; set; }

    }
}
