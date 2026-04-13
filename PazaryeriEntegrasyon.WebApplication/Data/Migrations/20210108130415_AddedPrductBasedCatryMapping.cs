using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedPrductBasedCatryMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductBasedCategoryMapping",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Marketplace = table.Column<int>(nullable: false),
                    ProductId = table.Column<int>(nullable: false),
                    MarketplaceCategoryId = table.Column<long>(nullable: false),
                    MarketplaceCategoryName = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductBasedCategoryMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductBasedCategoryMapping_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductBasedCategoryMapping_ProductId",
                table: "ProductBasedCategoryMapping",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductBasedCategoryMapping_Marketplace_ProductId",
                table: "ProductBasedCategoryMapping",
                columns: new[] { "Marketplace", "ProductId" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductBasedCategoryMapping");
        }
    }
}
