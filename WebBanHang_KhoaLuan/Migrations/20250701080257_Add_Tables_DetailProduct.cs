using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBanHang_KhoaLuan.Migrations
{
    /// <inheritdoc />
    public partial class Add_Tables_DetailProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductQuantities");

            migrationBuilder.DropColumn(
                name: "ProductBattery",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ProductCamera",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ProductPerformance",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ProductSpecifications",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "SpecialFeatures",
                table: "Products");

            migrationBuilder.CreateTable(
                name: "ProductBatteries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    BatteryCapacity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BatteryType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UseTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StandbyTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FastChargingSupport = table.Column<bool>(type: "bit", nullable: true),
                    FastChargingWattage = table.Column<int>(type: "int", nullable: true),
                    WirelessChargingSupport = table.Column<bool>(type: "bit", nullable: true),
                    ReverseChargingSupport = table.Column<bool>(type: "bit", nullable: true),
                    ChargingPortType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductBatteries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductBatteries_Products_ProductID",
                        column: x => x.ProductID,
                        principalTable: "Products",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductCameras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    RearCameraSpecs = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RearVideoRecording = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FrontCameraSpecs = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FrontVideoRecording = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdditionalFeatures = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CameraCount = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCameras", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductCameras_Products_ProductID",
                        column: x => x.ProductID,
                        principalTable: "Products",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductPerformances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    CPU = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RAM = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InternalStorage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StorageType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GPU = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChipFabrication = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BenchmarkScore = table.Column<int>(type: "int", nullable: true),
                    OSVersion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductPerformances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductPerformances_Products_ProductID",
                        column: x => x.ProductID,
                        principalTable: "Products",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductSpecialFeatures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductID = table.Column<int>(type: "int", nullable: false),
                    FeatureName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSpecialFeatures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductSpecialFeatures_Products_ProductID",
                        column: x => x.ProductID,
                        principalTable: "Products",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductBatteries_ProductID",
                table: "ProductBatteries",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductCameras_ProductID",
                table: "ProductCameras",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPerformances_ProductID",
                table: "ProductPerformances",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSpecialFeatures_ProductID",
                table: "ProductSpecialFeatures",
                column: "ProductID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductBatteries");

            migrationBuilder.DropTable(
                name: "ProductCameras");

            migrationBuilder.DropTable(
                name: "ProductPerformances");

            migrationBuilder.DropTable(
                name: "ProductSpecialFeatures");

            migrationBuilder.AddColumn<string>(
                name: "ProductBattery",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductCamera",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductPerformance",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductSpecifications",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecialFeatures",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProductQuantities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductQuantities", x => x.Id);
                });
        }
    }
}
