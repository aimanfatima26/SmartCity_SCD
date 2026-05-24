using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCity.API.DTOs;
using SmartCity.API.Services;

namespace SmartCity.API.Controllers;

/// <summary>
/// Manages system-level configuration settings. 
/// Access is restricted to users with the 'Admin' role.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
[Produces("application/json")]
public class SettingsController : ControllerBase
{
    private readonly ISettingService _settingService;

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsController"/> class.
    /// </summary>
    /// <param name="settingService">The service for managing system configuration records.</param>
    public SettingsController(ISettingService settingService)
        => _settingService = settingService;

    /// <summary>
    /// Retrieves a complete list of all global system settings.
    /// </summary>
    /// <returns>A collection of <see cref="SettingDto"/> objects.</returns>
    /// <response code="200">The settings list was retrieved successfully.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SettingDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSettings()
    {
        // Retrieve all configuration key-value pairs from the database
        var settings = await _settingService.GetAllSettingsAsync();
        return Ok(settings);
    }

    /// <summary>
    /// Retrieves a specific system setting by its unique key name.
    /// </summary>
    /// <param name="key">The case-sensitive key of the setting (e.g., 'SystemName').</param>
    /// <returns>The <see cref="SettingDto"/> if found; otherwise, a 404 response.</returns>
    /// <response code="200">The setting was found and returned.</response>
    /// <response code="404">No setting exists with the provided key.</response>
    [HttpGet("{key}")]
    [ProducesResponseType(typeof(SettingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSetting(string key)
    {
        // Fetch the specific setting record via the service layer
        var setting = await _settingService.GetSettingByKeyAsync(key);
        
        // Handle the case where the key doesn't exist
        return setting == null
            ? NotFound(new { message = $"Setting '{key}' not found." })
            : Ok(setting);
    }

    /// <summary>
    /// Updates the value of an existing system setting.
    /// </summary>
    /// <param name="key">The unique key name of the setting to update.</param>
    /// <param name="request">The new value and optional description for the setting.</param>
    /// <returns>A JSON object containing a success message and the updated setting state.</returns>
    /// <response code="200">The setting was updated successfully.</response>
    /// <response code="404">The specified setting key does not exist.</response>
    [HttpPut("{key}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSetting(string key, [FromBody] UpdateSettingRequest request)
    {
        // Attempt the update through the service layer
        var setting = await _settingService.UpdateSettingAsync(key, request);
        
        // If the service returns null, the key was invalid
        if (setting == null)
            return NotFound(new { message = $"Setting '{key}' not found." });

        // Return a verbose success response including the new state
        return Ok(new
        {
            message = $"Setting '{key}' updated successfully.",
            setting
        });
    }
}
