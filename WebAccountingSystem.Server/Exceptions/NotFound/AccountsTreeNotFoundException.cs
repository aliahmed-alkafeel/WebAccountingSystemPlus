namespace AccountingSystem.Exceptions.NotFound
{
    public sealed class AccountsTreeNotFoundException : NotFoundException
    {
        public AccountsTreeNotFoundException(Guid accountsTreeId)
            : base($"The accounts tree with id: {accountsTreeId} doesn't exist in the database.")
        {
        }
    }
}
