using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedAdjustmentPercentageToMarketplaceProductPrice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "SalePrice",
                table: "MarketplaceProductPrice",
                nullable: true,
                oldClrType: typeof(double));

            migrationBuilder.AddColumn<int>(
                name: "AdjustmentPercentage",
                table: "MarketplaceProductPrice",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdjustmentPercentage",
                table: "MarketplaceProductPrice");

            migrationBuilder.AlterColumn<double>(
                name: "SalePrice",
                table: "MarketplaceProductPrice",
                nullable: false,
                oldClrType: typeof(double),
                oldNullable: true);
        }
    }
}
