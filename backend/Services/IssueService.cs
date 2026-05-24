using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartCity.API.Data;
using SmartCity.API.DTOs;
using SmartCity.API.Models;

namespace SmartCity.API.Services;

/// <summary>
/// Implements the business logic for urban issue management. 
/// This includes filtering, reporting new issues, and triggering notifications 
/// when issue statuses change.
/// </summary>
public class IssueService : IIssueService
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="IssueService"/> class.
    /// </summary>
    /// <param name="db">The database context for data persistence.</param>
    /// <param name="mapper">The mapper for DTO/Entity transformations.</param>
    public IssueService(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    /// <summary>
    /// Fetches issues from the database with dynamic filtering based on status, priority, and location.
    /// </summary>
    /// <param name="status">Filter by 'Pending', 'In Progress', or 'Resolved'.</param>
    /// <param name="priority">Filter by urgency level.</param>
    /// <param name="area">Keyword filter for geographic location.</param>
    /// <param name="search">Keyword search for title and description.</param>
    /// <returns>A list of filtered issues.</returns>
    public async Task<IEnumerable<IssueDto>> GetAllIssuesAsync(
        string? status, string? priority, string? area, string? search)
    {
        var query = _db.Issues.AsQueryable();

        // Step 1: Apply categorical filters if provided
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(i => i.Status   == status);

        if (!string.IsNullOrWhiteSpace(priority))
            query = query.Where(i => i.Priority == priority);

        if (!string.IsNullOrWhiteSpace(area))
            query = query.Where(i => i.Area.Contains(area));

        // Step 2: Apply full-text search on descriptive fields
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(i =>
                i.Title.Contains(search) || i.Description.Contains(search));

        // Step 3: Execute query and sort by the most recent report date
        var issues = await query
            .OrderByDescending(i => i.DateReported)
            .ToListAsync();

        return _mapper.Map<IEnumerable<IssueDto>>(issues);
    }

    /// <summary>
    /// Finds a single issue by its unique GUID.
    /// </summary>
    /// <param name="id">The issue ID.</param>
    /// <returns>The issue DTO or null.</returns>
    public async Task<IssueDto?> GetIssueByIdAsync(Guid id)
    {
        var issue = await _db.Issues.FindAsync(id);
        return issue == null ? null : _mapper.Map<IssueDto>(issue);
    }

    /// <summary>
    /// Creates a new issue report and notifies all system administrators.
    /// </summary>
    /// <param name="request">The issue data from the citizen.</param>
    /// <returns>The persisted issue data.</returns>
    public async Task<IssueDto> CreateIssueAsync(CreateIssueRequest request)
    {
        // Map the request to the database model
        var issue = _mapper.Map<Issue>(request);
        
        // Step 1: Set initial system metadata
        issue.DateReported     = DateTime.UtcNow;
        issue.LastUpdated      = DateTime.UtcNow;
        issue.Status           = "Pending"; // New reports default to Pending status
        
        // Link the report to the submitting user
        if (request.ReportedByUserId.HasValue)
            issue.ReportedByUserId = request.ReportedByUserId;

        _db.Issues.Add(issue);
        
        // Step 2: Trigger Notifications for Administrators
        // This ensures staff are aware of new reports in real-time.
        var admins = await _db.Users.Where(u => u.Role == "Admin").ToListAsync();
        foreach (var admin in admins)
        {
            _db.Notifications.Add(new Notification
            {
                UserId    = admin.Id,
                Title     = "New Issue Reported",
                Message   = $"A new {issue.Priority} priority {issue.Type} has been reported in {issue.Area}.",
                CreatedAt = DateTime.UtcNow,
                IsRead    = false
            });
        }

        // Save everything in a single transaction
        await _db.SaveChangesAsync();
        return _mapper.Map<IssueDto>(issue);
    }

    /// <summary>
    /// Updates an issue's details and notifies the reporter if the status changes.
    /// </summary>
    /// <param name="id">The ID of the issue to modify.</param>
    /// <param name="request">The updated fields.</param>
    /// <returns>The updated issue state.</returns>
    public async Task<IssueDto?> UpdateIssueAsync(Guid id, UpdateIssueRequest request)
    {
        var issue = await _db.Issues.FindAsync(id);
        if (issue == null) return null;

        string oldStatus = issue.Status;

        // Step 1: Apply patches (Partial Updates)
        if (request.Title       != null) issue.Title       = request.Title;
        if (request.Description != null) issue.Description = request.Description;
        if (request.Type        != null) issue.Type        = request.Type;
        if (request.Area        != null) issue.Area        = request.Area;
        if (request.Priority    != null) issue.Priority    = request.Priority;
        if (request.Status      != null) issue.Status      = request.Status;
        if (request.AssignedToUserId.HasValue)
            issue.AssignedToUserId = request.AssignedToUserId;

        // Step 2: Generate User Notifications on Status Change
        // Keeps the citizen informed about the progress of their reported issue.
        if (request.Status != null && request.Status != oldStatus && issue.ReportedByUserId.HasValue)
        {
            _db.Notifications.Add(new Notification
            {
                UserId = issue.ReportedByUserId.Value,
                Title = "Issue Status Updated",
                Message = $"Your issue '{issue.Title}' has been updated to '{issue.Status}'.",
                CreatedAt = DateTime.UtcNow
            });
        }

        issue.LastUpdated = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return _mapper.Map<IssueDto>(issue);
    }

    /// <summary>
    /// Permanently deletes an issue from the system.
    /// </summary>
    /// <param name="id">The ID of the issue to remove.</param>
    /// <returns>True if the issue was found and deleted.</returns>
    public async Task<bool> DeleteIssueAsync(Guid id)
    {
        var issue = await _db.Issues.FindAsync(id);
        if (issue == null) return false;

        _db.Issues.Remove(issue);
        await _db.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Fetches all issues reported by a specific citizen user.
    /// </summary>
    /// <param name="userId">The unique GUID of the user.</param>
    /// <returns>A list of personal issue reports.</returns>
    public async Task<IEnumerable<IssueDto>> GetIssuesByUserIdAsync(Guid userId)
    {
        var issues = await _db.Issues
            .Where(i => i.ReportedByUserId == userId)
            .OrderByDescending(i => i.DateReported)
            .ToListAsync();
        return _mapper.Map<IEnumerable<IssueDto>>(issues);
    }
}
