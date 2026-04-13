using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedXYCodesToGeneralMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MarketplaceGeneralMapping_Marketplace_CategoryId_AttributeId",
                table: "MarketplaceGeneralMapping");

            migrationBuilder.AddColumn<string>(
                name: "XKod",
                table: "MarketplaceGeneralMapping",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YKod",
                table: "MarketplaceGeneralMapping",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceGeneralMapping_Marketplace_CategoryId_AttributeId_XKod",
                table: "MarketplaceGeneralMapping",
                columns: new[] { "Marketplace", "CategoryId", "AttributeId", "XKod" },
                unique: true,
                filter: "[AttributeId] IS NOT NULL AND [XKod] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceGeneralMapping_Marketplace_CategoryId_AttributeId_YKod",
                table: "MarketplaceGeneralMapping",
                columns: new[] { "Marketplace", "CategoryId", "AttributeId", "YKod" },
                unique: true,
                filter: "[AttributeId] IS NOT NULL AND [YKod] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MarketplaceGeneralMapping_Marketplace_CategoryId_AttributeId_XKod",
                table: "MarketplaceGeneralMapping");

            migrationBuilder.DropIndex(
                name: "IX_MarketplaceGeneralMapping_Marketplace_CategoryId_AttributeId_YKod",
                table: "MarketplaceGeneralMapping");

            migrationBuilder.DropColumn(
                name: "XKod",
                table: "MarketplaceGeneralMapping");

            migrationBuilder.DropColumn(
                name: "YKod",
                table: "MarketplaceGeneralMapping");

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceGeneralMapping_Marketplace_CategoryId_AttributeId",
                table: "MarketplaceGeneralMapping",
                columns: new[] { "Marketplace", "CategoryId", "AttributeId" },
                unique: true,
                filter: "[AttributeId] IS NOT NULL");
        }
    }
}
