using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class DefaultValueForKorgunConfigProductName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE KorgunConfiguration SET [ProductNameColumn] = 1 WHERE [ProductNameColumn] = 0 ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
