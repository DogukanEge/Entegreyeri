using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedTrendyolBrandMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TrendyolBrandMapping",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    KorgunBrandId = table.Column<int>(nullable: false),
                    TrendyolBrandName = table.Column<string>(nullable: true),
                    TrendyolBrandId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrendyolBrandMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrendyolBrandMapping_KorgunBrand_KorgunBrandId",
                        column: x => x.KorgunBrandId,
                        principalTable: "KorgunBrand",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TrendyolBrandMapping_KorgunBrandId",
                table: "TrendyolBrandMapping",
                column: "KorgunBrandId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TrendyolBrandMapping");
        }
    }
}
