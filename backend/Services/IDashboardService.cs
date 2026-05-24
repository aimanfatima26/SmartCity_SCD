using SmartCity.API.DTOs;

namespace SmartCity.API.Services;

/// <summary>
/// Defines the contract for providing analytical dashboard data.
/// </summary>
public interface IDashboardService
{
    /// <summary>
    /// Calculates and compiles comprehensive statistics for the system dashboard.
    /// </summary>
    /// <returns>A <see cref="DashboardDto"/> containing KPIs, trends, and breakdowns.</returns>
    Task<DashboardDto> GetDashboardDataAsync();
}
