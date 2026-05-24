using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartCity.API.Migrations
{
    /// <summary>
    /// Migration to extend the 'Users' table with additional contact information.
    /// Adds 'Phone' and 'Address' fields to user profiles.
    /// </summary>
    public partial class AddUserPhoneAndAddress : Migration
    {
        /// <summary>
        /// Adds the 'Phone' and 'Address' columns to the 'Users' table.
        /// </summary>
        /// <param name="migrationBuilder">The builder for migration operations.</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── Step 1: Add Address Column ───────────────────────────────────
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Users",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            // ── Step 2: Add Phone Column ─────────────────────────────────────
            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Users",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);
        }

        /// <summary>
        /// Reverts the changes by dropping the 'Phone' and 'Address' columns.
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Users");
        }
    }
}
