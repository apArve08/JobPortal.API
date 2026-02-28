namespace JobPortal.API.DTOs.Applications;

public class CreateApplicationDto
{
    public int JobId { get; set; }

    // Path or cloud key to the uploaded resume file.
    // File upload itself is handled by a separate /api/uploads endpoint
    // (added in a future step) — this endpoint receives the path after upload.
    public string ResumePath { get; set; } = string.Empty;

    public string? CoverLetter { get; set; }
}
