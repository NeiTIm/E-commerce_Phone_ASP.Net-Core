using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanHang_KhoaLuan.Migrations
{
    /// <inheritdoc />
    public partial class updateTableProductViewHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductViewHistories_AspNetUsers_UserID",
                table: "ProductViewHistories");

            migrationBuilder.AlterColumn<string>(
                name: "UserID",
                table: "ProductViewHistories",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "ProductViewHistories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductViewHistories_AspNetUsers_UserID",
                table: "ProductViewHistories",
                column: "UserID",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductViewHistories_AspNetUsers_UserID",
                table: "ProductViewHistories");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "ProductViewHistories");

            migrationBuilder.AlterColumn<string>(
                name: "UserID",
                table: "ProductViewHistories",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductViewHistories_AspNetUsers_UserID",
                table: "ProductViewHistories",
                column: "UserID",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
