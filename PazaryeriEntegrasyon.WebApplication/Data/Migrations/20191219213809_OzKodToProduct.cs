using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class OzKodToProduct : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OzKod1",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod10",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod11",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod12",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod13",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod14",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod15",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod16",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod17",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod18",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod19",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod2",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod20",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod3",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod4",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod5",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod6",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod7",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod8",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod9",
                table: "Product",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OzKod1",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod10",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod11",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod12",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod13",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod14",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod15",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod16",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod17",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod18",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod19",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod2",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod20",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod3",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod4",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod5",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod6",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod7",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod8",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod9",
                table: "Product");
        }
    }
}
