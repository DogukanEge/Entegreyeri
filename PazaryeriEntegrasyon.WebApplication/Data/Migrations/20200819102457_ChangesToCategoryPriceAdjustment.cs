using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChangesToCategoryPriceAdjustment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Marketplace",
                table: "TrendyolPriceAdjustment",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.RenameTable(name:"TrendyolPriceAdjustment", newName: "CategoryPriceAdjustment");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Marketplace",
                table: "TrendyolPriceAdjustment");
        }
    }
}
