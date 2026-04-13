using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class RemovedMarketplaceActivateQueue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MarketplaceProductActivateQueue");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MarketplaceProductActivateQueue",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    Marketplace = table.Column<int>(nullable: false),
                    ProductVariantId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketplaceProductActivateQueue", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MarketplaceProductActivateQueue_ProductVariant_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalTable: "ProductVariant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceProductActivateQueue_ProductVariantId",
                table: "MarketplaceProductActivateQueue",
                column: "ProductVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceProductActivateQueue_Marketplace_ProductVariantId",
                table: "MarketplaceProductActivateQueue",
                columns: new[] { "Marketplace", "ProductVariantId" },
                unique: true);
        }
    }
}
