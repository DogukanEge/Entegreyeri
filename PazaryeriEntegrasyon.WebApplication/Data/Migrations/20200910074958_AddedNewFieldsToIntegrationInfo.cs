using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedNewFieldsToIntegrationInfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdminComment",
                table: "IntegrationInfo",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IntegrationType",
                table: "IntegrationInfo",
                nullable: false,
                defaultValue: 0);

            //geçmiş değerler için değer
            migrationBuilder.Sql("UPDATE dbo.IntegrationInfo SET IntegrationType = 20");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminComment",
                table: "IntegrationInfo");

            migrationBuilder.DropColumn(
                name: "IntegrationType",
                table: "IntegrationInfo");
        }
    }
}
