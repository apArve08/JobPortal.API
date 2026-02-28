namespace JobPortal.API.Models;

/// <summary>
/// A bookmark — a JobSeeker saves a Job to review or apply later.
/// The composite unique index (JobId + UserId) ensures a seeker cannot
/// bookmark the same job twice.  This is a pure join/relationship table
/// with an extra timestamp column (CreatedAt), which is why it gets its
/// own entity class rather than being a many-to-many shadow table.
/// </summary>
public class SavedJob
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ── Foreign keys ──────────────────────────────────────────────────────
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
