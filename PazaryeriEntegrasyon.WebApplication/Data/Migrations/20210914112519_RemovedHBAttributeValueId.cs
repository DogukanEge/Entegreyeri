using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class RemovedHBAttributeValueId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HBAttributeValueId",
                table: "HepsiburadaAttributeMapping");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HBAttributeValueId",
                table: "HepsiburadaAttributeMapping",
                nullable: true);
        }
    }
}
