using System.ComponentModel.DataAnnotations;

namespace SmartCity.API.Models;

/// <summary>
/// Represents a user within the Smart City ecosystem.
/// Supports different roles such as 'Admin', 'Staff', and 'Citizen'.
/// </summary>
public class ApplicationUser
{
    /// <summary>
    /// Unique identifier for the user.
    /// </summary>
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// The user's full legal name.
    /// </summary>
    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Unique login email address. Enforced as unique in the database.
    /// </summary>
    [Required, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// The secure BCrypt hash of the user's password.
    /// </summary>
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// User permission level (e.g., 'Admin', 'Staff', 'Citizen').
    /// </summary>
    [Required, MaxLength(20)]
    public string Role { get; set; } = "Staff";

    /// <summary>
    /// If false, the user is prevented from logging in.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Optional contact phone number.
    /// </summary>
    [MaxLength(30)]
    public string? Phone { get; set; }

    /// <summary>
    /// Optional physical residential or business address.
    /// </summary>
    [MaxLength(300)]
    public string? Address { get; set; }

    /// <summary>
    /// Timestamp when the account was first created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The last time the user successfully authenticated.
    /// </summary>
    public DateTime? LastLogin { get; set; }
}
