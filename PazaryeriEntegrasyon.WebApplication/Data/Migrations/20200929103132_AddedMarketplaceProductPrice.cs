using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedMarketplaceProductPrice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MarketplaceProductPrice",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    SalePrice = table.Column<double>(nullable: false),
                    ListPrice = table.Column<double>(nullable: true),
                    Marketplace = table.Column<int>(nullable: false),
                    ProductVariantId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketplaceProductPrice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MarketplaceProductPrice_ProductVariant_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalTable: "ProductVariant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceProductPrice_ProductVariantId",
                table: "MarketplaceProductPrice",
                column: "ProductVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceProductPrice_Marketplace_ProductVariantId",
                table: "MarketplaceProductPrice",
                columns: new[] { "Marketplace", "ProductVariantId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MarketplaceProductPrice");
        }
    }
}
