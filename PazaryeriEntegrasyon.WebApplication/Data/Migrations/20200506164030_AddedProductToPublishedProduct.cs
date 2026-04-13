using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedProductToPublishedProduct : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductId",
                table: "PublishedProduct",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PublishedProduct_ProductId",
                table: "PublishedProduct",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_PublishedProduct_Product_ProductId",
                table: "PublishedProduct",
                column: "ProductId",
                principalTable: "Product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PublishedProduct_Product_ProductId",
                table: "PublishedProduct");

            migrationBuilder.DropIndex(
                name: "IX_PublishedProduct_ProductId",
                table: "PublishedProduct");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "PublishedProduct");
        }
    }
}
