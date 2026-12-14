using AccountingSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAccountingSystem.Server.Data.Configurations
{
    public sealed class CategoryConfiguration : BaseEntityConfiguration<Category>
    {
        public override void Configure(EntityTypeBuilder<Category> builder)
        {
            base.Configure(builder);

            builder.ToTable("Categories");

            builder.Property(x => x.CreatedById).IsRequired(false);
            builder.Property(x => x.CreatedAt).IsRequired(false);

            builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
            builder.Property(x => x.IsActive).IsRequired();

            builder.HasIndex(x => new { x.Name, x.IsDeleted, x.DeletedAt })
                .IsUnique()
                .HasFilter(null);
        }
    }
}
