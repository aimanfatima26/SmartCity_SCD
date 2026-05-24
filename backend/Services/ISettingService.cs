using SmartCity.API.DTOs;

namespace SmartCity.API.Services;

/// <summary>
/// Defines the contract for managing global application settings and configuration.
/// </summary>
public interface ISettingService
{
    /// <summary>
    /// Retrieves all system configuration settings currently in the database.
    /// </summary>
    /// <returns>A collection of <see cref="SettingDto"/> objects.</returns>
    Task<IEnumerable<SettingDto>> GetAllSettingsAsync();

    /// <summary>
    /// Finds a specific configuration setting by its unique string key.
    /// </summary>
    /// <param name="key">The case-sensitive key name.</param>
    /// <returns>The <see cref="SettingDto"/> if found; otherwise, null.</returns>
    Task<SettingDto?> GetSettingByKeyAsync(string key);

    /// <summary>
    /// Updates the value of an existing system setting.
    /// </summary>
    /// <param name="key">The unique key name of the setting.</param>
    /// <param name="request">The new value to apply.</param>
    /// <returns>The updated <see cref="SettingDto"/>; or null if the key doesn't exist.</returns>
    Task<SettingDto?> UpdateSettingAsync(string key, UpdateSettingRequest request);
}
