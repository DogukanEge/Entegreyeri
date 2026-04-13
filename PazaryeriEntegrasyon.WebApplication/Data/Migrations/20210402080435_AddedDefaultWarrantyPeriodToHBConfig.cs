using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedDefaultWarrantyPeriodToHBConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DefaultWarrantyPeriod",
                table: "HepsiburadaConfiguration",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "DisableWarrantyPeriodInput",
                table: "HepsiburadaConfiguration",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultWarrantyPeriod",
                table: "HepsiburadaConfiguration");

            migrationBuilder.DropColumn(
                name: "DisableWarrantyPeriodInput",
                table: "HepsiburadaConfiguration");
        }
    }
}
