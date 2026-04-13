using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class RemovedCustomerKorgunMappingAddedToCustomerDirectly : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerKorgunMapping");

            migrationBuilder.AddColumn<string>(
                name: "KorgunCustomerCode",
                table: "Customer",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KorgunCustomerCode",
                table: "Customer");

            migrationBuilder.CreateTable(
                name: "CustomerKorgunMapping",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CustomerId = table.Column<int>(nullable: false),
                    KorgunCustomerCode = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerKorgunMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerKorgunMapping_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerKorgunMapping_CustomerId",
                table: "CustomerKorgunMapping",
                column: "CustomerId",
                unique: true);
        }
    }
}
