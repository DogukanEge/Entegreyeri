using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChangedTableNameToUpdateQueue : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(name: "TrendyolUpdateQueue", newName: "UpdateQueue");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
