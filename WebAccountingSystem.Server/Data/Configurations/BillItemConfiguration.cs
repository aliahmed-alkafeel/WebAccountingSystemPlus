using AccountingSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAccountingSystem.Server.Data.Configurations
{
    public sealed class BillItemConfiguration : BaseEntityConfiguration<BillItem>
    {
        public override void Configure(EntityTypeBuilder<BillItem> builder)
        {
            base.Configure(builder);

            builder.ToTable("BillItems");

            builder.Property(x => x.Qty).IsRequired();
            builder.Property(x => x.Price).HasColumnType("decimal(18,2)").IsRequired();

            builder.HasOne(x => x.Bill)
                .WithMany(x => x.BillItems)
                .HasForeignKey(x => x.BillGuid)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Item)
                .WithMany(x => x.BillItems)
                .HasForeignKey(x => x.ItemGuid)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
