namespace AccountingSystem.Exceptions.NotFound
{
    public sealed class CurrencyNotFoundException : NotFoundException
    {
        public CurrencyNotFoundException(Guid currencyId)
            : base($"The currency with id: {currencyId} doesn't exist in the database.")
        {
        }
    }
}
