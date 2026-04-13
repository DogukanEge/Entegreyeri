using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChangeKorgunBrandToBrand : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_KorgunBrand_KorgunBrandId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_TrendyolBrandMapping_KorgunBrand_KorgunBrandId",
                table: "TrendyolBrandMapping");

            migrationBuilder.DropTable(
                name: "KorgunBrand");

            migrationBuilder.CreateTable(
                name: "Brand",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brand", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Brand_KorgunBrandId",
                table: "Product",
                column: "KorgunBrandId",
                principalTable: "Brand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrendyolBrandMapping_Brand_KorgunBrandId",
                table: "TrendyolBrandMapping",
                column: "KorgunBrandId",
                principalTable: "Brand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_Brand_KorgunBrandId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_TrendyolBrandMapping_Brand_KorgunBrandId",
                table: "TrendyolBrandMapping");

            migrationBuilder.DropTable(
                name: "Brand");

            migrationBuilder.CreateTable(
                name: "KorgunBrand",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KorgunBrand", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Product_KorgunBrand_KorgunBrandId",
                table: "Product",
                column: "KorgunBrandId",
                principalTable: "KorgunBrand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TrendyolBrandMapping_KorgunBrand_KorgunBrandId",
                table: "TrendyolBrandMapping",
                column: "KorgunBrandId",
                principalTable: "KorgunBrand",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
