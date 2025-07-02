using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanHang_KhoaLuan.Migrations
{
    /// <inheritdoc />
    public partial class addFK_InventoryTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryTransactions_Products_ProductVariantID",
                table: "InventoryTransactions");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryTransactions_ProductVariants_ProductVariantID",
                table: "InventoryTransactions",
                column: "ProductVariantID",
                principalTable: "ProductVariants",
                principalColumn: "VariantID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryTransactions_ProductVariants_ProductVariantID",
                table: "InventoryTransactions");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryTransactions_Products_ProductVariantID",
                table: "InventoryTransactions",
                column: "ProductVariantID",
                principalTable: "Products",
                principalColumn: "ProductID");
        }
    }
}
