using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedKodsToProduct : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "XKod",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "XTanim",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YKod",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YTanim",
                table: "Product",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "XKod",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "XTanim",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "YKod",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "YTanim",
                table: "Product");
        }
    }
}
