namespace JobPortal.API.Models;

/// <summary>
/// An Employer must create a Company before they can post Jobs.
/// One Employer owns exactly one Company (enforced by unique index on OwnerId).
/// Later, you could relax this to allow multiple owners per company (a join table).
/// </summary>
public class Company
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Website { get; set; }

    public string? LogoUrl { get; set; }

    // Industry tag used for AI recommendation engine later (e.g., "Technology")
    public string? Industry { get; set; }

    // Company size bucket used for filtering (e.g., "1-50", "51-200", "200+")
    public string? CompanySize { get; set; }

    public string? Location { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // ── Foreign key ───────────────────────────────────────────────────────
    // Links back to the User who registered as Employer
    public int OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    // ── Navigation ────────────────────────────────────────────────────────
    // One company can have many job postings
    public ICollection<Job> Jobs { get; set; } = new List<Job>();
}
