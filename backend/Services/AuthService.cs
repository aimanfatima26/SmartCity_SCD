using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SmartCity.API.Data;
using SmartCity.API.DTOs;
using SmartCity.API.Models;

namespace SmartCity.API.Services;

/// <summary>
/// Handles core security logic, including user credential verification, 
/// password hashing, and secure JWT token generation.
/// </summary>
public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;
    private readonly IConfiguration _config;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthService"/> class.
    /// </summary>
    /// <param name="db">Database context for user lookups.</param>
    /// <param name="mapper">Object mapper for DTO conversions.</param>
    /// <param name="config">Application configuration for JWT settings.</param>
    public AuthService(ApplicationDbContext db, IMapper mapper, IConfiguration config)
    {
        _db = db;
        _mapper = mapper;
        _config = config;
    }

    /// <summary>
    /// Authenticates a user based on email and password.
    /// </summary>
    /// <param name="request">The login request payload.</param>
    /// <returns>A signed JWT token response if valid; otherwise, null.</returns>
    public async Task<TokenResponse?> LoginAsync(LoginRequest request)
    {
        // Step 1: Find user by email (case-insensitive) and ensure the account is active
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower() && u.IsActive);

        if (user == null) return null;

        // Step 2: Verify the provided plain-text password against the stored BCrypt hash
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)) return null;

        // Step 3: Audit log the login by updating the last login timestamp
        user.LastLogin = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        // Step 4: Issue the secure token
        return GenerateToken(user);
    }

    /// <summary>
    /// Creates a new citizen user account after verifying email uniqueness.
    /// </summary>
    /// <param name="request">The signup details.</param>
    /// <returns>A <see cref="UserDto"/> of the created user; null if email already exists.</returns>
    public async Task<UserDto?> SignupAsync(SignupRequest request)
    {
        // Step 1: Prevent duplicate account creation for the same email
        var exists = await _db.Users.AnyAsync(u => u.Email.ToLower() == request.Email.ToLower());
        if (exists) return null;

        // Step 2: Map the request to a database entity
        var user = _mapper.Map<ApplicationUser>(request);
        
        // Step 3: Securely hash the password before storage
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        
        // Step 4: Clean and set optional profile fields
        if (!string.IsNullOrWhiteSpace(request.Phone))   user.Phone   = request.Phone.Trim();
        if (!string.IsNullOrWhiteSpace(request.Address)) user.Address = request.Address.Trim();

        // Step 5: Persist to the database
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Return the final user profile
        return _mapper.Map<UserDto>(user);
    }

    // ── Private security helpers ──────────────────────────────────────────────────────

    /// <summary>
    /// Constructs a JWT token with identity claims (ID, Name, Email, Role) 
    /// and signs it using the configured secret key.
    /// </summary>
    /// <param name="user">The user entity to issue the token for.</param>
    /// <returns>A complete <see cref="TokenResponse"/>.</returns>
    private TokenResponse GenerateToken(ApplicationUser user)
    {
        // Fetch JWT configuration from appsettings.json
        var jwtKey   = _config["Jwt:Key"]!;
        var issuer   = _config["Jwt:Issuer"]!;
        var audience = _config["Jwt:Audience"]!;
        var expiryHours = int.TryParse(_config["Jwt:ExpiryHours"], out var h) ? h : 8;

        // Setup security key and signing credentials
        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Define user identity claims for the token payload
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name,           user.FullName),
            new Claim(ClaimTypes.Email,          user.Email),
            new Claim(ClaimTypes.Role,           user.Role),
        };

        var expiry = DateTime.UtcNow.AddHours(expiryHours);
        
        // Create the token descriptor
        var token  = new JwtSecurityToken(
            issuer:             issuer,
            audience:           audience,
            claims:             claims,
            notBefore:          DateTime.UtcNow,
            expires:            expiry,
            signingCredentials: creds
        );

        // Serialize and return the response
        return new TokenResponse(
            Token:     new JwtSecurityTokenHandler().WriteToken(token),
            UserId:    user.Id.ToString(),
            FullName:  user.FullName,
            Email:     user.Email,
            Role:      user.Role,
            ExpiresAt: expiry
        );
    }
}
