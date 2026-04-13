using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class RenamedResimKodToRenkKod : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                    name: "ResimKod",
                    table: "KorgunConfiguration",
                    newName: "RenkKod");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                    name: "RenkKod",
                    table: "KorgunConfiguration",
                    newName: "ResimKod");
        }
    }
}
