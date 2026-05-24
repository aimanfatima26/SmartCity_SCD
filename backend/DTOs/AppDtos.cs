using System.ComponentModel.DataAnnotations;

namespace SmartCity.API.DTOs;

// ─── Auth DTOs ────────────────────────────────────────────────────────────────────

/// <summary>
/// Data required for a user to authenticate and obtain a JWT token.
/// </summary>
/// <param name="Email">The registered email address of the user.</param>
/// <param name="Password">The user's account password.</param>
public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required]               string Password
);

/// <summary>
/// Data required to register a new user account in the system.
/// </summary>
/// <param name="FullName">The legal full name of the user.</param>
/// <param name="Email">A unique email address for the account.</param>
/// <param name="Password">A secure password (minimum 6 characters).</param>
/// <param name="Role">The system role (default: 'Citizen').</param>
/// <param name="Phone">Optional contact phone number.</param>
/// <param name="Address">Optional residential address.</param>
public record SignupRequest(
    [Required, MaxLength(100)]        string FullName,
    [Required, EmailAddress]          string Email,
    [Required, MinLength(6)]          string Password,
    [MaxLength(20)]                   string Role     = "Citizen",
    [MaxLength(30)]                   string? Phone   = null,
    [MaxLength(300)]                  string? Address = null
);

/// <summary>
/// The response payload containing the JWT token and basic user profile information.
/// </summary>
/// <param name="Token">The generated JWT bearer token.</param>
/// <param name="UserId">The unique identifier of the user.</param>
/// <param name="FullName">The full name of the authenticated user.</param>
/// <param name="Email">The user's email address.</param>
/// <param name="Role">The user's role (Admin or Citizen).</param>
/// <param name="ExpiresAt">The exact timestamp when the token expires.</param>
public record TokenResponse(
    string Token,
    string UserId,
    string FullName,
    string Email,
    string Role,
    DateTime ExpiresAt
);

// ─── User DTOs ─────────────────────────────────────────────────────────────────────

/// <summary>
/// Represents a complete user profile as returned by administrative and profile endpoints.
/// </summary>
public record UserDto(
    Guid      Id,
    string    FullName,
    string    Email,
    string    Role,
    bool      IsActive,
    DateTime  CreatedAt,
    DateTime? LastLogin,
    string?   Phone   = null,
    string?   Address = null
);

/// <summary>
/// Admin-only request to manually create a new system user.
/// </summary>
public record CreateUserRequest(
    [Required, MaxLength(100)] string FullName,
    [Required, EmailAddress]   string Email,
    [Required, MinLength(6)]   string Password,
    [MaxLength(20)]            string Role = "Staff"
);

/// <summary>
/// Data structure for updating an existing user's information. 
/// Null fields will be ignored during the update.
/// </summary>
public record UpdateUserRequest(
    [MaxLength(100)] string? FullName,
    [EmailAddress]   string? Email,
    [MaxLength(20)]  string? Role,
    bool?            IsActive,
    [MaxLength(30)]  string? Phone   = null,
    [MaxLength(300)] string? Address = null
);

/// <summary>
/// Specialized request for a Citizen to update their own profile details.
/// </summary>
public record CitizenProfileUpdateRequest(
    [MaxLength(100)] string? FullName,
    [MaxLength(30)]  string? Phone,
    [MaxLength(300)] string? Address
);

// ─── Issue DTOs ────────────────────────────────────────────────────────────────────

/// <summary>
/// Detailed representation of a reported city issue.
/// </summary>
public record IssueDto(
    Guid     IssueID,
    string   Title,
    string   Description,
    string   Type,
    string   Area,
    string   Priority,
    string   Status,
    DateTime DateReported,
    DateTime LastUpdated,
    Guid?    ReportedByUserId,
    Guid?    AssignedToUserId
);

/// <summary>
/// Data required to report a new urban issue.
/// </summary>
public record CreateIssueRequest(
    [Required, MaxLength(200)]  string Title,
    [MaxLength(2000)]           string Description,
    [Required, MaxLength(50)]   string Type,
    [Required, MaxLength(100)]  string Area,
    [MaxLength(20)]             string Priority = "Medium",
    Guid?                       ReportedByUserId = null,
    Guid?                       AssignedToUserId = null
);

/// <summary>
/// Data for updating an existing issue (e.g., status changes or priority reassignment).
/// </summary>
public record UpdateIssueRequest(
    [MaxLength(200)]  string? Title,
    [MaxLength(2000)] string? Description,
    [MaxLength(50)]   string? Type,
    [MaxLength(100)]  string? Area,
    [MaxLength(20)]   string? Priority,
    [MaxLength(30)]   string? Status,
    Guid?             AssignedToUserId
);

// ─── Dashboard DTOs ────────────────────────────────────────────────────────────────

/// <summary>
/// High-level KPI summary for the dashboard.
/// </summary>
public record DashboardSummaryDto(
    int    TotalIssues,
    int    ResolvedCount,
    double ResolvedPercentage,
    int    HighPriorityCount,
    int    PendingCount,
    int    InProgressCount
);

/// <summary>
/// Represents severity statistics for a specific geographic area.
/// </summary>
public record AreaSeverityDto(string Area, int IssueCount, int HighPriorityCount);

/// <summary>
/// A data point for the 7-day trend line chart.
/// </summary>
public record TrendPointDto(string Date, int IssueCount);

/// <summary>
/// The master DTO containing all data needed to render the Admin or User dashboard.
/// </summary>
public record DashboardDto(
    DashboardSummaryDto          Summary,
    IEnumerable<AreaSeverityDto> TopAreasBySeverity,
    IEnumerable<TrendPointDto>   Last7DaysTrend,
    IEnumerable<TypeBreakdownDto> TypeBreakdown
);

/// <summary>
/// Represents the count of issues for a specific problem type (e.g., 'Pothole').
/// </summary>
public record TypeBreakdownDto(string Type, int Count);

// ─── Settings DTOs ─────────────────────────────────────────────────────────────────

/// <summary>
/// Represents a system configuration setting.
/// </summary>
public record SettingDto(
    int    Id,
    string Key,
    string Value,
    string? Description,
    DateTime UpdatedAt
);

/// <summary>
/// Request to update a setting's value.
/// </summary>
public record UpdateSettingRequest(
    [Required] string Value
);

// ─── Notification DTOs ────────────────────────────────────────────────────────────

/// <summary>
/// Represents a system notification delivered to a user.
/// </summary>
public record NotificationDto(
    Guid Id,
    string Title,
    string Message,
    bool IsRead,
    DateTime CreatedAt
);
