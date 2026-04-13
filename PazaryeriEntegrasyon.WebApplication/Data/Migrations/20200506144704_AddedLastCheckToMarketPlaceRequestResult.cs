using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedLastCheckToMarketPlaceRequestResult : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Date",
                table: "MarketplaceRequestResult",
                newName: "CreationDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "LatsCheckDate",
                table: "MarketplaceRequestResult",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LatsCheckDate",
                table: "MarketplaceRequestResult");

            migrationBuilder.RenameColumn(
                name: "CreationDate",
                table: "MarketplaceRequestResult",
                newName: "Date");
        }
    }
}
