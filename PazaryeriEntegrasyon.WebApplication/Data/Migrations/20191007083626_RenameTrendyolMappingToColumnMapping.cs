using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class RenameTrendyolMappingToColumnMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BrandColumn",
                table: "TrendyolMapping",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CategoryColumn",
                table: "TrendyolMapping",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BrandColumn",
                table: "TrendyolMapping");

            migrationBuilder.DropColumn(
                name: "CategoryColumn",
                table: "TrendyolMapping");
        }
    }
}
