using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class KorgunConfigDividedIlveIlce : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MusteriIlIlceKod",
                table: "KorgunConfiguration");

            migrationBuilder.AddColumn<int>(
                name: "MusteriIlKod",
                table: "KorgunConfiguration",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MusteriIlceKod",
                table: "KorgunConfiguration",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MusteriIlKod",
                table: "KorgunConfiguration");

            migrationBuilder.DropColumn(
                name: "MusteriIlceKod",
                table: "KorgunConfiguration");

            migrationBuilder.AddColumn<int>(
                name: "MusteriIlIlceKod",
                table: "KorgunConfiguration",
                nullable: false,
                defaultValue: 0);
        }
    }
}
