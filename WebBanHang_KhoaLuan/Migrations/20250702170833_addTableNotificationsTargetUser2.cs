using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanHang_KhoaLuan.Migrations
{
    /// <inheritdoc />
    public partial class addTableNotificationsTargetUser2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotificationTargetUserModel_AspNetUsers_UserId",
                table: "NotificationTargetUserModel");

            migrationBuilder.DropForeignKey(
                name: "FK_NotificationTargetUserModel_Notifications_NotificationId",
                table: "NotificationTargetUserModel");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NotificationTargetUserModel",
                table: "NotificationTargetUserModel");

            migrationBuilder.RenameTable(
                name: "NotificationTargetUserModel",
                newName: "TargetUsers");

            migrationBuilder.RenameIndex(
                name: "IX_NotificationTargetUserModel_UserId",
                table: "TargetUsers",
                newName: "IX_TargetUsers_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_NotificationTargetUserModel_NotificationId",
                table: "TargetUsers",
                newName: "IX_TargetUsers_NotificationId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TargetUsers",
                table: "TargetUsers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TargetUsers_AspNetUsers_UserId",
                table: "TargetUsers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TargetUsers_Notifications_NotificationId",
                table: "TargetUsers",
                column: "NotificationId",
                principalTable: "Notifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TargetUsers_AspNetUsers_UserId",
                table: "TargetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_TargetUsers_Notifications_NotificationId",
                table: "TargetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TargetUsers",
                table: "TargetUsers");

            migrationBuilder.RenameTable(
                name: "TargetUsers",
                newName: "NotificationTargetUserModel");

            migrationBuilder.RenameIndex(
                name: "IX_TargetUsers_UserId",
                table: "NotificationTargetUserModel",
                newName: "IX_NotificationTargetUserModel_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_TargetUsers_NotificationId",
                table: "NotificationTargetUserModel",
                newName: "IX_NotificationTargetUserModel_NotificationId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NotificationTargetUserModel",
                table: "NotificationTargetUserModel",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationTargetUserModel_AspNetUsers_UserId",
                table: "NotificationTargetUserModel",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationTargetUserModel_Notifications_NotificationId",
                table: "NotificationTargetUserModel",
                column: "NotificationId",
                principalTable: "Notifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
