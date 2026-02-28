using JobPortal.API.DTOs.Applications;
using JobPortal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers;

/// <summary>
/// Route: /api/applications
/// All endpoints require authentication.
/// </summary>
[Authorize]
public class ApplicationsController : BaseApiController
{
    private readonly IApplicationService _applicationService;

    public ApplicationsController(IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    // ── POST /api/applications  (JobSeeker) ───────────────────────────────
    [HttpPost]
    [Authorize(Roles = "JobSeeker")]
    public async Task<IActionResult> Apply([FromBody] CreateApplicationDto dto)
    {
        var result = await _applicationService.ApplyAsync(dto, GetCurrentUserId());
        return Created(result, "Application submitted successfully.");
    }

    // ── GET /api/applications/mine  (JobSeeker) ───────────────────────────
    [HttpGet("mine")]
    [Authorize(Roles = "JobSeeker")]
    public async Task<IActionResult> GetMyApplications()
    {
        var result = await _applicationService.GetMyApplicationsAsync(GetCurrentUserId());
        return Success(result);
    }

    // ── DELETE /api/applications/{id}/withdraw  (JobSeeker) ───────────────
    [HttpDelete("{id:int}/withdraw")]
    [Authorize(Roles = "JobSeeker")]
    public async Task<IActionResult> Withdraw(int id)
    {
        await _applicationService.WithdrawAsync(id, GetCurrentUserId());
        return Success("Application withdrawn successfully.");
    }

    // ── GET /api/applications/job/{jobId}  (Employer) ─────────────────────
    [HttpGet("job/{jobId:int}")]
    [Authorize(Roles = "Employer")]
    public async Task<IActionResult> GetApplicantsForJob(int jobId)
    {
        var result = await _applicationService.GetApplicantsForJobAsync(jobId, GetCurrentUserId());
        return Success(result);
    }

    // ── PATCH /api/applications/{id}/status  (Employer) ───────────────────
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Employer")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateApplicationStatusDto dto)
    {
        var result = await _applicationService.UpdateStatusAsync(id, dto, GetCurrentUserId());
        return Success(result, "Application status updated.");
    }
}
