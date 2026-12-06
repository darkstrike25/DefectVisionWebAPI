using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DefectVision.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSetupTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DevicePackageSetup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PackageName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MatchPatterns = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    MaxX = table.Column<int>(type: "int", nullable: false),
                    MaxY = table.Column<int>(type: "int", nullable: false),
                    TotalUnits = table.Column<int>(type: "int", nullable: false),
                    ColsPerPanel = table.Column<int>(type: "int", nullable: false),
                    PanelCount = table.Column<int>(type: "int", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DevicePackageSetup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SeverityThresholdSetup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ThresholdGroup = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LevelName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MinValue = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    MaxValue = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    ColorHex = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeverityThresholdSetup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StationSetup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StationName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AccentColor = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StationSetup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RejectCodeSetup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StationSetupId = table.Column<int>(type: "int", nullable: false),
                    MachineRejectCode = table.Column<int>(type: "int", nullable: true),
                    UserRejectCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayLabel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RejectCodeSetup", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RejectCodeSetup_StationSetup_StationSetupId",
                        column: x => x.StationSetupId,
                        principalTable: "StationSetup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DevicePackageSetup_DeviceCode",
                table: "DevicePackageSetup",
                column: "DeviceCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RejectCodeSetup_StationSetupId_UserRejectCode",
                table: "RejectCodeSetup",
                columns: new[] { "StationSetupId", "UserRejectCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SeverityThresholdSetup_ThresholdGroup_LevelName",
                table: "SeverityThresholdSetup",
                columns: new[] { "ThresholdGroup", "LevelName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StationSetup_StationName",
                table: "StationSetup",
                column: "StationName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DevicePackageSetup");

            migrationBuilder.DropTable(
                name: "RejectCodeSetup");

            migrationBuilder.DropTable(
                name: "SeverityThresholdSetup");

            migrationBuilder.DropTable(
                name: "StationSetup");
        }
    }
}
