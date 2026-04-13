using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class RemovedProductFromAPIError : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APIError_ProductVariant_ProductVariantId",
                table: "APIError");

            migrationBuilder.DropIndex(
                name: "IX_APIError_ProductVariantId",
                table: "APIError");

            migrationBuilder.DropColumn(
                name: "ProductVariantId",
                table: "APIError");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductVariantId",
                table: "APIError",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_APIError_ProductVariantId",
                table: "APIError",
                column: "ProductVariantId");

            migrationBuilder.AddForeignKey(
                name: "FK_APIError_ProductVariant_ProductVariantId",
                table: "APIError",
                column: "ProductVariantId",
                principalTable: "ProductVariant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
