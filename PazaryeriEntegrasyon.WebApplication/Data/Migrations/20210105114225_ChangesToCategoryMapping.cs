using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChangesToCategoryMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VariantCategoryMapping_ProductVariantId",
                table: "VariantCategoryMapping");

            migrationBuilder.AlterColumn<long>(
                name: "MarketplaceCategoryId",
                table: "VariantCategoryMapping",
                nullable: false,
                oldClrType: typeof(int));

            migrationBuilder.CreateIndex(
                name: "IX_VariantCategoryMapping_ProductVariantId",
                table: "VariantCategoryMapping",
                column: "ProductVariantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VariantCategoryMapping_ProductVariantId",
                table: "VariantCategoryMapping");

            migrationBuilder.AlterColumn<int>(
                name: "MarketplaceCategoryId",
                table: "VariantCategoryMapping",
                nullable: false,
                oldClrType: typeof(long));

            migrationBuilder.CreateIndex(
                name: "IX_VariantCategoryMapping_ProductVariantId",
                table: "VariantCategoryMapping",
                column: "ProductVariantId",
                unique: true);
        }
    }
}
