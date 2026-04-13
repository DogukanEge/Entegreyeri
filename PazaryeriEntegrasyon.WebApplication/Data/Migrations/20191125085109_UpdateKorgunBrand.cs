using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class UpdateKorgunBrand : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                table: "KorgunBrand");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "KorgunBrand",
                newName: "Name");

            migrationBuilder.AddColumn<int>(
                name: "KorgunBrandId",
                table: "Product",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Product_KorgunBrandId",
                table: "Product",
                column: "KorgunBrandId");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_KorgunBrand_KorgunBrandId",
                table: "Product",
                column: "KorgunBrandId",
                principalTable: "KorgunBrand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_KorgunBrand_KorgunBrandId",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Product_KorgunBrandId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "KorgunBrandId",
                table: "Product");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "KorgunBrand",
                newName: "Description");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "KorgunBrand",
                nullable: true);
        }
    }
}
