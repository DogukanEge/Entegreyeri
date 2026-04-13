using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedMarketplaceToUpdateQueue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Marketplace",
                table: "UpdateQueue",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("UPDATE dbo.UpdateQueue SET Marketplace = 10");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Marketplace",
                table: "UpdateQueue");
        }
    }
}
