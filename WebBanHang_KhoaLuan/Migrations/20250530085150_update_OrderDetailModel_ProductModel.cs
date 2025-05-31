using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanHang_KhoaLuan.Migrations
{
    /// <inheritdoc />
    public partial class update_OrderDetailModel_ProductModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderDetailID",
                table: "Warranties",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WarrantyPeriod",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductModelProductID",
                table: "OrderDetails",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warranties_OrderDetailID",
                table: "Warranties",
                column: "OrderDetailID",
                unique: true,
                filter: "[OrderDetailID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductModelProductID",
                table: "OrderDetails",
                column: "ProductModelProductID");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDetails_Products_ProductModelProductID",
                table: "OrderDetails",
                column: "ProductModelProductID",
                principalTable: "Products",
                principalColumn: "ProductID");

            migrationBuilder.AddForeignKey(
                name: "FK_Warranties_OrderDetails_OrderDetailID",
                table: "Warranties",
                column: "OrderDetailID",
                principalTable: "OrderDetails",
                principalColumn: "OrderDetailId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderDetails_Products_ProductModelProductID",
                table: "OrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Warranties_OrderDetails_OrderDetailID",
                table: "Warranties");

            migrationBuilder.DropIndex(
                name: "IX_Warranties_OrderDetailID",
                table: "Warranties");

            migrationBuilder.DropIndex(
                name: "IX_OrderDetails_ProductModelProductID",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "OrderDetailID",
                table: "Warranties");

            migrationBuilder.DropColumn(
                name: "WarrantyPeriod",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ProductModelProductID",
                table: "OrderDetails");
        }
    }
}
