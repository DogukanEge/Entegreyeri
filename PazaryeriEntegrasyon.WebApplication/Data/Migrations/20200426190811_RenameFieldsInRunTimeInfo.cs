using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class RenameFieldsInRunTimeInfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ShopPlatform",
                table: "RunTimeInfo",
                newName: "RunTimeInSeconds");

            migrationBuilder.RenameColumn(
                name: "RunTime",
                table: "RunTimeInfo",
                newName: "RunTimeDate");

            migrationBuilder.AddColumn<int>(
                name: "MarketplaceId",
                table: "RunTimeInfo",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MarketplaceId",
                table: "RunTimeInfo");

            migrationBuilder.RenameColumn(
                name: "RunTimeInSeconds",
                table: "RunTimeInfo",
                newName: "ShopPlatform");

            migrationBuilder.RenameColumn(
                name: "RunTimeDate",
                table: "RunTimeInfo",
                newName: "RunTime");
        }
    }
}
