using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class VariantCategoryMappingTypeChange : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "MarketplaceCategoryName",
                table: "VariantCategoryMapping",
                nullable: true,
                oldClrType: typeof(int));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "MarketplaceCategoryName",
                table: "VariantCategoryMapping",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
