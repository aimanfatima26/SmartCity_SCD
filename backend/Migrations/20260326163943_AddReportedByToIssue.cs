using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartCity.API.Migrations
{
    /// <summary>
    /// Migration to add the 'ReportedByUserId' column to the Issues table.
    /// This allows linking each issue report to the specific user who submitted it.
    /// </summary>
    public partial class AddReportedByToIssue : Migration
    {
        /// <summary>
        /// Updates the database schema by adding the new column and removing initial hardcoded seed data 
        /// that was defined in the base model (switching to a more dynamic seeding approach).
        /// </summary>
        /// <param name="migrationBuilder">The builder for migration operations.</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── Step 1: Cleanup Initial Seed Data ────────────────────────────────
            // These deletions remove the sample data that was originally baked into the migration
            // to allow for cleaner management via the DbInitializer class.

            migrationBuilder.DeleteData(table: "Issues", keyColumn: "IssueID", keyValue: new Guid("15199a02-6747-4ff2-9147-a8f34a15f2c3"));
            migrationBuilder.DeleteData(table: "Issues", keyColumn: "IssueID", keyValue: new Guid("15d8fd89-939a-425d-baca-a4be69f05d96"));
            migrationBuilder.DeleteData(table: "Issues", keyColumn: "IssueID", keyValue: new Guid("3f32d99e-78f1-4e11-9798-5ed26bc0e69b"));
            migrationBuilder.DeleteData(table: "Issues", keyColumn: "IssueID", keyValue: new Guid("620276a1-6efb-48b7-8397-b199bba32011"));
            migrationBuilder.DeleteData(table: "Issues", keyColumn: "IssueID", keyValue: new Guid("6d867ea4-cdf6-4f6e-a9ab-908495a2bf26"));
            migrationBuilder.DeleteData(table: "Issues", keyColumn: "IssueID", keyValue: new Guid("703dd78d-b149-42cb-8a65-fb032d7ebe81"));
            migrationBuilder.DeleteData(table: "Issues", keyColumn: "IssueID", keyValue: new Guid("70e0cf34-34c3-4536-a676-3db13c4d224d"));
            migrationBuilder.DeleteData(table: "Issues", keyColumn: "IssueID", keyValue: new Guid("9a03ed3f-7739-41fe-9e12-afc0f0185e66"));
            migrationBuilder.DeleteData(table: "Issues", keyColumn: "IssueID", keyValue: new Guid("cef852ce-b391-4b5a-8960-78b985498c12"));
            migrationBuilder.DeleteData(table: "Issues", keyColumn: "IssueID", keyValue: new Guid("f9228681-4883-45b1-8c70-a990d9e02a94"));

            migrationBuilder.DeleteData(table: "Settings", keyColumn: "Id", keyValue: 1);
            migrationBuilder.DeleteData(table: "Settings", keyColumn: "Id", keyValue: 2);
            migrationBuilder.DeleteData(table: "Settings", keyColumn: "Id", keyValue: 3);
            migrationBuilder.DeleteData(table: "Settings", keyColumn: "Id", keyValue: 4);
            migrationBuilder.DeleteData(table: "Settings", keyColumn: "Id", keyValue: 5);

            migrationBuilder.DeleteData(table: "Users", keyColumn: "Id", keyValue: new Guid("11111111-1111-1111-1111-111111111111"));
            migrationBuilder.DeleteData(table: "Users", keyColumn: "Id", keyValue: new Guid("22222222-2222-2222-2222-222222222222"));
            migrationBuilder.DeleteData(table: "Users", keyColumn: "Id", keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            // ── Step 2: Add New Column ───────────────────────────────────────────
            migrationBuilder.AddColumn<Guid>(
                name: "ReportedByUserId",
                table: "Issues",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <summary>
        /// Reverts the changes by removing the column and restoring the old seed data.
        /// </summary>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReportedByUserId",
                table: "Issues");

            // Re-insertion of the original sample data
            migrationBuilder.InsertData(
                table: "Issues",
                columns: new[] { "IssueID", "Area", "AssignedToUserId", "DateReported", "Description", "LastUpdated", "Priority", "Status", "Title", "Type" },
                values: new object[,]
                {
                    { new Guid("15199a02-6747-4ff2-9147-a8f34a15f2c3"), "Uptown", null, new DateTime(2024, 2, 25, 8, 0, 0, 0, DateTimeKind.Utc), "Signal stuck on red for 3 hours.", new DateTime(2024, 2, 26, 8, 0, 0, 0, DateTimeKind.Utc), "High", "InProgress", "Broken traffic signal at 5th Ave", "Traffic" },
                    { new Guid("15d8fd89-939a-425d-baca-a4be69f05d96"), "Downtown", null, new DateTime(2024, 2, 28, 8, 0, 0, 0, DateTimeKind.Utc), "Residents smell gas near market square.", new DateTime(2024, 2, 29, 8, 0, 0, 0, DateTimeKind.Utc), "High", "Resolved", "Gas leak reported — Market St", "Emergency" },
                    { new Guid("3f32d99e-78f1-4e11-9798-5ed26bc0e69b"), "North Park", null, new DateTime(2024, 2, 27, 8, 0, 0, 0, DateTimeKind.Utc), "Construction rubble illegally dumped.", new DateTime(2024, 2, 29, 8, 0, 0, 0, DateTimeKind.Utc), "Medium", "Resolved", "Illegal dumping at North Park", "Pollution" },
                    { new Guid("620276a1-6efb-48b7-8397-b199bba32011"), "River Zone", null, new DateTime(2024, 2, 25, 8, 0, 0, 0, DateTimeKind.Utc), "Factory emission beyond allowed limits.", new DateTime(2024, 2, 25, 8, 0, 0, 0, DateTimeKind.Utc), "High", "Pending", "Industrial smoke near River Zone", "Pollution" },
                    { new Guid("6d867ea4-cdf6-4f6e-a9ab-908495a2bf26"), "Uptown", null, new DateTime(2024, 3, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Excessive noise after midnight on weekdays.", new DateTime(2024, 3, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Low", "Pending", "Noise complaint — Night Club", "Other" },
                    { new Guid("703dd78d-b149-42cb-8a65-fb032d7ebe81"), "Green Park", null, new DateTime(2024, 2, 26, 8, 0, 0, 0, DateTimeKind.Utc), "Large pothole causing vehicle damage.", new DateTime(2024, 2, 27, 8, 0, 0, 0, DateTimeKind.Utc), "Medium", "InProgress", "Pothole on Green Avenue", "Infrastructure" },
                    { new Guid("70e0cf34-34c3-4536-a676-3db13c4d224d"), "Downtown", null, new DateTime(2024, 2, 24, 8, 0, 0, 0, DateTimeKind.Utc), "Water accumulation causing traffic stoppage.", new DateTime(2024, 2, 24, 8, 0, 0, 0, DateTimeKind.Utc), "High", "Pending", "Flooded underpass on Main St", "Emergency" },
                    { new Guid("9a03ed3f-7739-41fe-9e12-afc0f0185e66"), "Westside", null, new DateTime(2024, 2, 28, 8, 0, 0, 0, DateTimeKind.Utc), "Heavy traffic every morning due to road works.", new DateTime(2024, 2, 28, 2, 0, 0, 0, DateTimeKind.Utc), "Low", "InProgress", "Congestion near School Zone", "Traffic" },
                    { new Guid("cef852ce-b391-4b5a-8960-78b985498c12"), "Elm District", null, new DateTime(2024, 2, 27, 8, 0, 0, 0, DateTimeKind.Utc), "Three consecutive lights not working at night.", new DateTime(2024, 2, 27, 8, 0, 0, 0, DateTimeKind.Utc), "Medium", "Pending", "Street light out — Elm Street", "Infrastructure" },
                    { new Guid("f9228681-4883-45b1-8c70-a990d9e02a94"), "Downtown", null, new DateTime(2024, 2, 29, 8, 0, 0, 0, DateTimeKind.Utc), "Public bin not emptied for 4 days.", new DateTime(2024, 3, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Low", "Resolved", "Overflowing bin at Central Square", "Other" }
                });

            migrationBuilder.InsertData(
                table: "Settings",
                columns: new[] { "Id", "Description", "Key", "UpdatedAt", "Value" },
                values: new object[,]
                {
                    { 1, "Default priority for new issues", "DefaultPriority", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Medium" },
                    { 2, "Max allowed open high-priority issues before alert", "HighPriorityThreshold", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "5" },
                    { 3, "Send email alerts for critical issues", "AlertEmailEnabled", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "true" },
                    { 4, "Email address for critical alerts", "AlertEmailRecipient", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@example.com" },
                    { 5, "Number of days after which a pending issue auto-escalates", "MaxReportedDaysThreshold", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "30" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "IsActive", "LastLogin", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@example.com", "Admin User", true, null, "$2a$12$K8GpnhxFdOSR3TnUHWxCVuGZRtdxhB0rg8k0RgxRjD7O2mBXwATVq", "Admin" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), "jane@example.com", "Jane Staff", true, null, "$2a$12$K8GpnhxFdOSR3TnUHWxCVuGZRtdxhB0rg8k0RgxRjD7O2mBXwATVq", "Staff" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "john@example.com", "John Field", true, null, "$2a$12$K8GpnhxFdOSR3TnUHWxCVuGZRtdxhB0rg8k0RgxRjD7O2mBXwATVq", "Staff" }
                });
        }
    }
}
