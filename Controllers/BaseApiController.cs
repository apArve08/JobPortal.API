using JobPortal.API.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers;

/// <summary>
/// Every controller inherits this base class.
///
/// Why a base controller?
///   • Sets [ApiController] and route prefix once — not repeated per controller.
///   • Provides shortcut methods for returning the ApiResponse envelope:
///       return Success(dto, "Job created.");      → 200 OK
///       return Created(dto, "Job created.");      → 201 Created
///       return Fail("Not found.", 404);           → 404 Not Found
///   • Exposes GetCurrentUserId() so controllers don't repeat claim parsing.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    // ── Response helpers ──────────────────────────────────────────────────

    protected IActionResult Success<T>(T data, string message = "Operation successful.")
        => Ok(ApiResponse<T>.SuccessResult(data, message));

    protected IActionResult Success(string message = "Operation successful.")
        => Ok(ApiResponse.SuccessResult(message));

    protected IActionResult Created<T>(T data, string message = "Resource created.")
        => StatusCode(StatusCodes.Status201Created, ApiResponse<T>.SuccessResult(data, message));

    protected IActionResult Fail(string message, int statusCode = 400, IEnumerable<string>? errors = null)
        => StatusCode(statusCode, ApiResponse.FailureResult(message, errors));

    protected IActionResult NotFound(string message = "Resource not found.")
        => StatusCode(StatusCodes.Status404NotFound, ApiResponse.FailureResult(message));

    // ── Identity helpers ──────────────────────────────────────────────────

    /// <summary>Returns the authenticated user's ID from their JWT claims.</summary>
    protected int GetCurrentUserId()
        => User.GetUserId();
}
