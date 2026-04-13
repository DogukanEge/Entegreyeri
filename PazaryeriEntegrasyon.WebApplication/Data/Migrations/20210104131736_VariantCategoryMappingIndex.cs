using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class VariantCategoryMappingIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_VariantCategoryMapping_Marketplace_ProductVariantId",
                table: "VariantCategoryMapping",
                columns: new[] { "Marketplace", "ProductVariantId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VariantCategoryMapping_Marketplace_ProductVariantId",
                table: "VariantCategoryMapping");
        }
    }
}
