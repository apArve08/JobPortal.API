using JobPortal.API.DTOs.Profile;
using JobPortal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers;

/// <summary>
/// Route: /api/profile
/// Manages job-seeker profile (live résumé).
/// </summary>
[Route("api/profile")]
public class ProfileController : BaseApiController
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    // ── GET /api/profile  (seeker — own profile) ──────────────────────────
    [HttpGet]
    [Authorize(Roles = "JobSeeker")]
    public async Task<IActionResult> GetMyProfile()
    {
        var result = await _profileService.GetMyProfileAsync(GetCurrentUserId());
        return Success(result);
    }

    // ── PUT /api/profile  (seeker — upsert) ───────────────────────────────
    [HttpPut]
    [Authorize(Roles = "JobSeeker")]
    public async Task<IActionResult> UpsertProfile([FromBody] UpsertProfileDto dto)
    {
        var result = await _profileService.UpsertProfileAsync(GetCurrentUserId(), dto);
        return Success(result, "Profile saved successfully.");
    }

    // ── GET /api/profile/{userId}  (any authenticated user — e.g. employer) ─
    [HttpGet("{userId:int}")]
    [Authorize]
    public async Task<IActionResult> GetProfile(int userId)
    {
        var result = await _profileService.GetProfileAsync(userId);
        return Success(result);
    }
}
