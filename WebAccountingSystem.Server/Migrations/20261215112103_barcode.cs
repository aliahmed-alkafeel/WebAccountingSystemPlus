using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAccountingSystem.Server.Migrations
{
    /// <inheritdoc />
    public partial class barcode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Items_Code_IsDeleted_DeletedAt",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Items");

            migrationBuilder.AddColumn<string>(
                name: "Barcode",
                table: "Items",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Items_Barcode_IsDeleted_DeletedAt",
                table: "Items",
                columns: new[] { "Barcode", "IsDeleted", "DeletedAt" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Items_Barcode_IsDeleted_DeletedAt",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Barcode",
                table: "Items");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Items",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Items_Code_IsDeleted_DeletedAt",
                table: "Items",
                columns: new[] { "Code", "IsDeleted", "DeletedAt" },
                unique: true);
        }
    }
}
