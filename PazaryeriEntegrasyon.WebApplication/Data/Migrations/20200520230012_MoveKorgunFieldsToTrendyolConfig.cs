using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class MoveKorgunFieldsToTrendyolConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KasaName",
                table: "KorgunConfiguration");

            migrationBuilder.DropColumn(
                name: "PersonelKod",
                table: "KorgunConfiguration");

            migrationBuilder.AddColumn<string>(
                name: "KasaName",
                table: "TrendyolConfiguration",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PersonelKod",
                table: "TrendyolConfiguration",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SaticiKod",
                table: "TrendyolConfiguration",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KasaName",
                table: "TrendyolConfiguration");

            migrationBuilder.DropColumn(
                name: "PersonelKod",
                table: "TrendyolConfiguration");

            migrationBuilder.DropColumn(
                name: "SaticiKod",
                table: "TrendyolConfiguration");

            migrationBuilder.AddColumn<string>(
                name: "KasaName",
                table: "KorgunConfiguration",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PersonelKod",
                table: "KorgunConfiguration",
                nullable: false,
                defaultValue: "");
        }
    }
}
