using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class RenameTrendyolMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_TrendyolMapping",
                table: "TrendyolMapping");

            migrationBuilder.RenameTable(
                name: "TrendyolMapping",
                newName: "ColumnMapping");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ColumnMapping",
                table: "ColumnMapping",
                column: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ColumnMapping",
                table: "ColumnMapping");

            migrationBuilder.RenameTable(
                name: "ColumnMapping",
                newName: "TrendyolMapping");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TrendyolMapping",
                table: "TrendyolMapping",
                column: "Id");
        }
    }
}
