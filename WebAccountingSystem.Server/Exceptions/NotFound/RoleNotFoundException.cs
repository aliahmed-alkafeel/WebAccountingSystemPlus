namespace AccountingSystem.Exceptions.NotFound
{
    public sealed class RoleNotFoundException : NotFoundException
    {
        public RoleNotFoundException(Guid roleId)
            : base($"The role with id: {roleId} doesn't exist in the database.")
        {
        }
    }
}
