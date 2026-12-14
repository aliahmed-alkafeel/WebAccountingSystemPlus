using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAccountingSystem.Server.Migrations
{
    /// <inheritdoc />
    public partial class remmemberme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GroupRoles_GroupGuid",
                table: "GroupRoles");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Items",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "GroupName",
                table: "Groups",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "AspNetUsers",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "RememberMe",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "RoleName",
                table: "AppRoles",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Vouchers_VoucherNumber_IsDeleted_DeletedAt",
                table: "Vouchers",
                columns: new[] { "VoucherNumber", "IsDeleted", "DeletedAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Items_Code_IsDeleted_DeletedAt",
                table: "Items",
                columns: new[] { "Code", "IsDeleted", "DeletedAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Groups_GroupName_IsDeleted_DeletedAt",
                table: "Groups",
                columns: new[] { "GroupName", "IsDeleted", "DeletedAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroupRoles_GroupGuid_RoleGuid_DeletedAt_IsDeleted",
                table: "GroupRoles",
                columns: new[] { "GroupGuid", "RoleGuid", "DeletedAt", "IsDeleted" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Currency_CurrencyName_IsDeleted_DeletedAt",
                table: "Currency",
                columns: new[] { "CurrencyName", "IsDeleted", "DeletedAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Currency_IsMain",
                table: "Currency",
                column: "IsMain",
                unique: true,
                filter: "[IsMain] = 1 AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name_IsDeleted_DeletedAt",
                table: "Categories",
                columns: new[] { "Name", "IsDeleted", "DeletedAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bills_BillNumber_IsDeleted_DeletedAt",
                table: "Bills",
                columns: new[] { "BillNumber", "IsDeleted", "DeletedAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_Email_IsDeleted_DeletedAt",
                table: "AspNetUsers",
                columns: new[] { "Email", "IsDeleted", "DeletedAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_PhoneNumber_IsDeleted_DeletedAt",
                table: "AspNetUsers",
                columns: new[] { "PhoneNumber", "IsDeleted", "DeletedAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_UserName_IsDeleted_DeletedAt",
                table: "AspNetUsers",
                columns: new[] { "UserName", "IsDeleted", "DeletedAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppRoles_RoleName_IsDeleted_DeletedAt",
                table: "AppRoles",
                columns: new[] { "RoleName", "IsDeleted", "DeletedAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountTrees_AccountCode_IsDeleted_DeletedAt",
                table: "AccountTrees",
                columns: new[] { "AccountCode", "IsDeleted", "DeletedAt" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Vouchers_VoucherNumber_IsDeleted_DeletedAt",
                table: "Vouchers");

            migrationBuilder.DropIndex(
                name: "IX_Items_Code_IsDeleted_DeletedAt",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Groups_GroupName_IsDeleted_DeletedAt",
                table: "Groups");

            migrationBuilder.DropIndex(
                name: "IX_GroupRoles_GroupGuid_RoleGuid_DeletedAt_IsDeleted",
                table: "GroupRoles");

            migrationBuilder.DropIndex(
                name: "IX_Currency_CurrencyName_IsDeleted_DeletedAt",
                table: "Currency");

            migrationBuilder.DropIndex(
                name: "IX_Currency_IsMain",
                table: "Currency");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Name_IsDeleted_DeletedAt",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Bills_BillNumber_IsDeleted_DeletedAt",
                table: "Bills");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_Email_IsDeleted_DeletedAt",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_PhoneNumber_IsDeleted_DeletedAt",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_UserName_IsDeleted_DeletedAt",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AppRoles_RoleName_IsDeleted_DeletedAt",
                table: "AppRoles");

            migrationBuilder.DropIndex(
                name: "IX_AccountTrees_AccountCode_IsDeleted_DeletedAt",
                table: "AccountTrees");

            migrationBuilder.DropColumn(
                name: "RememberMe",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Items",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "GroupName",
                table: "Groups",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "RoleName",
                table: "AppRoles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateIndex(
                name: "IX_GroupRoles_GroupGuid",
                table: "GroupRoles",
                column: "GroupGuid");
        }
    }
}
