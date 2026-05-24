using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartCity.API.Data;
using SmartCity.API.DTOs;
using System.Security.Claims;

namespace SmartCity.API.Controllers;

/// <summary>
/// Provides personal profile management for the authenticated user.
/// Allows citizens and admins to view and update their own personal data.
/// </summary>
[ApiController]
[Route("api/profile")]
[Authorize]
[Produces("application/json")]
public class ProfileController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProfileController"/> class.
    /// </summary>
    /// <param name="db">The database context used for profile data persistence.</param>
    public ProfileController(ApplicationDbContext db) => _db = db;

    /// <summary>
    /// Helper method to extract the unique identifier of the currently logged-in user from JWT claims.
    /// </summary>
    /// <returns>The user's unique GUID if successfully parsed; otherwise, null.</returns>
    private Guid? CurrentUserId()
    {
        // NameIdentifier claim usually contains the subject (user ID)
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(claim, out var id) ? id : null;
    }

    /// <summary>
    /// Retrieves the complete profile information for the currently authenticated user.
    /// </summary>
    /// <returns>The user's profile details as a <see cref="UserDto"/>.</returns>
    /// <response code="200">The profile was found and returned.</response>
    /// <response code="401">The user is not authenticated or the token is invalid.</response>
    /// <response code="404">The user record could not be found in the system.</response>
    [HttpGet]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyProfile()
    {
        // Extract ID from token
        var userId = CurrentUserId();
        if (userId == null) return Unauthorized();

        // Fetch user from database
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound();

        // Map domain model to DTO and return
        return Ok(new UserDto(
            user.Id, user.FullName, user.Email, user.Role,
            user.IsActive, user.CreatedAt, user.LastLogin,
            user.Phone, user.Address
        ));
    }

    /// <summary>
    /// Updates specific fields of the logged-in user's profile (e.g., Name, Phone, Address).
    /// </summary>
    /// <param name="request">The updated profile data.</param>
    /// <returns>The updated user profile details.</returns>
    /// <response code="200">The profile was updated successfully.</response>
    /// <response code="401">Unauthorized access.</response>
    /// <response code="404">User record not found.</response>
    [HttpPut]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateMyProfile([FromBody] CitizenProfileUpdateRequest request)
    {
        // Extract ID from token
        var userId = CurrentUserId();
        if (userId == null) return Unauthorized();

        // Fetch user from database
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound();

        // Apply changes from request if values are provided
        if (!string.IsNullOrWhiteSpace(request.FullName)) user.FullName = request.FullName.Trim();
        if (request.Phone   != null) user.Phone   = request.Phone.Trim();
        if (request.Address != null) user.Address = request.Address.Trim();

        // Persist changes to the database
        await _db.SaveChangesAsync();

        // Return the updated state
        return Ok(new UserDto(
            user.Id, user.FullName, user.Email, user.Role,
            user.IsActive, user.CreatedAt, user.LastLogin,
            user.Phone, user.Address
        ));
    }
}
