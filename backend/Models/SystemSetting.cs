using System.ComponentModel.DataAnnotations;

namespace SmartCity.API.Models;

/// <summary>
/// Represents a global configuration parameter used to tune application behavior.
/// Examples include alert thresholds, feature flags, or contact emails.
/// </summary>
public class SystemSetting
{
    /// <summary>
    /// Internal primary key for the setting record.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// The unique identifier key used for retrieval (e.g., 'AutoEscalationDays').
    /// </summary>
    [Required, MaxLength(100)]
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// The current value assigned to this configuration key.
    /// </summary>
    [Required, MaxLength(500)]
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// Explains what this setting controls for administrative clarity.
    /// </summary>
    [MaxLength(300)]
    public string? Description { get; set; }

    /// <summary>
    /// Timestamp of the most recent administrative change.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
