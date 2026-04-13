using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedUniqueConstraintToSKUMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceSKUMapping_Marketplace_ProductId",
                table: "MarketplaceSKUMapping",
                columns: new[] { "Marketplace", "ProductId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MarketplaceSKUMapping_Marketplace_ProductId",
                table: "MarketplaceSKUMapping");
        }
    }
}
