namespace AccountingSystem.Exceptions.NotFound
{
    public sealed class BillNotFoundException : NotFoundException
    {
        public BillNotFoundException(Guid billId)
            : base($"The bill with id: {billId} doesn't exist in the database.")
        {
        }
    }
}
