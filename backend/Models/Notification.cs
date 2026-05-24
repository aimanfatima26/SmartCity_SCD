using System.ComponentModel.DataAnnotations;

namespace SmartCity.API.Models;

/// <summary>
/// Represents a targeted alert or message sent to a specific user.
/// Notifications are triggered by system events like status updates on reported issues.
/// </summary>
public class Notification
{
    /// <summary>
    /// Unique identifier for the notification.
    /// </summary>
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// The ID of the recipient user.
    /// </summary>
    [Required]
    public Guid UserId { get; set; }

    /// <summary>
    /// A short summary of the alert (e.g., 'Status Updated').
    /// </summary>
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed message content describing the event.
    /// </summary>
    [Required, MaxLength(1000)]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// If true, the user has viewed the notification in the application.
    /// </summary>
    public bool IsRead { get; set; } = false;

    /// <summary>
    /// The exact date and time the notification was generated.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
