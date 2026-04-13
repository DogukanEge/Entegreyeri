using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedVariantToTrendyolAttributeMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductVariantId",
                table: "TrendyolAttributeMapping",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TrendyolAttributeMapping_ProductVariantId",
                table: "TrendyolAttributeMapping",
                column: "ProductVariantId");

            ///https://stackoverflow.com/questions/41711772/entity-framework-core-cascade-delete-one-to-many-relationship
            migrationBuilder.AddForeignKey(
                name: "FK_TrendyolAttributeMapping_ProductVariant_ProductVariantId",
                table: "TrendyolAttributeMapping",
                column: "ProductVariantId",
                principalTable: "ProductVariant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrendyolAttributeMapping_ProductVariant_ProductVariantId",
                table: "TrendyolAttributeMapping");

            migrationBuilder.DropIndex(
                name: "IX_TrendyolAttributeMapping_ProductVariantId",
                table: "TrendyolAttributeMapping");

            migrationBuilder.DropColumn(
                name: "ProductVariantId",
                table: "TrendyolAttributeMapping");
        }
    }
}
