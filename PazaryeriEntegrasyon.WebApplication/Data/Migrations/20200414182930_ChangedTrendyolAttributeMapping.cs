using Microsoft.EntityFrameworkCore.Migrations;

namespace PazaryeriEntegrasyon.WebApplication.Data.Migrations
{
    public partial class ChangedTrendyolAttributeMapping : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrendyolAttributeMapping_Category_CategoryId",
                table: "TrendyolAttributeMapping");

            migrationBuilder.DropIndex(
                name: "IX_TrendyolAttributeMapping_CategoryId",
                table: "TrendyolAttributeMapping");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "TrendyolAttributeMapping");

            migrationBuilder.DropColumn(
                name: "KorgunOzelKod",
                table: "TrendyolAttributeMapping");

            migrationBuilder.RenameColumn(
                name: "TrendyolCategoryName",
                table: "TrendyolAttributeMapping",
                newName: "AttributeValueName");

            migrationBuilder.RenameColumn(
                name: "TrendyolCategoryId",
                table: "TrendyolAttributeMapping",
                newName: "AttributeValueId");

            migrationBuilder.RenameColumn(
                name: "TrendyolAttributeValueId",
                table: "TrendyolAttributeMapping",
                newName: "ProductId");

            migrationBuilder.RenameColumn(
                name: "TrendyolAttributeName",
                table: "TrendyolAttributeMapping",
                newName: "AttributeName");

            migrationBuilder.AddColumn<long>(
                name: "AttributeId",
                table: "TrendyolAttributeMapping",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_TrendyolAttributeMapping_ProductId",
                table: "TrendyolAttributeMapping",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrendyolAttributeMapping_Product_ProductId",
                table: "TrendyolAttributeMapping",
                column: "ProductId",
                principalTable: "Product",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TrendyolAttributeMapping_Product_ProductId",
                table: "TrendyolAttributeMapping");

            migrationBuilder.DropIndex(
                name: "IX_TrendyolAttributeMapping_ProductId",
                table: "TrendyolAttributeMapping");

            migrationBuilder.DropColumn(
                name: "AttributeId",
                table: "TrendyolAttributeMapping");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "TrendyolAttributeMapping",
                newName: "TrendyolAttributeValueId");

            migrationBuilder.RenameColumn(
                name: "AttributeValueName",
                table: "TrendyolAttributeMapping",
                newName: "TrendyolCategoryName");

            migrationBuilder.RenameColumn(
                name: "AttributeValueId",
                table: "TrendyolAttributeMapping",
                newName: "TrendyolCategoryId");

            migrationBuilder.RenameColumn(
                name: "AttributeName",
                table: "TrendyolAttributeMapping",
                newName: "TrendyolAttributeName");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "TrendyolAttributeMapping",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "KorgunOzelKod",
                table: "TrendyolAttributeMapping",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TrendyolAttributeMapping_CategoryId",
                table: "TrendyolAttributeMapping",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_TrendyolAttributeMapping_Category_CategoryId",
                table: "TrendyolAttributeMapping",
                column: "CategoryId",
                principalTable: "Category",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
