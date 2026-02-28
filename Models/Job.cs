using JobPortal.API.Models.Enums;

namespace JobPortal.API.Models;

/// <summary>
/// Core listing entity.  An Employer posts a Job under their Company.
/// We store both SalaryMin/SalaryMax (nullable) so that employers may choose
/// to hide salary details — common in real portals.
/// Tags are stored as a comma-separated string here.  For production at scale
/// you would normalise into a JobTags join table, but this keeps Step 1 clean.
/// </summary>
public class Job
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    // Nullable so employers can post "Salary Negotiable" listings
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }

    public JobType JobType { get; set; }

    public ExperienceLevel ExperienceLevel { get; set; }

    public JobStatus Status { get; set; } = JobStatus.Draft;

    // Comma-separated skill tags, e.g. "C#,React,Docker"
    // Designed to later be extracted into a normalised Tags table for AI features
    public string? Tags { get; set; }

    // Optional — if null the job never expires
    public DateTime? ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // ── Foreign keys ──────────────────────────────────────────────────────
    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    // The specific User (Employer) who created this posting.
    // Stored separately from CompanyId so we can prevent other company members
    // from editing a posting they did not create.
    public int CreatedBy { get; set; }
    public User Creator { get; set; } = null!;

    // ── Navigation ────────────────────────────────────────────────────────
    public ICollection<Application> Applications { get; set; } = new List<Application>();
    public ICollection<SavedJob> SavedJobs { get; set; } = new List<SavedJob>();
    public ICollection<JobView> JobViews { get; set; } = new List<JobView>();
}
