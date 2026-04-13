using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedUniqueIndexToPassiveProduct : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PassiveProduct_Marketplace_EntityId_PassiveType",
                table: "PassiveProduct",
                columns: new[] { "Marketplace", "EntityId", "PassiveType" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PassiveProduct_Marketplace_EntityId_PassiveType",
                table: "PassiveProduct");
        }
    }
}
