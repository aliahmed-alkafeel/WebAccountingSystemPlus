using AccountingSystem.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AccountingSystem.Data
{
    public class AccountantDbContext : IdentityDbContext<Employee, IdentityRole<Guid>, Guid>
    {
        public AccountantDbContext(DbContextOptions<AccountantDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<BillItem> BillItems { get; set; }
        public DbSet<Voucher> Vouchers { get; set; }
        public DbSet<AccountsTree> AccountTrees { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Role> AppRoles { get; set; }
        public DbSet<GroupRole> GroupRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetProperties())
                .Where(p => p.Name == "Notes" && p.ClrType == typeof(string))
                .ToList()
                .ForEach(p =>
                {
                    p.IsNullable = true;
                    p.SetMaxLength(500);
                });
            base.OnModelCreating(modelBuilder);
        }
    }
}
