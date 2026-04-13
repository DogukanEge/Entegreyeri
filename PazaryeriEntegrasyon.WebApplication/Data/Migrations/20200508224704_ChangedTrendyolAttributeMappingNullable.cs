using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChangedTrendyolAttributeMappingNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "AttributeValueId",
                table: "TrendyolAttributeMapping",
                nullable: true,
                oldClrType: typeof(long));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "AttributeValueId",
                table: "TrendyolAttributeMapping",
                nullable: false,
                oldClrType: typeof(long),
                oldNullable: true);
        }
    }
}
