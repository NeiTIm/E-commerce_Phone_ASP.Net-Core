using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanHang_KhoaLuan.Migrations
{
    /// <inheritdoc />
    public partial class AddRequiredPoints_VoucherModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RequiredPoints",
                table: "Vouchers",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequiredPoints",
                table: "Vouchers");
        }
    }
}
