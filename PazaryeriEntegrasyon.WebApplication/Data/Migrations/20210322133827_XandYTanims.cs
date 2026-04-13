using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class XandYTanims : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "XTanim",
                table: "MarketplaceGeneralMapping",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YTanim",
                table: "MarketplaceGeneralMapping",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "XTanim",
                table: "MarketplaceGeneralMapping");

            migrationBuilder.DropColumn(
                name: "YTanim",
                table: "MarketplaceGeneralMapping");
        }
    }
}
