using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class UniqueBarcodeForProductVariantBarcodeMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "ProductVariantBarcodeMapping",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariantBarcodeMapping_Barcode",
                table: "ProductVariantBarcodeMapping",
                column: "Barcode",
                unique: true,
                filter: "[Barcode] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductVariantBarcodeMapping_Barcode",
                table: "ProductVariantBarcodeMapping");

            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "ProductVariantBarcodeMapping",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
