using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChangedTrendyolCategoryDataType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TrendyolCategoryName",
                table: "TrendyolCategoryMapping",
                nullable: true,
                oldClrType: typeof(int));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TrendyolCategoryName",
                table: "TrendyolCategoryMapping",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
