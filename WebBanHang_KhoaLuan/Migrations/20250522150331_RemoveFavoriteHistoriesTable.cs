using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanHang_KhoaLuan.Migrations
{
    /// <inheritdoc />
    public partial class RemoveFavoriteHistoriesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FavoriteHistories");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FavoriteHistories",
                columns: table => new
                {
                    HistoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FavoriteID = table.Column<int>(type: "int", nullable: false),
                    OldStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NewStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChangedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavoriteHistories", x => x.HistoryID);
                    table.ForeignKey(
                        name: "FK_FavoriteHistories_Favorites_FavoriteID",
                        column: x => x.FavoriteID,
                        principalTable: "Favorites",
                        principalColumn: "FavoriteID",
                        onDelete: ReferentialAction.Cascade);
                });
        }
    }

}
