using AccountingSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAccountingSystem.Server.Data.Configurations
{
    public sealed class GroupConfiguration : BaseEntityConfiguration<Group>
    {
        public override void Configure(EntityTypeBuilder<Group> builder)
        {
            base.Configure(builder);

            builder.ToTable("Groups");

            builder.Property(x => x.GroupName).IsRequired();

            builder.HasIndex(x => new { x.GroupName, x.IsDeleted, x.DeletedAt })
                .IsUnique()
                .HasFilter(null);
        }
    }
}
