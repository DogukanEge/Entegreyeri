using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedDefaultCurrencyTypeToKorgunConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DefaultCurrencyTpe",
                table: "KorgunConfiguration",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultCurrencyTpe",
                table: "KorgunConfiguration");
        }
    }
}
