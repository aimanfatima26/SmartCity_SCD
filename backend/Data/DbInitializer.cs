using Microsoft.EntityFrameworkCore;
using SmartCity.API.Models;

namespace SmartCity.API.Data;

/// <summary>
/// Provides utility methods to seed the database with initial data.
/// This ensures the system has default users and sample records upon first run.
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// Seeds the database with default admin accounts, citizen accounts, and sample issues if they do not already exist.
    /// </summary>
    /// <param name="context">The database context instance to be initialized.</param>
    public static void Initialize(ApplicationDbContext context)
    {
        // ── Step 1: Seed Default Users ────────────────────────
        
        // Define default credentials for testing and first-time login
        var adminEmail   = "admin@example.com";
        var citizenEmail = "citizen@example.com";

        // Create an Admin user if it doesn't already exist
        if (!context.Users.Any(u => u.Email == adminEmail))
        {
            context.Users.Add(new ApplicationUser
            {
                Id           = new Guid("11111111-1111-1111-1111-111111111111"),
                FullName     = "Admin User",
                Email        = adminEmail,
                // Securely hash the default password
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role         = "Admin",
                IsActive     = true
            });
        }

        // Create a sample Citizen user for demonstration purposes
        if (!context.Users.Any(u => u.Email == citizenEmail))
        {
            context.Users.Add(new ApplicationUser
            {
                Id           = new Guid("22222222-2222-2222-2222-222222222222"),
                FullName     = "John Doe",
                Email        = citizenEmail,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                Role         = "Citizen",
                IsActive     = true
            });
        }

        // Commit user changes to the database
        context.SaveChanges();

        // ── Step 2: Seed Sample Issues ───────────────────────
        
        // Only seed issues if the 'Issues' table is completely empty
        if (!context.Issues.Any())
        {
            var citizenId = new Guid("22222222-2222-2222-2222-222222222222");

            // Add a variety of issues with different types, areas, and statuses
            context.Issues.AddRange(
                new Issue { Title = "Broken Light", Type = "Broken Street Light", Area = "Downtown", Priority = "Medium", Status = "Pending", ReportedByUserId = citizenId, DateReported = DateTime.UtcNow.AddDays(-5) },
                new Issue { Title = "Large Pothole", Type = "Pothole", Area = "Westside", Priority = "High", Status = "In Progress", ReportedByUserId = citizenId, DateReported = DateTime.UtcNow.AddDays(-3) },
                new Issue { Title = "Water Leak", Type = "Water Leak", Area = "Eastgate", Priority = "High", Status = "Resolved", ReportedByUserId = citizenId, DateReported = DateTime.UtcNow.AddDays(-10) },
                new Issue { Title = "Graffiti", Type = "Graffiti", Area = "Midtown", Priority = "Low", Status = "Pending", ReportedByUserId = citizenId, DateReported = DateTime.UtcNow.AddDays(-2) }
            );
            
            // Save the newly created sample issues
            context.SaveChanges();
        }
    }
}