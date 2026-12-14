using AccountingSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAccountingSystem.Server.Data.Configurations
{
    public sealed class GroupRoleConfiguration : BaseEntityConfiguration<GroupRole>
    {
        public override void Configure(EntityTypeBuilder<GroupRole> builder)
        {
            base.Configure(builder);

            builder.ToTable("GroupRoles");

            builder.HasIndex(x => new { x.GroupGuid, x.RoleGuid, x.DeletedAt, x.IsDeleted })
                .IsUnique()
                .HasFilter(null);

            builder.HasOne(x => x.Group)
                .WithMany(x => x.GroupRoles)
                .HasForeignKey(x => x.GroupGuid)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Role)
                .WithMany()
                .HasForeignKey(x => x.RoleGuid)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
