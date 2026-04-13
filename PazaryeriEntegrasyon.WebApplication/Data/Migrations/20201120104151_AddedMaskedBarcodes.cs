using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedMaskedBarcodes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OnSaleProducts");

            migrationBuilder.DropIndex(
                name: "IX_PublishedProduct_ProductVariantId",
                table: "PublishedProduct");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "PublishedProduct",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ProductVariantBarcodeMapping",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ProductVariantId = table.Column<int>(nullable: false),
                    Barcode = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductVariantBarcodeMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductVariantBarcodeMapping_ProductVariant_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalTable: "ProductVariant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PublishedProduct_ProductVariantId_Marketplace",
                table: "PublishedProduct",
                columns: new[] { "ProductVariantId", "Marketplace" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariantBarcodeMapping_ProductVariantId",
                table: "ProductVariantBarcodeMapping",
                column: "ProductVariantId",
                unique: true);

            migrationBuilder.Sql("INSERT INTO ProductVariantBarcodeMapping" +
                                " (ProductVariantId, Barcode)" +
                                " (SELECT PublishedProduct.ProductVariantId, ProductVariant.Barcode FROM PublishedProduct" +
                                " INNER JOIN ProductVariant ON PublishedProduct.ProductVariantId = ProductVariant.Id)");

            migrationBuilder.Sql("DELETE" +
                                " From PublishedProduct" +
                                " Where Id In" +
                                " (" +
                                " Select MIN(Id)" +
                                " FROM PublishedProduct" +
                                " GROUP BY" +
                                "    ProductVariantId," +
                                "    Marketplace" +
                                " HAVING " +
                                "    COUNT(*) > 1)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductVariantBarcodeMapping");

            migrationBuilder.DropIndex(
                name: "IX_PublishedProduct_ProductVariantId_Marketplace",
                table: "PublishedProduct");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "PublishedProduct");

            migrationBuilder.CreateTable(
                name: "OnSaleProducts",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Date = table.Column<DateTime>(nullable: false),
                    Marketplace = table.Column<int>(nullable: false),
                    ProductVariantId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OnSaleProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OnSaleProducts_ProductVariant_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalTable: "ProductVariant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PublishedProduct_ProductVariantId",
                table: "PublishedProduct",
                column: "ProductVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_OnSaleProducts_ProductVariantId_Marketplace",
                table: "OnSaleProducts",
                columns: new[] { "ProductVariantId", "Marketplace" },
                unique: true);
        }
    }
}
