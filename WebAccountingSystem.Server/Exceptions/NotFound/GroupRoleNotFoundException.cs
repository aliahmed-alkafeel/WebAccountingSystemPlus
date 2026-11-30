namespace AccountingSystem.Exceptions.NotFound
{
    public sealed class GroupRoleNotFoundException : NotFoundException
    {
        public GroupRoleNotFoundException(Guid groupRoleId)
            : base($"The group role with id: {groupRoleId} doesn't exist in the database.")
        {
        }
    }
}
