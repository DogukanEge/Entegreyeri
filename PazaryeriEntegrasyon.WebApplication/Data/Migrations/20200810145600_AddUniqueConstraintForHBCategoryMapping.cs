using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddUniqueConstraintForHBCategoryMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_HepsiburadaCategoryMapping_CategoryId",
                table: "HepsiburadaCategoryMapping");

            migrationBuilder.CreateIndex(
                name: "IX_HepsiburadaCategoryMapping_CategoryId",
                table: "HepsiburadaCategoryMapping",
                column: "CategoryId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_HepsiburadaCategoryMapping_CategoryId",
                table: "HepsiburadaCategoryMapping");

            migrationBuilder.CreateIndex(
                name: "IX_HepsiburadaCategoryMapping_CategoryId",
                table: "HepsiburadaCategoryMapping",
                column: "CategoryId");
        }
    }
}
