using JobPortal.API.DTOs.Jobs;
using JobPortal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers;

/// <summary>
/// Route: /api/jobs
/// Public:   GET /api/jobs, GET /api/jobs/{id}
/// Employer: POST, PUT, DELETE
/// </summary>
public class JobsController : BaseApiController
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    // ── GET /api/jobs  (public) ───────────────────────────────────────────
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetJobs([FromQuery] JobFilterParams filters)
    {
        var result = await _jobService.GetJobsAsync(filters);
        return Success(result);
    }

    // ── GET /api/jobs/{id}  (public, records a view) ─────────────────────
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetJob(int id)
    {
        // Pass the viewer's user ID (null for guests) and IP for analytics
        var userId = User.Identity?.IsAuthenticated == true ? GetCurrentUserId() : (int?)null;
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

        var result = await _jobService.GetJobByIdAsync(id, userId, ip);
        return Success(result);
    }

    // ── POST /api/jobs  (Employer only) ───────────────────────────────────
    [HttpPost]
    [Authorize(Roles = "Employer")]
    public async Task<IActionResult> CreateJob([FromBody] CreateJobDto dto)
    {
        var result = await _jobService.CreateJobAsync(dto, GetCurrentUserId());
        return Created(result, "Job posted successfully.");
    }

    // ── PUT /api/jobs/{id}  (Employer owner only) ─────────────────────────
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Employer")]
    public async Task<IActionResult> UpdateJob(int id, [FromBody] UpdateJobDto dto)
    {
        var result = await _jobService.UpdateJobAsync(id, dto, GetCurrentUserId());
        return Success(result, "Job updated successfully.");
    }

    // ── DELETE /api/jobs/{id}  (Employer owner only) ──────────────────────
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Employer")]
    public async Task<IActionResult> DeleteJob(int id)
    {
        await _jobService.DeleteJobAsync(id, GetCurrentUserId());
        return Success("Job deleted successfully.");
    }
}
