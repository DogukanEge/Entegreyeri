using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedNameToAddress : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "Address",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Address",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "Address",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "Address");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Address");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "Address");
        }
    }
}
