using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedUniqueConstraintToTrendyolAttributeMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TrendyolAttributeMapping_ProductVariantId",
                table: "TrendyolAttributeMapping");

            migrationBuilder.CreateIndex(
                name: "IX_TrendyolAttributeMapping_ProductVariantId_AttributeId",
                table: "TrendyolAttributeMapping",
                columns: new[] { "ProductVariantId", "AttributeId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TrendyolAttributeMapping_ProductVariantId_AttributeId",
                table: "TrendyolAttributeMapping");

            migrationBuilder.CreateIndex(
                name: "IX_TrendyolAttributeMapping_ProductVariantId",
                table: "TrendyolAttributeMapping",
                column: "ProductVariantId");
        }
    }
}
