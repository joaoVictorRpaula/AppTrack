using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AppTrack.INFRA.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CostCenter",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CostCenterCode = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CostCenter", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Database",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DatabaseName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Database", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "App",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "INTEGER", maxLength: 1, nullable: false),
                    InstallationLocation = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    IdCostCenter = table.Column<int>(type: "INTEGER", nullable: false),
                    IdDatabase = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_App", x => x.Id);
                    table.ForeignKey(
                        name: "FK_App_CostCenter_IdCostCenter",
                        column: x => x.IdCostCenter,
                        principalTable: "CostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_App_Database_IdDatabase",
                        column: x => x.IdDatabase,
                        principalTable: "Database",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SupportEmail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    IdApp = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportEmail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupportEmail_App_IdApp",
                        column: x => x.IdApp,
                        principalTable: "App",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "CostCenter",
                columns: new[] { "Id", "CostCenterCode", "CreatedAt", "DeletedAt", "ModifiedAt" },
                values: new object[,]
                {
                    { 1, "ABC112", new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 2, "ABC306", new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 3, "ABC909", new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null },
                    { 4, "ABC444", new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null }
                });

            migrationBuilder.InsertData(
                table: "Database",
                columns: new[] { "Id", "CreatedAt", "DatabaseName", "DeletedAt", "ModifiedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "SQL Server", null, null },
                    { 2, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Oracle", null, null },
                    { 3, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "MySQL", null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_App_IdCostCenter",
                table: "App",
                column: "IdCostCenter");

            migrationBuilder.CreateIndex(
                name: "IX_App_IdDatabase",
                table: "App",
                column: "IdDatabase");

            migrationBuilder.CreateIndex(
                name: "IX_SupportEmail_IdApp",
                table: "SupportEmail",
                column: "IdApp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SupportEmail");

            migrationBuilder.DropTable(
                name: "App");

            migrationBuilder.DropTable(
                name: "CostCenter");

            migrationBuilder.DropTable(
                name: "Database");
        }
    }
}
