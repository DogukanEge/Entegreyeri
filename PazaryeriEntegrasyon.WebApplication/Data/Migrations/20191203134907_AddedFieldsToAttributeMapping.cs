using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedFieldsToAttributeMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TrendyolAttributeName",
                table: "TrendyolAttributeMapping",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrendyolCategoryName",
                table: "TrendyolAttributeMapping",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TrendyolAttributeName",
                table: "TrendyolAttributeMapping");

            migrationBuilder.DropColumn(
                name: "TrendyolCategoryName",
                table: "TrendyolAttributeMapping");
        }
    }
}
