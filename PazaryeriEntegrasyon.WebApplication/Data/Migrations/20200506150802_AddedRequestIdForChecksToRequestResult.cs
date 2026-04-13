using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedRequestIdForChecksToRequestResult : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RequestIDForChecks",
                table: "MarketplaceRequestResult",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestIDForChecks",
                table: "MarketplaceRequestResult");
        }
    }
}
