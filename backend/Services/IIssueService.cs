using SmartCity.API.DTOs;

namespace SmartCity.API.Services;

/// <summary>
/// Defines the contract for managing urban issues and reports.
/// </summary>
public interface IIssueService
{
    /// <summary>
    /// Retrieves a filtered list of all city issues.
    /// </summary>
    /// <param name="status">Optional filter by status (Pending, Resolved, etc.).</param>
    /// <param name="priority">Optional filter by priority (Low, Medium, High).</param>
    /// <param name="area">Optional filter by geographic area name.</param>
    /// <param name="search">Optional keyword search for titles and descriptions.</param>
    /// <returns>A collection of matching <see cref="IssueDto"/> objects.</returns>
    Task<IEnumerable<IssueDto>> GetAllIssuesAsync(string? status, string? priority, string? area, string? search);

    /// <summary>
    /// Retrieves a specific issue report by its unique ID.
    /// </summary>
    /// <param name="id">The GUID of the issue.</param>
    /// <returns>The <see cref="IssueDto"/> if found; otherwise, null.</returns>
    Task<IssueDto?> GetIssueByIdAsync(Guid id);

    /// <summary>
    /// Submits a new urban issue report to the system.
    /// </summary>
    /// <param name="request">The data for the new report.</param>
    /// <returns>The created <see cref="IssueDto"/> with generated IDs and timestamps.</returns>
    Task<IssueDto> CreateIssueAsync(CreateIssueRequest request);

    /// <summary>
    /// Updates an existing issue report (e.g., changing status or assigning staff).
    /// </summary>
    /// <param name="id">The ID of the issue to update.</param>
    /// <param name="request">The updated data fields.</param>
    /// <returns>The updated <see cref="IssueDto"/>; or null if the issue wasn't found.</returns>
    Task<IssueDto?> UpdateIssueAsync(Guid id, UpdateIssueRequest request);

    /// <summary>
    /// Permanently removes an issue record from the database.
    /// </summary>
    /// <param name="id">The unique ID of the issue to delete.</param>
    /// <returns>True if deleted; false if not found.</returns>
    Task<bool> DeleteIssueAsync(Guid id);

    /// <summary>
    /// Retrieves all issues reported by a specific authenticated user.
    /// </summary>
    /// <param name="userId">The unique ID of the citizen user.</param>
    /// <returns>A list of issues associated with the user.</returns>
    Task<IEnumerable<IssueDto>> GetIssuesByUserIdAsync(Guid userId);
}
