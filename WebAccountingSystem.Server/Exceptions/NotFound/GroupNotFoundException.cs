namespace AccountingSystem.Exceptions.NotFound
{
    public sealed class GroupNotFoundException : NotFoundException
    {
        public GroupNotFoundException(Guid groupId)
            : base($"The group with id: {groupId} doesn't exist in the database.")
        {
        }
    }
}
