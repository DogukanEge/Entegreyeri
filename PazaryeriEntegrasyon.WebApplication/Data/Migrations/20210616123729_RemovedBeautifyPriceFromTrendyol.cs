using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class RemovedBeautifyPriceFromTrendyol : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BeautifyPrices",
                table: "TrendyolConfiguration");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "BeautifyPrices",
                table: "TrendyolConfiguration",
                maxLength: 3,
                nullable: false,
                defaultValue: false);
        }
    }
}
