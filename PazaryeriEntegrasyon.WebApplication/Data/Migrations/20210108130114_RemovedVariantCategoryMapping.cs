using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class RemovedVariantCategoryMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VariantCategoryMapping");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VariantCategoryMapping",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Marketplace = table.Column<int>(nullable: false),
                    MarketplaceCategoryId = table.Column<long>(nullable: false),
                    MarketplaceCategoryName = table.Column<string>(nullable: true),
                    ProductVariantId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VariantCategoryMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VariantCategoryMapping_ProductVariant_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalTable: "ProductVariant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VariantCategoryMapping_ProductVariantId",
                table: "VariantCategoryMapping",
                column: "ProductVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_VariantCategoryMapping_Marketplace_ProductVariantId",
                table: "VariantCategoryMapping",
                columns: new[] { "Marketplace", "ProductVariantId" },
                unique: true);
        }
    }
}
