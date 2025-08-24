using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanHang_KhoaLuan.Migrations
{
    /// <inheritdoc />
    public partial class AddGuestViewHistoryProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GuestID",
                table: "ProductViewHistories",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GuestID",
                table: "ProductViewHistories");
        }
    }
}
