using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers;

// Swashbuckle requires IFormFile to be wrapped in a model class
public class ResumeUploadRequest
{
    public IFormFile File { get; set; } = null!;
}

/// <summary>
/// Route: /api/uploads
/// Handles file uploads (résumés) and serves stored files.
/// </summary>
[Route("api/uploads")]
public class UploadsController : BaseApiController
{
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<UploadsController> _logger;

    // Allowed MIME types for résumé uploads
    private static readonly HashSet<string> AllowedExtensions = [".pdf", ".doc", ".docx"];
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public UploadsController(IWebHostEnvironment env, ILogger<UploadsController> logger)
    {
        _env = env;
        _logger = logger;
    }

    // ── POST /api/uploads/resume  (JobSeeker only) ────────────────────────
    /// <summary>
    /// Upload a résumé file (PDF / DOC / DOCX, max 5 MB).
    /// Returns { fileName } which is passed back when submitting an application
    /// or saved to the seeker's profile.
    /// </summary>
    [HttpPost("resume")]
    [Authorize(Roles = "JobSeeker")]
    [RequestSizeLimit(6 * 1024 * 1024)] // slightly above MaxFileSizeBytes for overhead
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadResume([FromForm] ResumeUploadRequest request)
    {
        var file = request.File;
        if (file == null || file.Length == 0)
            return Fail("No file received.");

        if (file.Length > MaxFileSizeBytes)
            return Fail("File must be under 5 MB.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            return Fail("Only PDF, DOC, and DOCX files are accepted.");

        // Build a unique, non-guessable file name
        var userId   = GetCurrentUserId();
        var fileName = $"{userId}_{Guid.NewGuid():N}{ext}";

        var uploadsDir = Path.Combine(_env.ContentRootPath, "uploads", "resumes");
        Directory.CreateDirectory(uploadsDir);

        var filePath = Path.Combine(uploadsDir, fileName);
        await using var stream = System.IO.File.Create(filePath);
        await file.CopyToAsync(stream);

        _logger.LogInformation("Résumé uploaded: {FileName} by user {UserId}", fileName, userId);

        return Success(new { fileName }, "Résumé uploaded successfully.");
    }

    // ── GET /api/uploads/resume/{filename}  (public — no auth needed) ───────
    /// <summary>
    /// Stream a stored résumé file. No auth required because the filename
    /// already contains a GUID component that makes enumeration infeasible.
    /// This allows browsers to open PDFs directly in a new tab without
    /// needing to forward a Bearer token.
    /// </summary>
    [HttpGet("resume/{filename}")]
    [AllowAnonymous]
    public IActionResult GetResume(string filename)
    {
        // Strip directory components to prevent path traversal
        var safeName = Path.GetFileName(filename);
        if (string.IsNullOrWhiteSpace(safeName))
            return Fail("Invalid filename.", 400);

        var filePath = Path.Combine(_env.ContentRootPath, "uploads", "resumes", safeName);
        if (!System.IO.File.Exists(filePath))
            return NotFound("Résumé not found.");

        var ext = Path.GetExtension(safeName).ToLowerInvariant();
        var contentType = ext switch
        {
            ".pdf"  => "application/pdf",
            ".doc"  => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            _       => "application/octet-stream"
        };

        return PhysicalFile(filePath, contentType, safeName);
    }
}
