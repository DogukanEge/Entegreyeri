using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedHBAttributeMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HepsiburadaAttributeMapping",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ProductVariantId = table.Column<int>(nullable: false),
                    HBAttributeId = table.Column<string>(nullable: true),
                    HBAttributeName = table.Column<string>(nullable: true),
                    HBAttributeValueName = table.Column<string>(nullable: true),
                    HBAttributeValueId = table.Column<string>(nullable: true),
                    CustomValue = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HepsiburadaAttributeMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HepsiburadaAttributeMapping_ProductVariant_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalTable: "ProductVariant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HepsiburadaAttributeMapping_ProductVariantId",
                table: "HepsiburadaAttributeMapping",
                column: "ProductVariantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HepsiburadaAttributeMapping");
        }
    }
}
