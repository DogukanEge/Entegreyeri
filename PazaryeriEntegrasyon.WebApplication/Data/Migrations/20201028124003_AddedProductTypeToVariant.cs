using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedProductTypeToVariant : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductType",
                table: "ProductVariant",
                nullable: true);

            migrationBuilder.Sql("UPDATE [ProductVariant] SET ProductType = 10 WHERE ProductType IS NULL");

            migrationBuilder.AlterColumn<int>(
                name: "ProductType",
                table: "ProductVariant",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductType",
                table: "ProductVariant");
        }
    }
}
