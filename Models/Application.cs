using JobPortal.API.Models.Enums;

namespace JobPortal.API.Models;

/// <summary>
/// Records a JobSeeker applying for a specific Job.
/// The unique constraint (JobId + UserId) in the DB configuration prevents
/// a seeker from applying to the same job twice — enforced at the database
/// level, not just application level, for true data integrity.
///
/// ResumePath stores a relative file path or cloud storage key (e.g. S3 object key).
/// This design allows swapping local disk storage for S3/Azure Blob later with
/// no schema changes — only the upload logic changes.
/// </summary>
public class Application
{
    public int Id { get; set; }

    // Relative path or cloud storage key for the uploaded resume file
    public string ResumePath { get; set; } = string.Empty;

    public string? CoverLetter { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;

    // Optional employer note (e.g., "Strong candidate — schedule interview")
    public string? EmployerNote { get; set; }

    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // ── Foreign keys ──────────────────────────────────────────────────────
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
