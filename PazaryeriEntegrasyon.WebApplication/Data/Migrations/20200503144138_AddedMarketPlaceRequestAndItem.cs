using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedMarketPlaceRequestAndItem : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MarketplaceRequestResult",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    MarketPlace = table.Column<int>(nullable: false),
                    Result = table.Column<string>(nullable: true),
                    Date = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketplaceRequestResult", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MarketplaceRequestItem",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    MarketplaceRequestResultId = table.Column<int>(nullable: false),
                    ProductVariantID = table.Column<int>(nullable: false),
                    ProcessedAction = table.Column<int>(nullable: false),
                    Result = table.Column<string>(nullable: true),
                    OldValue = table.Column<int>(nullable: false),
                    NewValue = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketplaceRequestItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MarketplaceRequestItem_MarketplaceRequestResult_MarketplaceRequestResultId",
                        column: x => x.MarketplaceRequestResultId,
                        principalTable: "MarketplaceRequestResult",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MarketplaceRequestItem_ProductVariant_ProductVariantID",
                        column: x => x.ProductVariantID,
                        principalTable: "ProductVariant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceRequestItem_MarketplaceRequestResultId",
                table: "MarketplaceRequestItem",
                column: "MarketplaceRequestResultId");

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceRequestItem_ProductVariantID",
                table: "MarketplaceRequestItem",
                column: "ProductVariantID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MarketplaceRequestItem");

            migrationBuilder.DropTable(
                name: "MarketplaceRequestResult");
        }
    }
}
