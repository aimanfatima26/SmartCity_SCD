using Microsoft.EntityFrameworkCore;
using SmartCity.API.Data;
using SmartCity.API.DTOs;

namespace SmartCity.API.Services;

/// <summary>
/// Provides business logic for computing real-time analytics and Key Performance Indicators (KPIs).
/// It aggregates data from the Issues table to build a comprehensive dashboard state.
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Initializes a new instance of the <see cref="DashboardService"/> class.
    /// </summary>
    /// <param name="db">The database context used to fetch raw issue data.</param>
    public DashboardService(ApplicationDbContext db) => _db = db;

    /// <summary>
    /// Aggregates all issue records into a single dashboard view model.
    /// </summary>
    /// <returns>A populated <see cref="DashboardDto"/>.</returns>
    public async Task<DashboardDto> GetDashboardDataAsync()
    {
        // Fetch all issues from the database into memory for aggregation
        var all = await _db.Issues.ToListAsync();

        // ── KPI Summary Calculations ─────────────────────────────────────────
        int total      = all.Count;
        int resolved   = all.Count(i => i.Status   == "Resolved");
        int highPri    = all.Count(i => i.Priority == "High" && i.Status != "Resolved");
        int pending    = all.Count(i => i.Status    == "Pending");
        int inProgress = all.Count(i => i.Status    == "In Progress");

        // Calculate resolution percentage, rounding to one decimal place
        double resolvedPct = total == 0 ? 0 : Math.Round(resolved * 100.0 / total, 1);

        // ── Top Areas by Severity ────────────────────────────────────────────
        // Groups issues by geographic area and counts both total and critical issues
        var topAreas = all
            .GroupBy(i => i.Area)
            .Select(g => new AreaSeverityDto(
                g.Key,
                g.Count(),
                g.Count(i => i.Priority == "High")))
            .OrderByDescending(a => a.IssueCount)
            .Take(5)
            .ToList();

        // ── 7-Day Trend Analysis ─────────────────────────────────────────────
        // Generates a list of the last 7 days and counts reports per day for the line chart
        var today  = DateTime.UtcNow.Date;
        var trend  = Enumerable.Range(0, 7)
            .Select(offset => today.AddDays(-6 + offset))
            .Select(day => new TrendPointDto(
                day.ToString("MMM dd"),
                all.Count(i => i.DateReported.Date == day)))
            .ToList();

        // ── Problem Type Breakdown ───────────────────────────────────────────
        // Groups issues by their category (e.g., Infrastructure, Emergency) for the pie chart
        var breakdown = all
            .GroupBy(i => i.Type)
            .Select(g => new TypeBreakdownDto(g.Key, g.Count()))
            .OrderByDescending(t => t.Count)
            .ToList();

        // Assemble the final summary object
        var summary = new DashboardSummaryDto(
            total, resolved, resolvedPct, highPri, pending, inProgress);

        // Return the combined dashboard package
        return new DashboardDto(summary, topAreas, trend, breakdown);
    }
}
