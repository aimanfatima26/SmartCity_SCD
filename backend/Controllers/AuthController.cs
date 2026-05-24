using Microsoft.AspNetCore.Mvc;
using SmartCity.API.DTOs;
using SmartCity.API.Services;

namespace SmartCity.API.Controllers;

/// <summary>
/// Handles user authentication, including login and account registration (sign-up).
/// This controller provides endpoints for citizens and admins to access the system.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthController"/> class.
    /// </summary>
    /// <param name="authService">The authentication service for logic processing.</param>
    /// <param name="logger">The logger for tracking authentication events.</param>
    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Authenticates a user based on email and password and provides a JWT token.
    /// </summary>
    /// <param name="request">The login request containing email and password.</param>
    /// <returns>A JWT token and user profile information if successful; otherwise, an Unauthorized response.</returns>
    /// <response code="200">Authentication successful. Returns JWT token and basic user info.</response>
    /// <response code="401">Invalid credentials provided by the user.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        // Call the service to validate credentials and generate token
        var result = await _authService.LoginAsync(request);
        
        // If credentials are invalid, return 401 Unauthorized
        if (result == null)
            return Unauthorized(new { message = "Invalid email or password." });

        // Log the successful login event for audit tracking
        _logger.LogInformation("User {Email} logged in at {Time}", request.Email, DateTime.UtcNow);
        
        // Return 200 OK with the token result
        return Ok(result);
    }

    /// <summary>
    /// Registers a new user account in the system (Citizen role by default).
    /// </summary>
    /// <param name="request">The registration data including name, email, and password.</param>
    /// <returns>The created user data if successful; otherwise, a Conflict response if the email exists.</returns>
    /// <response code="201">The account was created successfully.</response>
    /// <response code="409">The provided email address is already registered in the system.</response>
    [HttpPost("signup")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Signup([FromBody] SignupRequest request)
    {
        // Attempt to create the user account via the service
        var result = await _authService.SignupAsync(request);
        
        // If the service returns null, it means the email is already in use
        if (result == null)
            return Conflict(new { message = $"Email '{request.Email}' is already registered." });

        // Return 201 Created with the user object, pointing to the login action as a reference
        return CreatedAtAction(nameof(Login), result);
    }
}
