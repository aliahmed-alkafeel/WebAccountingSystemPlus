namespace AccountingSystem.Entities
{
    public interface IBaseEntity
    {
        Guid Id { get; set; }
        Guid? CreatedById { get; set; }
        DateTime? CreatedAt { get; set; }
        Guid? ModifiedById { get; set; }
        DateTime? ModifiedDate { get; set; }
        bool IsDeleted { get; set; }
        Guid? DeletedById { get; set; }
        DateTime? DeletedAt { get; set; }
    }
}
