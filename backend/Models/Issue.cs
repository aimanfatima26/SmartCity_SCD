using System.ComponentModel.DataAnnotations;

namespace SmartCity.API.Models;

/// <summary>
/// Represents an urban issue or request (e.g., pothole, gas leak) 
/// reported by a citizen for city maintenance or emergency response.
/// </summary>
public class Issue
{
    /// <summary>
    /// Unique identifier for the issue report.
    /// </summary>
    [Key]
    public Guid IssueID { get; set; } = Guid.NewGuid();

    /// <summary>
    /// A short, descriptive title of the problem.
    /// </summary>
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description providing context or specific location details.
    /// </summary>
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// The category of the issue (e.g., 'Traffic', 'Pollution', 'Infrastructure').
    /// </summary>
    [Required, MaxLength(50)]
    public string Type { get; set; } = "Other";

    /// <summary>
    /// The geographic area or neighborhood where the issue is located.
    /// </summary>
    [Required, MaxLength(100)]
    public string Area { get; set; } = string.Empty;

    /// <summary>
    /// Urgency level of the report ('High', 'Medium', 'Low').
    /// </summary>
    [Required, MaxLength(20)]
    public string Priority { get; set; } = "Medium";

    /// <summary>
    /// Current lifecycle state of the issue ('Pending', 'In Progress', 'Resolved').
    /// </summary>
    [Required, MaxLength(30)]
    public string Status { get; set; } = "Pending";

    /// <summary>
    /// The exact date and time the report was submitted.
    /// </summary>
    public DateTime DateReported { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The last time the issue status or details were modified.
    /// </summary>
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// The ID of the staff member responsible for handling this issue.
    /// </summary>
    public Guid? AssignedToUserId { get; set; }

    /// <summary>
    /// The ID of the user (Citizen) who originally reported the problem.
    /// </summary>
    public Guid? ReportedByUserId { get; set; }
}
