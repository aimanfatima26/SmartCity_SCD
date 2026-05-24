using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCity.API.DTOs;
using SmartCity.API.Services;

namespace SmartCity.API.Controllers;

/// <summary>
/// Provides administrative management of system user accounts.
/// Most operations are restricted to users with the 'Admin' role.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    /// <summary>
    /// Initializes a new instance of the <see cref="UsersController"/> class.
    /// </summary>
    /// <param name="userService">The service that handles user-related data operations.</param>
    public UsersController(IUserService userService) => _userService = userService;

    /// <summary>
    /// Retrieves a list of all registered users in the system.
    /// Access Restricted: Admin Only.
    /// </summary>
    /// <returns>A collection of <see cref="UserDto"/> objects.</returns>
    /// <response code="200">The user list was retrieved successfully.</response>
    /// <response code="403">The authenticated user does not have the Admin role.</response>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IEnumerable<UserDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUsers()
    {
        // Fetch all users from the database via the service
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }

    /// <summary>
    /// Retrieves the profile details of a specific user by their unique identifier.
    /// Access Restricted: Admin Only.
    /// </summary>
    /// <param name="id">The unique GUID of the user.</param>
    /// <returns>The <see cref="UserDto"/> if found; otherwise, a 404 response.</returns>
    /// <response code="200">The user was found and returned.</response>
    /// <response code="404">No user exists with the provided ID.</response>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUser(Guid id)
    {
        // Attempt to find the specific user record
        var user = await _userService.GetUserByIdAsync(id);
        
        // Return 404 if the ID is invalid or missing
        return user == null ? NotFound(new { message = "User not found." }) : Ok(user);
    }

    /// <summary>
    /// Manually creates a new user account (e.g., creating an Admin or Citizen account).
    /// Access Restricted: Admin Only.
    /// </summary>
    /// <param name="request">The registration details for the new user.</param>
    /// <returns>The newly created user data.</returns>
    /// <response code="201">The user account was created successfully.</response>
    /// <response code="409">The provided email address already belongs to an existing account.</response>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        // Persist the new user via the service
        var user = await _userService.CreateUserAsync(request);
        
        // Conflict check: ensure email uniqueness
        if (user == null)
            return Conflict(new { message = $"Email '{request.Email}' already exists." });

        // Return 201 Created with the user object
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    /// <summary>
    /// Updates the information for an existing user account (e.g., updating Name or changing Role).
    /// Access Restricted: Admin Only.
    /// </summary>
    /// <param name="id">The unique ID of the user to update.</param>
    /// <param name="request">The updated data fields.</param>
    /// <returns>The updated user object.</returns>
    /// <response code="200">The update was successful.</response>
    /// <response code="404">The specified user was not found.</response>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
    {
        // Apply updates through the service layer
        var user = await _userService.UpdateUserAsync(id, request);
        return user == null ? NotFound(new { message = "User not found." }) : Ok(user);
    }

    /// <summary>
    /// Permanently removes a user account from the system.
    /// Access Restricted: Admin Only.
    /// </summary>
    /// <param name="id">The unique ID of the user to delete.</param>
    /// <returns>A 204 No Content response if successful.</returns>
    /// <response code="204">Deleted successfully.</response>
    /// <response code="404">The user was not found.</response>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        // Attempt deletion via the service
        var deleted = await _userService.DeleteUserAsync(id);
        return deleted ? NoContent() : NotFound(new { message = "User not found." });
    }
}
