using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ResimOzKodDefaultValue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE [KorgunConfiguration] SET [ResimKod] = 1 WHERE [ResimKod] = 0");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
