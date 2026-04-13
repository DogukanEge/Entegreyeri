using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedUniqueFieldForHBBrandPair : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_HepsiburadaBrandMapping_BrandId",
                table: "HepsiburadaBrandMapping");

            migrationBuilder.CreateIndex(
                name: "IX_HepsiburadaBrandMapping_BrandId",
                table: "HepsiburadaBrandMapping",
                column: "BrandId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_HepsiburadaBrandMapping_BrandId",
                table: "HepsiburadaBrandMapping");

            migrationBuilder.CreateIndex(
                name: "IX_HepsiburadaBrandMapping_BrandId",
                table: "HepsiburadaBrandMapping",
                column: "BrandId");
        }
    }
}
