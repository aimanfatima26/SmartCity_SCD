using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartCity.API.Migrations
{
    /// <summary>
    /// Migration to introduce the 'Notifications' table to the database.
    /// This table enables the system to send alerts and updates to individual users.
    /// </summary>
    public partial class AddNotifications : Migration
    {
        /// <summary>
        /// Creates the 'Notifications' table schema.
        /// </summary>
        /// <param name="migrationBuilder">The builder for migration operations.</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── Step 1: Create 'Notifications' Table ───────────────────────────
            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false), // Recipient user ID
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false), // Status flag
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                });
        }

        /// <summary>
        /// Reverts the migration by dropping the 'Notifications' table.
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Notifications");
        }
    }
}
