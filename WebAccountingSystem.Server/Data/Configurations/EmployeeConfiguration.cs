using AccountingSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAccountingSystem.Server.Data.Configurations
{
    public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(x => x.FirstName).IsRequired();
            builder.Property(x => x.LastName).IsRequired();
            builder.Property(x => x.EmployeeStartingDate).IsRequired();

            builder.Property(x => x.UserName).IsRequired();
            builder.Property(x => x.Email).IsRequired();
            builder.Property(x => x.PhoneNumber).IsRequired();
            builder.Property(x => x.PasswordHash).IsRequired();

            builder.HasIndex(x => new { x.Email, x.IsDeleted, x.DeletedAt })
                .IsUnique()
                .HasFilter(null);

            builder.HasIndex(x => new { x.UserName, x.IsDeleted, x.DeletedAt })
                .IsUnique()
                .HasFilter(null);

            builder.HasIndex(x => new { x.PhoneNumber, x.IsDeleted, x.DeletedAt })
                .IsUnique()
                .HasFilter(null);

            builder.Property(x => x.EmailConfirmed).IsRequired();
            builder.Property(x => x.PhoneNumberConfirmed).IsRequired();
            builder.Property(x => x.TwoFactorEnabled).IsRequired();
            builder.Property(x => x.LockoutEnabled).IsRequired();
            builder.Property(x => x.AccessFailedCount).IsRequired();

            builder.Property(x => x.CreatedById).IsRequired();
            builder.Property(x => x.CreatedAt).IsRequired();
            builder.Property(x => x.IsDeleted).IsRequired();
            builder.Property(x => x.Notes).HasMaxLength(500).IsRequired(false);

            builder.HasOne(x => x.Group)
                .WithMany(x => x.Employees)
                .HasForeignKey(x => x.GroupGuid)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
