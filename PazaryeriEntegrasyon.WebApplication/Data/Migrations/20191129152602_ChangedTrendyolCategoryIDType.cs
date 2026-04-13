using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChangedTrendyolCategoryIDType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "TrendyolCategoryId",
                table: "TrendyolCategoryMapping",
                nullable: false,
                oldClrType: typeof(int));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TrendyolCategoryId",
                table: "TrendyolCategoryMapping",
                nullable: false,
                oldClrType: typeof(long));
        }
    }
}
