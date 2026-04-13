using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class CargoCompanyOrderDB : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CargoCompany",
                table: "Order",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CargoTrackingCode",
                table: "Order",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PackageNumber",
                table: "Order",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CargoCompany",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "CargoTrackingCode",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "PackageNumber",
                table: "Order");
        }
    }
}
