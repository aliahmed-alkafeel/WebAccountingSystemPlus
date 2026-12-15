using AccountingSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAccountingSystem.Server.Data.Configurations
{
    public sealed class ItemConfiguration : BaseEntityConfiguration<Item>
    {
        public override void Configure(EntityTypeBuilder<Item> builder)
        {
            base.Configure(builder);

            builder.ToTable("Items");

            builder.Property(x => x.CreatedById).IsRequired(false);
            builder.Property(x => x.CreatedAt).IsRequired(false);

            builder.Property(x => x.Name).HasMaxLength(200).IsRequired();

            builder.Property(x => x.Barcode).HasMaxLength(200).IsRequired();

            builder.HasIndex(x => new { x.Barcode, x.IsDeleted, x.DeletedAt })
                .IsUnique()
                .HasFilter(null);

            builder.Property(x => x.Price).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(x => x.IsActive).IsRequired();

            builder.HasOne(x => x.Category)
                .WithMany(x => x.Items)
                .HasForeignKey(x => x.CategoryGuid)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
