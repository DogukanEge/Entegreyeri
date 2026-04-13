using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedCustomToTrendyolAttMapAndMovedPriceToVariants : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustomValue",
                table: "TrendyolAttributeMapping",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Price",
                table: "ProductVariant",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Price2",
                table: "ProductVariant",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Price3",
                table: "ProductVariant",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustomValue",
                table: "TrendyolAttributeMapping");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "ProductVariant");

            migrationBuilder.DropColumn(
                name: "Price2",
                table: "ProductVariant");

            migrationBuilder.DropColumn(
                name: "Price3",
                table: "ProductVariant");
        }
    }
}
