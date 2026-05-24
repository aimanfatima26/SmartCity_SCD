using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartCity.API.Data;
using SmartCity.API.DTOs;

namespace SmartCity.API.Services;

/// <summary>
/// Implements the logic for managing system-wide configuration parameters.
/// These settings control application behavior like priority thresholds and email alerts.
/// </summary>
public class SettingService : ISettingService
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingService"/> class.
    /// </summary>
    /// <param name="db">The database context for settings storage.</param>
    /// <param name="mapper">The mapper for DTO conversions.</param>
    public SettingService(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    /// <summary>
    /// Retrieves a complete alphabetical list of all system settings.
    /// </summary>
    /// <returns>A collection of settings.</returns>
    public async Task<IEnumerable<SettingDto>> GetAllSettingsAsync()
    {
        // Fetch all settings sorted by their key for consistent display
        var settings = await _db.Settings.OrderBy(s => s.Key).ToListAsync();
        return _mapper.Map<IEnumerable<SettingDto>>(settings);
    }

    /// <summary>
    /// Retrieves the current value and metadata of a specific setting key.
    /// </summary>
    /// <param name="key">The unique key name (e.g., 'SystemName').</param>
    /// <returns>The setting details or null if missing.</returns>
    public async Task<SettingDto?> GetSettingByKeyAsync(string key)
    {
        // Perform a precise lookup on the unique Key index
        var setting = await _db.Settings
            .FirstOrDefaultAsync(s => s.Key == key);
        return setting == null ? null : _mapper.Map<SettingDto>(setting);
    }

    /// <summary>
    /// Updates the value of a specific setting and refreshes the 'Last Updated' timestamp.
    /// </summary>
    /// <param name="key">The key of the setting to modify.</param>
    /// <param name="request">The request object containing the new value.</param>
    /// <returns>The updated setting record.</returns>
    public async Task<SettingDto?> UpdateSettingAsync(string key, UpdateSettingRequest request)
    {
        // Step 1: Verify the setting exists before attempting update
        var setting = await _db.Settings.FirstOrDefaultAsync(s => s.Key == key);
        if (setting == null) return null;

        // Step 2: Apply the new value and track the change time
        setting.Value     = request.Value;
        setting.UpdatedAt = DateTime.UtcNow;

        // Step 3: Persist changes
        await _db.SaveChangesAsync();
        return _mapper.Map<SettingDto>(setting);
    }
}
