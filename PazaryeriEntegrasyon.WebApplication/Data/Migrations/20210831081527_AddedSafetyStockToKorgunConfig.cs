using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedSafetyStockToKorgunConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SafetyStockAmount",
                table: "KorgunConfiguration",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "UseSafetyStock",
                table: "KorgunConfiguration",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SafetyStockAmount",
                table: "KorgunConfiguration");

            migrationBuilder.DropColumn(
                name: "UseSafetyStock",
                table: "KorgunConfiguration");
        }
    }
}
