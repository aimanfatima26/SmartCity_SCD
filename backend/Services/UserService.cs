using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartCity.API.Data;
using SmartCity.API.DTOs;
using SmartCity.API.Models;

namespace SmartCity.API.Services;

/// <summary>
/// Implements administrative logic for managing user accounts.
/// This service handles the creation, retrieval, and updating of all system users.
/// </summary>
public class UserService : IUserService
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserService"/> class.
    /// </summary>
    /// <param name="db">The database context for user records.</param>
    /// <param name="mapper">The mapper for DTO transformations.</param>
    public UserService(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    /// <summary>
    /// Retrieves all users in the system, sorted by the most recently created.
    /// </summary>
    /// <returns>A list of users.</returns>
    public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
    {
        // Fetch all users and order them to see new registrations first
        var users = await _db.Users
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    /// <summary>
    /// Finds a single user by their primary key (ID).
    /// </summary>
    /// <param name="id">The user's GUID.</param>
    /// <returns>The user DTO or null.</returns>
    public async Task<UserDto?> GetUserByIdAsync(Guid id)
    {
        var user = await _db.Users.FindAsync(id);
        return user == null ? null : _mapper.Map<UserDto>(user);
    }

    /// <summary>
    /// Manually creates a new user, ensuring email uniqueness and secure password storage.
    /// </summary>
    /// <param name="request">The creation parameters.</param>
    /// <returns>The created user object.</returns>
    public async Task<UserDto?> CreateUserAsync(CreateUserRequest request)
    {
        // Step 1: Enforce email uniqueness at the service level
        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == request.Email.ToLower()))
            return null;

        // Step 2: Manually initialize the user entity with a hashed password
        var user = new ApplicationUser
        {
            FullName     = request.FullName,
            Email        = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role         = request.Role
        };

        // Step 3: Persist to database
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return _mapper.Map<UserDto>(user);
    }

    /// <summary>
    /// Updates an existing user's data using a partial-patch approach.
    /// </summary>
    /// <param name="id">The ID of the user to update.</param>
    /// <param name="request">The updated fields.</param>
    /// <returns>The updated user state.</returns>
    public async Task<UserDto?> UpdateUserAsync(Guid id, UpdateUserRequest request)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return null;

        // Step 1: Apply updates only for fields provided in the request
        if (request.FullName  != null) user.FullName  = request.FullName;
        if (request.Email     != null) user.Email     = request.Email;
        if (request.Role      != null) user.Role      = request.Role;
        if (request.IsActive  != null) user.IsActive  = request.IsActive.Value;
        if (request.Phone     != null) user.Phone     = request.Phone;
        if (request.Address   != null) user.Address   = request.Address;

        // Step 2: Save changes
        await _db.SaveChangesAsync();
        return _mapper.Map<UserDto>(user);
    }

    /// <summary>
    /// Deletes a user account from the system.
    /// </summary>
    /// <param name="id">The user's ID.</param>
    /// <returns>True if deletion was successful.</returns>
    public async Task<bool> DeleteUserAsync(Guid id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return false;

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
        return true;
    }
}
