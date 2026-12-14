using AccountingSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAccountingSystem.Server.Data.Configurations
{
    public sealed class AccountsTreeConfiguration : BaseEntityConfiguration<AccountsTree>
    {
        public override void Configure(EntityTypeBuilder<AccountsTree> builder)
        {
            base.Configure(builder);

            builder.ToTable("AccountTrees");

            builder.Property(x => x.CreatedById).IsRequired(false);
            builder.Property(x => x.CreatedAt).IsRequired(false);

            builder.Property(x => x.AccountCode).HasMaxLength(50).IsRequired();

            builder.HasIndex(x => new { x.AccountCode, x.IsDeleted, x.DeletedAt })
                .IsUnique()
                .HasFilter(null);

            builder.Property(x => x.AccountName).HasMaxLength(200).IsRequired();

            builder.Property(x => x.IsLeaf).IsRequired();
            builder.Property(x => x.IsActive).IsRequired();

            builder.HasOne(x => x.Parent)
                .WithMany()
                .HasForeignKey(x => x.ParentGuid)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.ClientSetNull);
        }
    }
}
