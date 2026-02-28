using JobPortal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers;

/// <summary>
/// Route: /api/saved-jobs
/// JobSeeker bookmarks — all endpoints require authentication.
/// </summary>
[Authorize(Roles = "JobSeeker")]
[Route("api/saved-jobs")]   // explicit — [controller] token would produce "SavedJobs" not "saved-jobs"
public class SavedJobsController : BaseApiController
{
    private readonly ISavedJobService _savedJobService;

    public SavedJobsController(ISavedJobService savedJobService)
    {
        _savedJobService = savedJobService;
    }

    // ── GET /api/saved-jobs  ──────────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> GetSavedJobs()
    {
        var result = await _savedJobService.GetSavedJobsAsync(GetCurrentUserId());
        return Success(result);
    }

    // ── POST /api/saved-jobs/{jobId}  ─────────────────────────────────────
    [HttpPost("{jobId:int}")]
    public async Task<IActionResult> SaveJob(int jobId)
    {
        var result = await _savedJobService.SaveJobAsync(jobId, GetCurrentUserId());
        return Created(result, "Job saved successfully.");
    }

    // ── DELETE /api/saved-jobs/{jobId}  ───────────────────────────────────
    [HttpDelete("{jobId:int}")]
    public async Task<IActionResult> UnsaveJob(int jobId)
    {
        await _savedJobService.UnsaveJobAsync(jobId, GetCurrentUserId());
        return Success("Job removed from saved list.");
    }

    // ── GET /api/saved-jobs/{jobId}/check  ───────────────────────────────
    /// <summary>Frontend uses this to show a filled vs outlined bookmark icon.</summary>
    [HttpGet("{jobId:int}/check")]
    public async Task<IActionResult> CheckSaved(int jobId)
    {
        var isSaved = await _savedJobService.IsJobSavedAsync(jobId, GetCurrentUserId());
        return Success(new { isSaved });
    }
}
