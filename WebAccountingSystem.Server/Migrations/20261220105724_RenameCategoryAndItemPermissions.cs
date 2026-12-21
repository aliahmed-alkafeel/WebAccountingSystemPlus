using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAccountingSystem.Server.Migrations
{
    public partial class RenameCategoryAndItemPermissions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [AppRoles] SET [RoleName] = N'عرض المواد' WHERE [RoleName] = N'عرض الأصناف' AND [IsDeleted] = 0;
                UPDATE [AppRoles] SET [RoleName] = N'إدارة المواد' WHERE [RoleName] = N'إدارة الأصناف' AND [IsDeleted] = 0;
                UPDATE [AppRoles] SET [RoleName] = N'عرض الأصناف' WHERE [RoleName] = N'عرض الفئات' AND [IsDeleted] = 0;
                UPDATE [AppRoles] SET [RoleName] = N'إدارة الأصناف' WHERE [RoleName] = N'إدارة الفئات' AND [IsDeleted] = 0;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE [AppRoles] SET [RoleName] = N'عرض الفئات' WHERE [RoleName] = N'عرض الأصناف' AND [IsDeleted] = 0;
                UPDATE [AppRoles] SET [RoleName] = N'إدارة الفئات' WHERE [RoleName] = N'إدارة الأصناف' AND [IsDeleted] = 0;
                UPDATE [AppRoles] SET [RoleName] = N'عرض الأصناف' WHERE [RoleName] = N'عرض المواد' AND [IsDeleted] = 0;
                UPDATE [AppRoles] SET [RoleName] = N'إدارة الأصناف' WHERE [RoleName] = N'إدارة المواد' AND [IsDeleted] = 0;
                """);
        }
    }
}
