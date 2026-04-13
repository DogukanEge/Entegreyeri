using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ProcessedInKorgunDateTime : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "KorgunProcessedDate",
                table: "Order",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ProcessedInKorgun",
                table: "Order",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KorgunProcessedDate",
                table: "Order");

            migrationBuilder.DropColumn(
                name: "ProcessedInKorgun",
                table: "Order");
        }
    }
}
