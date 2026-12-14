using AccountingSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAccountingSystem.Server.Data.Configurations
{
    public sealed class CurrencyConfiguration : BaseEntityConfiguration<Currency>
    {
        public override void Configure(EntityTypeBuilder<Currency> builder)
        {
            base.Configure(builder);

            builder.ToTable("Currency");

            builder.Property(x => x.CreatedById).IsRequired(false);
            builder.Property(x => x.CreatedAt).IsRequired(false);

            builder.Property(x => x.CurrencyName).HasMaxLength(50).IsRequired();

            builder.Property(x => x.CurrencySymbol).HasMaxLength(10).IsRequired();

            builder.Property(x => x.CurrencyEqual).HasColumnType("decimal(18,6)").IsRequired();
            builder.Property(x => x.IsMain).IsRequired();
            builder.Property(x => x.IsActive).IsRequired();

            builder.HasIndex(x => new { x.CurrencyName, x.IsDeleted, x.DeletedAt })
                .IsUnique()
                .HasFilter(null);

            builder.HasIndex(x => x.IsMain)
                .IsUnique()
                .HasFilter("[IsMain] = 1 AND [IsDeleted] = 0");
        }
    }
}
