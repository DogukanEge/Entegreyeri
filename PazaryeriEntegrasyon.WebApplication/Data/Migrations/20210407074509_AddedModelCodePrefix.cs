using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedModelCodePrefix : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EnableModelCodePrefix",
                table: "TrendyolConfiguration",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ModelCodePrefix",
                table: "TrendyolConfiguration",
                maxLength: 3,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnableModelCodePrefix",
                table: "TrendyolConfiguration");

            migrationBuilder.DropColumn(
                name: "ModelCodePrefix",
                table: "TrendyolConfiguration");
        }
    }
}
