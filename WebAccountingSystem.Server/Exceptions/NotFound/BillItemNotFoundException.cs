namespace AccountingSystem.Exceptions.NotFound
{
    public sealed class BillItemNotFoundException : NotFoundException
    {
        public BillItemNotFoundException(Guid billItemId)
            : base($"The bill item with id: {billItemId} doesn't exist in the database.")
        {
        }
    }
}
