using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedUniqueToBrandPriceAdjustment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_BrandPriceAdjustment_Marketplace_PriceAdjustmentType_BrandId",
                table: "BrandPriceAdjustment",
                columns: new[] { "Marketplace", "PriceAdjustmentType", "BrandId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BrandPriceAdjustment_Marketplace_PriceAdjustmentType_BrandId",
                table: "BrandPriceAdjustment");
        }
    }
}
