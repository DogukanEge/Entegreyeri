using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddKorgunConfigurationVS : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EnableVirtualStock",
                table: "KorgunConfiguration",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "VirtualStockBreakdownCount",
                table: "KorgunConfiguration",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VirtualStockCount",
                table: "KorgunConfiguration",
                nullable: false,
                defaultValue: 1);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnableVirtualStock",
                table: "KorgunConfiguration");

            migrationBuilder.DropColumn(
                name: "VirtualStockBreakdownCount",
                table: "KorgunConfiguration");

            migrationBuilder.DropColumn(
                name: "VirtualStockCount",
                table: "KorgunConfiguration");
        }
    }
}
