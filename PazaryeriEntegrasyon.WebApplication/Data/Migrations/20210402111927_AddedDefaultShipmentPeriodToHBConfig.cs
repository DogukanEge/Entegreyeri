using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedDefaultShipmentPeriodToHBConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DefaultShipmentPeriod",
                table: "HepsiburadaConfiguration",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EnableDefautlShipmentPeriod",
                table: "HepsiburadaConfiguration",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultShipmentPeriod",
                table: "HepsiburadaConfiguration");

            migrationBuilder.DropColumn(
                name: "EnableDefautlShipmentPeriod",
                table: "HepsiburadaConfiguration");
        }
    }
}
