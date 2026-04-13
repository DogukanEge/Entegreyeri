using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedDefaultVergiNoAndDaire : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DefaultVergiDaire",
                table: "KorgunConfiguration",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DefaultVergiNo",
                table: "KorgunConfiguration",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultVergiDaire",
                table: "KorgunConfiguration");

            migrationBuilder.DropColumn(
                name: "DefaultVergiNo",
                table: "KorgunConfiguration");
        }
    }
}
