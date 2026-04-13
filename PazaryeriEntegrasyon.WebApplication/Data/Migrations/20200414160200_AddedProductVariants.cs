using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class AddedProductVariants : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Barcode",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod1",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod10",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod11",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod12",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod13",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod14",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod15",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod16",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod17",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod18",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod19",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod2",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod20",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod3",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod4",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod5",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod6",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod7",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod8",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "OzKod9",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "StockQuantity",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "XKod",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "XTanim",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "YKod",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "YTanim",
                table: "Product");

            migrationBuilder.AlterColumn<string>(
                name: "SKU",
                table: "Product",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "ProductVariant",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Description = table.Column<string>(nullable: true),
                    YKod = table.Column<string>(nullable: true),
                    YTanim = table.Column<string>(nullable: true),
                    XKod = table.Column<string>(nullable: true),
                    XTanim = table.Column<string>(nullable: true),
                    Barcode = table.Column<string>(nullable: true),
                    StockQuantity = table.Column<int>(nullable: false),
                    OzKod1 = table.Column<string>(nullable: true),
                    OzKod2 = table.Column<string>(nullable: true),
                    OzKod3 = table.Column<string>(nullable: true),
                    OzKod4 = table.Column<string>(nullable: true),
                    OzKod5 = table.Column<string>(nullable: true),
                    OzKod6 = table.Column<string>(nullable: true),
                    OzKod7 = table.Column<string>(nullable: true),
                    OzKod8 = table.Column<string>(nullable: true),
                    OzKod9 = table.Column<string>(nullable: true),
                    OzKod10 = table.Column<string>(nullable: true),
                    OzKod11 = table.Column<string>(nullable: true),
                    OzKod12 = table.Column<string>(nullable: true),
                    OzKod13 = table.Column<string>(nullable: true),
                    OzKod14 = table.Column<string>(nullable: true),
                    OzKod15 = table.Column<string>(nullable: true),
                    OzKod16 = table.Column<string>(nullable: true),
                    OzKod17 = table.Column<string>(nullable: true),
                    OzKod18 = table.Column<string>(nullable: true),
                    OzKod19 = table.Column<string>(nullable: true),
                    OzKod20 = table.Column<string>(nullable: true),
                    ParentProductId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductVariant", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductVariant_Product_ParentProductId",
                        column: x => x.ParentProductId,
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Product_SKU",
                table: "Product",
                column: "SKU",
                unique: true,
                filter: "[SKU] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariant_ParentProductId",
                table: "ProductVariant",
                column: "ParentProductId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductVariant");

            migrationBuilder.DropIndex(
                name: "IX_Product_SKU",
                table: "Product");

            migrationBuilder.AlterColumn<string>(
                name: "SKU",
                table: "Product",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Barcode",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod1",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod10",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod11",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod12",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod13",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod14",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod15",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod16",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod17",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod18",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod19",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod2",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod20",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod3",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod4",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod5",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod6",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod7",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod8",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OzKod9",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StockQuantity",
                table: "Product",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "XKod",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "XTanim",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YKod",
                table: "Product",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YTanim",
                table: "Product",
                nullable: true);
        }
    }
}
