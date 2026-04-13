using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedPictureFolderToKorgunConfig : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WebServiceUrl",
                table: "KorgunConfiguration",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PictureBaseFolder",
                table: "KorgunConfiguration",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PictureBaseFolder",
                table: "KorgunConfiguration");

            migrationBuilder.AlterColumn<string>(
                name: "WebServiceUrl",
                table: "KorgunConfiguration",
                nullable: true,
                oldClrType: typeof(string));
        }
    }
}
