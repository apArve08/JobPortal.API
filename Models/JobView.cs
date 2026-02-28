namespace JobPortal.API.Models;

/// <summary>
/// Records every time a job detail page is loaded — the analytics heartbeat.
/// UserId is nullable to capture anonymous / guest traffic as well as
/// authenticated views.  This is intentional: guest view counts are valuable
/// for employers to understand organic reach.
///
/// We do NOT enforce a unique constraint here because:
///   • The same user can legitimately view a job multiple times on different days.
///   • For "unique view" counts we aggregate in the statistics query instead.
///
/// The IpAddress and UserAgent fields are included now (nullable) so that the
/// future Admin moderation panel can detect bot traffic without requiring a
/// schema migration.
/// </summary>
public class JobView
{
    public int Id { get; set; }

    public DateTime ViewedAt { get; set; } = DateTime.UtcNow;

    // Nullable IP — we may not always capture it (depends on privacy settings)
    public string? IpAddress { get; set; }

    // Useful for bot detection later
    public string? UserAgent { get; set; }

    // ── Foreign keys ──────────────────────────────────────────────────────
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;

    // Nullable — a guest (unauthenticated) user has no UserId
    public int? UserId { get; set; }
    public User? User { get; set; }
}
