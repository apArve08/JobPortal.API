using JobPortal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers;

/// <summary>
/// Route: /api/statistics
/// Provides dashboard analytics data.
/// Each role gets their own endpoint — keeps response shapes clean and
/// avoids returning irrelevant data to the wrong role.
/// </summary>
[Authorize]
public class StatisticsController : BaseApiController
{
    private readonly IStatisticsService _statisticsService;

    public StatisticsController(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    // ── GET /api/statistics/employer/dashboard  (Employer only) ──────────
    [HttpGet("employer/dashboard")]
    [Authorize(Roles = "Employer")]
    public async Task<IActionResult> GetEmployerDashboard()
    {
        var result = await _statisticsService.GetEmployerDashboardAsync(GetCurrentUserId());
        return Success(result);
    }

    // ── GET /api/statistics/seeker/dashboard  (JobSeeker only) ───────────
    [HttpGet("seeker/dashboard")]
    [Authorize(Roles = "JobSeeker")]
    public async Task<IActionResult> GetSeekerDashboard()
    {
        var result = await _statisticsService.GetJobSeekerDashboardAsync(GetCurrentUserId());
        return Success(result);
    }
}
