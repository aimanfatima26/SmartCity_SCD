using Microsoft.EntityFrameworkCore;
using SmartCity.API.Models;

namespace SmartCity.API.Data;

/// <summary>
/// The primary database context class for the Smart City application.
/// It coordinates Entity Framework Core functionality for the SQL database, 
/// including mapping domain models to database tables and managing transactions.
/// </summary>
public class ApplicationDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationDbContext"/> class 
    /// with the specified options (e.g., connection string, provider).
    /// </summary>
    /// <param name="options">The options to be used by this context.</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    /// <summary>
    /// Gets or sets the collection of Users in the system (Admins and Citizens).
    /// Maps to the 'Users' table.
    /// </summary>
    public DbSet<ApplicationUser> Users { get; set; } = null!;

    /// <summary>
    /// Gets or sets the collection of urban Issues reported by users.
    /// Maps to the 'Issues' table.
    /// </summary>
    public DbSet<Issue> Issues { get; set; } = null!;

    /// <summary>
    /// Gets or sets the global system configuration Settings.
    /// Maps to the 'Settings' table.
    /// </summary>
    public DbSet<SystemSetting> Settings { get; set; } = null!;

    /// <summary>
    /// Gets or sets the system Notifications sent to users.
    /// Maps to the 'Notifications' table.
    /// </summary>
    public DbSet<Notification> Notifications { get; set; } = null!;

    /// <summary>
    /// Configures the database schema and model relationships using the Fluent API.
    /// This method is called by EF Core during model initialization.
    /// </summary>
    /// <param name="modelBuilder">The builder being used to construct the model for this context.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Call the base implementation to ensure default behaviors are applied
        base.OnModelCreating(modelBuilder);

        // ── Database Constraints & Indexes ──────────────────────────────────────────
        
        // Enforce uniqueness on User emails to prevent duplicate accounts
        modelBuilder.Entity<ApplicationUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Enforce uniqueness on System Setting keys to prevent duplicate config entries
        modelBuilder.Entity<SystemSetting>()
            .HasIndex(s => s.Key)
            .IsUnique();

        // Note: We use DbInitializer for seeding initial data instead of HasData here
        // to maintain better control over the seeding process during application startup.
    }
}