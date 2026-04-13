using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChangedResultToEnumTypeRequestStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Result",
                table: "MarketplaceRequestResult");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "MarketplaceRequestResult",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "MarketplaceRequestResult");

            migrationBuilder.AddColumn<string>(
                name: "Result",
                table: "MarketplaceRequestResult",
                nullable: true);
        }
    }
}
