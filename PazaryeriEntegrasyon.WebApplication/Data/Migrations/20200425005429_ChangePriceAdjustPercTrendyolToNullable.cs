using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChangePriceAdjustPercTrendyolToNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "PriceAdjustmentPercentage",
                table: "TrendyolConfiguration",
                nullable: true,
                oldClrType: typeof(int));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "PriceAdjustmentPercentage",
                table: "TrendyolConfiguration",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
