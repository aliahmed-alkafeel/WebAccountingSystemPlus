using AccountingSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAccountingSystem.Server.Data.Configurations
{
    public sealed class BillConfiguration : BaseEntityConfiguration<Bill>
    {
        public override void Configure(EntityTypeBuilder<Bill> builder)
        {
            base.Configure(builder);

            builder.ToTable("Bills");

            builder.Property(x => x.CreatedById).IsRequired(false);
            builder.Property(x => x.CreatedAt).IsRequired(false);

            builder.Property(x => x.BillNumber).IsRequired();

            builder.HasIndex(x => new { x.BillNumber, x.IsDeleted, x.DeletedAt })
                .IsUnique()
                .HasFilter(null);
            builder.Property(x => x.BillType).HasMaxLength(10).IsRequired();
            builder.Property(x => x.CurrencyEqualValue).HasColumnType("decimal(18,6)").IsRequired();
            builder.Property(x => x.Date).IsRequired();

            builder.HasOne(x => x.AccountTree)
                .WithMany(x => x.Bills)
                .HasForeignKey(x => x.AccountTreeGuid)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Currency)
                .WithMany(x => x.Bills)
                .HasForeignKey(x => x.CurrencyGuid)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
