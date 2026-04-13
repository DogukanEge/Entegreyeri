using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class SetPublishedProductStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE PublishedProduct SET Status = 10");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
