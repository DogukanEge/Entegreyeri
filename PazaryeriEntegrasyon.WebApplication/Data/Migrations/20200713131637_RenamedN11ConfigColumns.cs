using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class RenamedN11ConfigColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AppSecret",
                table: "N11Configuration",
                newName: "ApiSecret");

            migrationBuilder.RenameColumn(
                name: "AppKey",
                table: "N11Configuration",
                newName: "ApiKey");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ApiSecret",
                table: "N11Configuration",
                newName: "AppSecret");

            migrationBuilder.RenameColumn(
                name: "ApiKey",
                table: "N11Configuration",
                newName: "AppKey");
        }
    }
}
