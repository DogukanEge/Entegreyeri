using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedRequiredFieldsToHBConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CargoCompany1",
                table: "HepsiburadaConfiguration",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CargoCompany2",
                table: "HepsiburadaConfiguration",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KasaName",
                table: "HepsiburadaConfiguration",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OdemeTipi",
                table: "HepsiburadaConfiguration",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PersonelKod",
                table: "HepsiburadaConfiguration",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PriceAdjustmentPercentage",
                table: "HepsiburadaConfiguration",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ProductIntegration",
                table: "HepsiburadaConfiguration",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SaticiKod",
                table: "HepsiburadaConfiguration",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "StartIntegration",
                table: "HepsiburadaConfiguration",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CargoCompany1",
                table: "HepsiburadaConfiguration");

            migrationBuilder.DropColumn(
                name: "CargoCompany2",
                table: "HepsiburadaConfiguration");

            migrationBuilder.DropColumn(
                name: "KasaName",
                table: "HepsiburadaConfiguration");

            migrationBuilder.DropColumn(
                name: "OdemeTipi",
                table: "HepsiburadaConfiguration");

            migrationBuilder.DropColumn(
                name: "PersonelKod",
                table: "HepsiburadaConfiguration");

            migrationBuilder.DropColumn(
                name: "PriceAdjustmentPercentage",
                table: "HepsiburadaConfiguration");

            migrationBuilder.DropColumn(
                name: "ProductIntegration",
                table: "HepsiburadaConfiguration");

            migrationBuilder.DropColumn(
                name: "SaticiKod",
                table: "HepsiburadaConfiguration");

            migrationBuilder.DropColumn(
                name: "StartIntegration",
                table: "HepsiburadaConfiguration");
        }
    }
}
