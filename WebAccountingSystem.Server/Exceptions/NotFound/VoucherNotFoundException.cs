namespace AccountingSystem.Exceptions.NotFound
{
    public sealed class VoucherNotFoundException : NotFoundException
    {
        public VoucherNotFoundException(Guid voucherId)
            : base($"The voucher with id: {voucherId} doesn't exist in the database.")
        {
        }
    }
}
