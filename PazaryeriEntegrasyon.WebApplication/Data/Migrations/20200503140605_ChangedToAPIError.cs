using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChangedToAPIError : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APIError_Product_ProductId",
                table: "APIError");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "APIError",
                newName: "ProductVariantId");

            migrationBuilder.RenameColumn(
                name: "ErrorCod",
                table: "APIError",
                newName: "ErrorCode");

            migrationBuilder.RenameIndex(
                name: "IX_APIError_ProductId",
                table: "APIError",
                newName: "IX_APIError_ProductVariantId");

            migrationBuilder.AddForeignKey(
                name: "FK_APIError_ProductVariant_ProductVariantId",
                table: "APIError",
                column: "ProductVariantId",
                principalTable: "ProductVariant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APIError_ProductVariant_ProductVariantId",
                table: "APIError");

            migrationBuilder.RenameColumn(
                name: "ProductVariantId",
                table: "APIError",
                newName: "ProductId");

            migrationBuilder.RenameColumn(
                name: "ErrorCode",
                table: "APIError",
                newName: "ErrorCod");

            migrationBuilder.RenameIndex(
                name: "IX_APIError_ProductVariantId",
                table: "APIError",
                newName: "IX_APIError_ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_APIError_Product_ProductId",
                table: "APIError",
                column: "ProductId",
                principalTable: "Product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
