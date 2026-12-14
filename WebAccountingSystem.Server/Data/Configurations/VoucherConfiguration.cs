using AccountingSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAccountingSystem.Server.Data.Configurations
{
    public sealed class VoucherConfiguration : BaseEntityConfiguration<Voucher>
    {
        public override void Configure(EntityTypeBuilder<Voucher> builder)
        {
            base.Configure(builder);

            builder.ToTable("Vouchers");

            builder.Property(x => x.CreatedById).IsRequired(false);
            builder.Property(x => x.CreatedAt).IsRequired(false);

            builder.Property(x => x.VoucherNumber).HasMaxLength(50).IsRequired();

            builder.HasIndex(x => new { x.VoucherNumber, x.IsDeleted, x.DeletedAt })
                .IsUnique()
                .HasFilter(null);

            builder.Property(x => x.VoucherType).HasMaxLength(20).IsRequired();

            builder.Property(x => x.Amount).IsRequired();
            builder.Property(x => x.CurrencyEqualValue).HasColumnType("decimal(18,6)").IsRequired();
            builder.Property(x => x.Date).IsRequired();

            builder.HasOne(x => x.AccountTree)
                .WithMany(x => x.Vouchers)
                .HasForeignKey(x => x.AccountTreeGuid)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Currency)
                .WithMany(x => x.Vouchers)
                .HasForeignKey(x => x.CurrencyGuid)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
