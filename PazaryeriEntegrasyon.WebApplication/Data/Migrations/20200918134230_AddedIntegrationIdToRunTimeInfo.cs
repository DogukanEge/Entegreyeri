using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedIntegrationIdToRunTimeInfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IntegrationInfoId",
                table: "RunTimeInfo",
                nullable: true,
                defaultValue: 0);

            migrationBuilder.Sql("UPDATE [dbo].[RunTimeInfo] SET [IntegrationInfoId] = (SELECT TOP 1 [Id] FROM [dbo].[IntegrationInfo]) " +
                                 "WHERE [IntegrationInfoId] IS NULL");

            migrationBuilder.AlterColumn<int>(
                name: "IntegrationInfoId",
                table: "RunTimeInfo",
                nullable: false
            );

            migrationBuilder.CreateIndex(
                name: "IX_RunTimeInfo_IntegrationInfoId",
                table: "RunTimeInfo",
                column: "IntegrationInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_RunTimeInfo_IntegrationInfo_IntegrationInfoId",
                table: "RunTimeInfo",
                column: "IntegrationInfoId",
                principalTable: "IntegrationInfo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RunTimeInfo_IntegrationInfo_IntegrationInfoId",
                table: "RunTimeInfo");

            migrationBuilder.DropIndex(
                name: "IX_RunTimeInfo_IntegrationInfoId",
                table: "RunTimeInfo");

            migrationBuilder.DropColumn(
                name: "IntegrationInfoId",
                table: "RunTimeInfo");
        }
    }
}
