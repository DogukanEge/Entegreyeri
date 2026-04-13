using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedMarketplaceGeneralMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MarketplaceGeneralMapping",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Marketplace = table.Column<int>(nullable: false),
                    CategoryId = table.Column<int>(nullable: false),
                    AttributeId = table.Column<string>(nullable: true),
                    AttributeName = table.Column<string>(nullable: true),
                    AttributeValue = table.Column<string>(nullable: true),
                    AttributeCustomValue = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketplaceGeneralMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MarketplaceGeneralMapping_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceGeneralMapping_CategoryId",
                table: "MarketplaceGeneralMapping",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MarketplaceGeneralMapping_Marketplace_CategoryId_AttributeId",
                table: "MarketplaceGeneralMapping",
                columns: new[] { "Marketplace", "CategoryId", "AttributeId" },
                unique: true,
                filter: "[AttributeId] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MarketplaceGeneralMapping");
        }
    }
}
