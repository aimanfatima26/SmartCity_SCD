using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCity.API.DTOs;
using SmartCity.API.Services;
using System.Security.Claims;

namespace SmartCity.API.Controllers;

/// <summary>
/// Manages urban issue reports including CRUD operations, advanced filtering, 
/// and specialized views for citizens and administrators.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class IssuesController : ControllerBase
{
    private readonly IIssueService _issueService;

    /// <summary>
    /// Initializes a new instance of the <see cref="IssuesController"/> class.
    /// </summary>
    /// <param name="issueService">The service that handles issue-related business logic.</param>
    public IssuesController(IIssueService issueService) => _issueService = issueService;

    /// <summary>
    /// Retrieves a list of city issues with optional filtering and search capabilities.
    /// Used primarily by admins to browse and manage the system.
    /// </summary>
    /// <param name="status">Optional: Filter by issue status (e.g., 'Pending', 'InProgress', 'Resolved').</param>
    /// <param name="priority">Optional: Filter by priority level (e.g., 'High', 'Medium', 'Low').</param>
    /// <param name="area">Optional: Filter by geographic area name (partial match).</param>
    /// <param name="search">Optional: Text search across title and description fields.</param>
    /// <returns>A collection of matching <see cref="IssueDto"/> objects.</returns>
    /// <response code="200">Successfully retrieved the list of issues.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<IssueDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetIssues(
        [FromQuery] string? status,
        [FromQuery] string? priority,
        [FromQuery] string? area,
        [FromQuery] string? search)
    {
        // Fetch issues from the service based on provided filters
        var issues = await _issueService.GetAllIssuesAsync(status, priority, area, search);
        return Ok(issues);
    }

    /// <summary>
    /// Retrieves full details for a specific city issue by its unique identifier.
    /// </summary>
    /// <param name="id">The unique GUID of the issue.</param>
    /// <returns>The <see cref="IssueDto"/> if found; otherwise, a 404 response.</returns>
    /// <response code="200">The issue was found and returned.</response>
    /// <response code="404">No issue exists with the provided ID.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(IssueDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetIssue(Guid id)
    {
        var issue = await _issueService.GetIssueByIdAsync(id);
        
        // Return 404 if the record is missing in the database
        return issue == null ? NotFound(new { message = "Issue not found." }) : Ok(issue);
    }

    /// <summary>
    /// Reports and saves a new city issue. Automatically associates the report 
    /// with the currently authenticated user.
    /// </summary>
    /// <param name="request">The data for the new issue report.</param>
    /// <returns>The newly created issue data including its generated ID.</returns>
    /// <response code="201">The issue was created successfully.</response>
    [HttpPost]
    [ProducesResponseType(typeof(IssueDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateIssue([FromBody] CreateIssueRequest request)
    {
        // Extract the user ID from the JWT claims to identify the reporter
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        // If the request doesn't specify a user (common for citizens), use the authenticated ID
        if (Guid.TryParse(userIdClaim, out var userId) && !request.ReportedByUserId.HasValue)
        {
            request = request with { ReportedByUserId = userId };
        }

        // Save the issue through the service layer
        var issue = await _issueService.CreateIssueAsync(request);
        
        // Return 201 Created with the Location header pointing to the single item endpoint
        return CreatedAtAction(nameof(GetIssue), new { id = issue.IssueID }, issue);
    }

    /// <summary>
    /// Retrieves all issues specifically reported by the currently logged-in citizen.
    /// </summary>
    /// <returns>A list of issues owned by the user.</returns>
    /// <response code="200">List of user's issues retrieved.</response>
    /// <response code="401">User is not authenticated or session has expired.</response>
    [HttpGet("my-issues")]
    [ProducesResponseType(typeof(IEnumerable<IssueDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetMyIssues()
    {
        // Parse the user ID from claims
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { message = "Invalid user token." });

        // Filter issues to only those created by this user
        var issues = await _issueService.GetIssuesByUserIdAsync(userId);
        return Ok(issues);
    }

    /// <summary>
    /// Updates the details of an existing issue (e.g., changing status or assigning priority).
    /// </summary>
    /// <param name="id">The unique ID of the issue to update.</param>
    /// <param name="request">The updated data fields.</param>
    /// <returns>The updated issue object.</returns>
    /// <response code="200">The update was successful.</response>
    /// <response code="404">The issue to update was not found.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(IssueDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateIssue(Guid id, [FromBody] UpdateIssueRequest request)
    {
        var issue = await _issueService.UpdateIssueAsync(id, request);
        return issue == null ? NotFound(new { message = "Issue not found." }) : Ok(issue);
    }

    /// <summary>
    /// Deletes an issue report. Admins can delete any report; citizens can 
    /// only delete reports they created themselves.
    /// </summary>
    /// <param name="id">The unique ID of the issue to delete.</param>
    /// <returns>A 204 No Content response if successful.</returns>
    /// <response code="204">Deleted successfully.</response>
    /// <response code="403">User does not have permission to delete this record.</response>
    /// <response code="404">The issue was not found.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteIssue(Guid id)
    {
        // Get user details for authorization check
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var roleClaim   = User.FindFirstValue(ClaimTypes.Role);
        Guid.TryParse(userIdClaim, out var userId);

        // Fetch the existing record to verify ownership
        var issue = await _issueService.GetIssueByIdAsync(id);
        if (issue == null) return NotFound(new { message = "Issue not found." });

        // Authorization logic: Only Admins or the original reporter can delete
        if (roleClaim != "Admin" && issue.ReportedByUserId != userId)
            return Forbid();

        // Perform the deletion
        var deleted = await _issueService.DeleteIssueAsync(id);
        return deleted ? NoContent() : NotFound(new { message = "Issue not found." });
    }
}
