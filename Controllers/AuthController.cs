using JobPortal.API.DTOs.Auth;
using JobPortal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers;

/// <summary>
/// Handles user identity: register, login, and profile retrieval.
/// Route: /api/auth
/// </summary>
public class AuthController : BaseApiController
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // ── POST /api/auth/register ───────────────────────────────────────────
    /// <summary>Create a new JobSeeker or Employer account.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        // FluentValidation has already run before we get here.
        // If it failed, a 400 was returned automatically.
        var result = await _authService.RegisterAsync(request);
        return Created(result, "Account created successfully.");
    }

    // ── POST /api/auth/login ──────────────────────────────────────────────
    /// <summary>Authenticate and receive a JWT token.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var result = await _authService.LoginAsync(request);
        return Success(result, "Login successful.");
    }

    // ── GET /api/auth/me ──────────────────────────────────────────────────
    /// <summary>Get the currently authenticated user's profile.</summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetCurrentUserId();
        var result = await _authService.GetProfileAsync(userId);
        return Success(result);
    }
}
