using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChanedTimeSpanTypeRunTımeInfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RunTimeInSeconds",
                table: "RunTimeInfo");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "RunTime",
                table: "RunTimeInfo",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RunTime",
                table: "RunTimeInfo");

            migrationBuilder.AddColumn<long>(
                name: "RunTimeInSeconds",
                table: "RunTimeInfo",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
