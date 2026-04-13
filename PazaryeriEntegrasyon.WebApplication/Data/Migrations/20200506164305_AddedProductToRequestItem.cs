using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedProductToRequestItem : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "MarketplaceRequestItem",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceRequestItem_ProductId",
                table: "MarketplaceRequestItem",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_MarketplaceRequestItem_Product_ProductId",
                table: "MarketplaceRequestItem",
                column: "ProductId",
                principalTable: "Product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MarketplaceRequestItem_Product_ProductId",
                table: "MarketplaceRequestItem");

            migrationBuilder.DropIndex(
                name: "IX_MarketplaceRequestItem_ProductId",
                table: "MarketplaceRequestItem");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "MarketplaceRequestItem");
        }
    }
}
