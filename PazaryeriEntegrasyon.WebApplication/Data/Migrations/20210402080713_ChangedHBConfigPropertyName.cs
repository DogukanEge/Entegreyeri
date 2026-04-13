using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChangedHBConfigPropertyName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DisableWarrantyPeriodInput",
                table: "HepsiburadaConfiguration",
                newName: "EnableDefaultWarrantyPeriod");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EnableDefaultWarrantyPeriod",
                table: "HepsiburadaConfiguration",
                newName: "DisableWarrantyPeriodInput");
        }
    }
}
