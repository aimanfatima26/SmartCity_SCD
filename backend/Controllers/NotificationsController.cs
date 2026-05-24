using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCity.API.Data;
using SmartCity.API.DTOs;
using System.Security.Claims;

namespace SmartCity.API.Controllers;

/// <summary>
/// Manages user-specific system notifications, such as status updates on reported issues.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class NotificationsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Initializes a new instance of the <see cref="NotificationsController"/> class.
    /// </summary>
    /// <param name="db">The database context for accessing notification records.</param>
    public NotificationsController(ApplicationDbContext db) => _db = db;

    /// <summary>
    /// Retrieves the most recent notifications for the currently authenticated user.
    /// Returns up to 20 notifications ordered by their creation date.
    /// </summary>
    /// <returns>A collection of <see cref="NotificationDto"/> objects.</returns>
    /// <response code="200">The notification list was retrieved successfully.</response>
    /// <response code="401">The user is not authenticated.</response>
    [HttpGet("my-notifications")]
    [ProducesResponseType(typeof(IEnumerable<NotificationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyNotifications()
    {
        // Parse the unique ID of the authenticated user from the token claims
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        // Query the database for notifications belonging to this user
        var notifs = await _db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(20) // Limit to the 20 most recent entries for performance
            .Select(n => new NotificationDto(n.Id, n.Title, n.Message, n.IsRead, n.CreatedAt))
            .ToListAsync();

        // Return 200 OK with the notification list
        return Ok(notifs);
    }

    /// <summary>
    /// Marks a specific notification as 'read' by its unique identifier.
    /// </summary>
    /// <param name="id">The unique GUID of the notification.</param>
    /// <returns>A confirmation message if successful.</returns>
    /// <response code="200">The notification was updated successfully.</response>
    /// <response code="404">The notification was not found or does not belong to the user.</response>
    [HttpPut("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        // Parse the user ID for authorization check
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        // Find the notification ensuring it belongs to the authenticated user
        var notif = await _db.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
        
        // If not found, return 404 to avoid leaking existence of other users' notifications
        if (notif == null) return NotFound();

        // Update the status and persist to database
        notif.IsRead = true;
        await _db.SaveChangesAsync();

        return Ok(new { message = "Marked as read." });
    }
}
