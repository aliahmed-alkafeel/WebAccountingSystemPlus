using AccountingSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAccountingSystem.Server.Data.Configurations
{
    public sealed class RoleConfiguration : BaseEntityConfiguration<Role>
    {
        public override void Configure(EntityTypeBuilder<Role> builder)
        {
            base.Configure(builder);

            builder.ToTable("AppRoles");

            builder.Property(x => x.RoleName).IsRequired();

            builder.HasIndex(x => new { x.RoleName, x.IsDeleted, x.DeletedAt })
                .IsUnique()
                .HasFilter(null);
        }
    }
}
