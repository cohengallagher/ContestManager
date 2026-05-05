using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ContestManager.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CompetitionSlots",
                columns: table => new
                {
                    CompetitionSlotId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    DivisionEvent = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    BoardLabel = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    StartsAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndsAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DisplayOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompetitionSlots", x => x.CompetitionSlotId);
                });

            migrationBuilder.CreateTable(
                name: "Contestants",
                columns: table => new
                {
                    ContestantId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    School = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 160, nullable: false),
                    DivisionEvent = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    CheckedInStatus = table.Column<bool>(type: "INTEGER", nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contestants", x => x.ContestantId);
                });

            migrationBuilder.InsertData(
                table: "Contestants",
                columns: new[] { "ContestantId", "CheckedInStatus", "DivisionEvent", "Email", "FirstName", "LastName", "RegistrationDate", "School" },
                values: new object[,]
                {
                    { 1, true, "Novice", "alex.rivera@example.com", "Alex", "Rivera", new DateTime(2026, 1, 15, 14, 0, 0, 0, DateTimeKind.Utc), "Northview High" },
                    { 2, false, "Advanced", "jordan.lee@example.com", "Jordan", "Lee", new DateTime(2026, 1, 15, 15, 0, 0, 0, DateTimeKind.Utc), "Central Academy" },
                    { 3, false, "Novice", "sam.nguyen@example.com", "Sam", "Nguyen", new DateTime(2026, 1, 15, 16, 0, 0, 0, DateTimeKind.Utc), "Eastside STEM" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompetitionSlots_StartsAt",
                table: "CompetitionSlots",
                column: "StartsAt");

            migrationBuilder.CreateIndex(
                name: "IX_Contestants_DivisionEvent",
                table: "Contestants",
                column: "DivisionEvent");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompetitionSlots");

            migrationBuilder.DropTable(
                name: "Contestants");
        }
    }
}
