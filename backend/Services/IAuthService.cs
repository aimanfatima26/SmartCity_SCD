using SmartCity.API.DTOs;

namespace SmartCity.API.Services;

/// <summary>
/// Defines the contract for authentication and user registration services.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Validates user credentials and generates a JWT token if successful.
    /// </summary>
    /// <param name="request">The login credentials (email and password).</param>
    /// <returns>A <see cref="TokenResponse"/> containing the JWT; or null if authentication fails.</returns>
    Task<TokenResponse?> LoginAsync(LoginRequest request);

    /// <summary>
    /// Registers a new citizen user in the system.
    /// </summary>
    /// <param name="request">The signup data including name, email, and password.</param>
    /// <returns>A <see cref="UserDto"/> representing the new user; or null if the email is already taken.</returns>
    Task<UserDto?> SignupAsync(SignupRequest request);
}
