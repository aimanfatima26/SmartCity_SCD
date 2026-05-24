using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCity.API.DTOs;
using SmartCity.API.Services;

namespace SmartCity.API.Controllers;

/// <summary>
/// Provides analytics and KPI data for the frontend dashboard.
/// Data is formatted to be consumed directly by Chart.js.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    /// <summary>
    /// Initializes a new instance of the <see cref="DashboardController"/> class.
    /// </summary>
    /// <param name="dashboardService">The service that calculates and provides dashboard analytics.</param>
    public DashboardController(IDashboardService dashboardService)
        => _dashboardService = dashboardService;

    /// <summary>
    /// Retrieves a comprehensive dashboard dataset for administrative or user overviews.
    /// </summary>
    /// <returns>
    /// A <see cref="DashboardDto"/> containing:
    /// - Summary KPIs (Total issues, resolved percentage, high-priority counts).
    /// - Top 5 geographic areas by issue severity.
    /// - 7-day issue reporting trend (formatted for Chart.js line charts).
    /// - Issue type breakdown (formatted for pie/doughnut charts).
    /// </returns>
    /// <response code="200">Returns the full dashboard data payload.</response>
    [HttpGet]
    [ProducesResponseType(typeof(DashboardDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDashboard()
    {
        // Fetch processed analytics data from the dashboard service
        var data = await _dashboardService.GetDashboardDataAsync();
        
        // Return 200 OK with the analytics results
        return Ok(data);
    }
}
