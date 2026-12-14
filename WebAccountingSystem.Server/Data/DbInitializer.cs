using AccountingSystem.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
namespace AccountingSystem.Data
{
    public static class DbInitializer
    {
        public static async Task<bool> SeedAsync(IServiceProvider services)
        {
            using (var scope = services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AccountantDbContext>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Employee>>();
                var adminId = Guid.NewGuid();
                var now = DateTime.Now;
                var existingRoles = await context.AppRoles.Select(r => r.RoleName).ToListAsync();
                var rolesToAdd = UserRole.All
                    .Where(r => !existingRoles.Contains(r)).Select(r => new Role
                {
                    RoleName = r,
                    CreatedById = adminId,
                    CreatedAt = now
                }).ToList();
                if (rolesToAdd.Count > 0)
                {
                    await context.AppRoles.AddRangeAsync(rolesToAdd);
                    await context.SaveChangesAsync();
                }

                var existingGroups = await context.Groups.Select(r => r.GroupName).ToListAsync();
                var groupsToAdd = InitUserGroup.All.Where(r => !existingGroups.Contains(r))
                    .Select(r => new Group
                    {
                        GroupName = r,
                        CreatedById = adminId,
                        CreatedAt = now
                    }).ToList();
                if (groupsToAdd.Count > 0)
                {
                    await context.Groups.AddRangeAsync(groupsToAdd);
                    await context.SaveChangesAsync();
                }

                var adminGroup = await context.Groups.FirstOrDefaultAsync(g => g.GroupName == InitUserGroup.Administrator);
                if (adminGroup is null)
                {
                    adminGroup = new Group
                    {
                        GroupName = InitUserGroup.Administrator
                    };
                    await context.Groups.AddAsync(adminGroup);
                    await context.SaveChangesAsync();
                }

                var allRoles = await context.AppRoles.ToListAsync();
                var existingRoleIds = await context.GroupRoles.Where(gr => gr.GroupGuid == adminGroup.Id)
                    .Select(gr => gr.RoleGuid).ToListAsync();
                var groupRolesToAdd = allRoles
                    .Where(r => !existingRoleIds.Contains(r.Id)).Select(r => new GroupRole
                {
                    GroupGuid = adminGroup.Id,
                    RoleGuid = r.Id,
                    CreatedById = adminId,
                    CreatedAt = now
                    }).ToList();
                if (groupRolesToAdd.Count > 0)
                {
                    context.GroupRoles.AddRange(groupRolesToAdd);
                    await context.SaveChangesAsync();
                }

                var admin = await context.Employees.FirstOrDefaultAsync(e => e.UserName == "admin");
                if (admin is null)
                {
                    admin = new Employee
                    {
                        Id = adminId,
                        GroupGuid = adminGroup.Id,
                        UserName = "admin",
                        Email = "ali3993100@gmail.com",
                        FirstName = "مدير",
                        LastName = "النظام",
                        PhoneNumber = "02893928934",
                        EmployeeStartingDate = now,
                        CreatedById = adminId,
                        CreatedAt = now
                    };
                    var password = Environment.GetEnvironmentVariable("ACCOUNTING_ADMIN_PASSWORD");

                    if (string.IsNullOrWhiteSpace(password))
                    {
                        throw new InvalidOperationException(
                            "Admin password environment variable is missing.");
                    }

                    var result = await userManager.CreateAsync(admin, password);

                    if (!result.Succeeded)
                    {
                        var errors = string.Join(". ",
                            result.Errors.Select(x => x.Description));

                        throw new InvalidOperationException(
                            $"Failed to create admin account: {errors}");
                    }
                }
                else
                {
                    admin.ModifiedDate = DateTime.Now;
                    admin.ModifiedById = admin.Id;
                }

                return await context.SaveChangesAsync() > 0;
            }
        }
    }
}
