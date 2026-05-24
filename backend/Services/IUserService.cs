using SmartCity.API.DTOs;

namespace SmartCity.API.Services;

/// <summary>
/// Defines the contract for administrative user management services.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Retrieves a complete list of all users registered in the system.
    /// </summary>
    /// <returns>A collection of <see cref="UserDto"/> objects.</returns>
    Task<IEnumerable<UserDto>> GetAllUsersAsync();

    /// <summary>
    /// Finds a specific user by their unique identifier.
    /// </summary>
    /// <param name="id">The GUID of the user.</param>
    /// <returns>The <see cref="UserDto"/> if found; otherwise, null.</returns>
    Task<UserDto?> GetUserByIdAsync(Guid id);

    /// <summary>
    /// Manually creates a new user account (Admin use case).
    /// </summary>
    /// <param name="request">The data for the new user account.</param>
    /// <returns>The created <see cref="UserDto"/>; or null if the email is taken.</returns>
    Task<UserDto?> CreateUserAsync(CreateUserRequest request);

    /// <summary>
    /// Updates an existing user's profile or account status.
    /// </summary>
    /// <param name="id">The ID of the user to update.</param>
    /// <param name="request">The updated data fields.</param>
    /// <returns>The updated <see cref="UserDto"/>; or null if the user doesn't exist.</returns>
    Task<UserDto?> UpdateUserAsync(Guid id, UpdateUserRequest request);

    /// <summary>
    /// Permanently removes a user account from the system.
    /// </summary>
    /// <param name="id">The unique ID of the user to delete.</param>
    /// <returns>True if deleted; false if not found.</returns>
    Task<bool> DeleteUserAsync(Guid id);
}
