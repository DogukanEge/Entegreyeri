using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AllowDuplicateForeignKeysOnCategoryPriceAdjust : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TrendyolPriceAdjustment_CategoryId",
                table: "CategoryPriceAdjustment");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryPriceAdjustment_CategoryId",
                table: "CategoryPriceAdjustment",
                column: "CategoryId",
                unique: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TrendyolPriceAdjustment_CategoryId",
                table: "CategoryPriceAdjustment");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryPriceAdjustment_CategoryId",
                table: "CategoryPriceAdjustment",
                column: "CategoryId",
                unique: true);
        }
    }
}
