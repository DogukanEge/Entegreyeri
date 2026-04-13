using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class HBBrandMappingRequiredField : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "HepsiburadaBrandName",
                table: "HepsiburadaBrandMapping",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "HepsiburadaBrandName",
                table: "HepsiburadaBrandMapping",
                nullable: true,
                oldClrType: typeof(string));
        }
    }
}
