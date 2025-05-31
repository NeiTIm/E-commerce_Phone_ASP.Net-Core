using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanHang_KhoaLuan.Migrations
{
    /// <inheritdoc />
    public partial class deleteReviewModel_AddRatingModelAndCommentModel2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReviewModel");

            migrationBuilder.AlterColumn<bool>(
                name: "IsVerifiedPurchase",
                table: "Ratings",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<int>(
                name: "CommentID",
                table: "OrderDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrderModelOrderId",
                table: "OrderDetails",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RatingID",
                table: "OrderDetails",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_CommentID",
                table: "OrderDetails",
                column: "CommentID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderModelOrderId",
                table: "OrderDetails",
                column: "OrderModelOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_RatingID",
                table: "OrderDetails",
                column: "RatingID");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDetails_Comments_CommentID",
                table: "OrderDetails",
                column: "CommentID",
                principalTable: "Comments",
                principalColumn: "CommentID");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDetails_Orders_OrderModelOrderId",
                table: "OrderDetails",
                column: "OrderModelOrderId",
                principalTable: "Orders",
                principalColumn: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDetails_Ratings_RatingID",
                table: "OrderDetails",
                column: "RatingID",
                principalTable: "Ratings",
                principalColumn: "RatingID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderDetails_Comments_CommentID",
                table: "OrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderDetails_Orders_OrderModelOrderId",
                table: "OrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderDetails_Ratings_RatingID",
                table: "OrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_OrderDetails_CommentID",
                table: "OrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_OrderDetails_OrderModelOrderId",
                table: "OrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_OrderDetails_RatingID",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "CommentID",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "OrderModelOrderId",
                table: "OrderDetails");

            migrationBuilder.DropColumn(
                name: "RatingID",
                table: "OrderDetails");

            migrationBuilder.AlterColumn<bool>(
                name: "IsVerifiedPurchase",
                table: "Ratings",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "ReviewModel",
                columns: table => new
                {
                    ReviewID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewModel", x => x.ReviewID);
                    table.ForeignKey(
                        name: "FK_ReviewModel_AspNetUsers_UserID",
                        column: x => x.UserID,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReviewModel_Products_ProductID",
                        column: x => x.ProductID,
                        principalTable: "Products",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReviewModel_ProductID",
                table: "ReviewModel",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewModel_UserID",
                table: "ReviewModel",
                column: "UserID");
        }
    }
}
