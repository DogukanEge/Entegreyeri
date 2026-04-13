using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedGeneratedAttributesToProductVariant : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DerivedFromVariantId",
                table: "ProductVariant",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneratedDescription",
                table: "ProductVariant",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GeneratedName",
                table: "ProductVariant",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariant_DerivedFromVariantId",
                table: "ProductVariant",
                column: "DerivedFromVariantId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductVariant_ProductVariant_DerivedFromVariantId",
                table: "ProductVariant",
                column: "DerivedFromVariantId",
                principalTable: "ProductVariant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductVariant_ProductVariant_DerivedFromVariantId",
                table: "ProductVariant");

            migrationBuilder.DropIndex(
                name: "IX_ProductVariant_DerivedFromVariantId",
                table: "ProductVariant");

            migrationBuilder.DropColumn(
                name: "DerivedFromVariantId",
                table: "ProductVariant");

            migrationBuilder.DropColumn(
                name: "GeneratedDescription",
                table: "ProductVariant");

            migrationBuilder.DropColumn(
                name: "GeneratedName",
                table: "ProductVariant");
        }
    }
}
