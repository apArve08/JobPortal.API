using JobPortal.API.Models.Enums;

namespace JobPortal.API.Models;

/// <summary>
/// Represents any authenticated user in the system.
/// A user can be an Admin, Employer, or JobSeeker — determined by the Role field.
/// We use a single Users table (single-table inheritance) rather than separate tables
/// per role, because roles share the same identity fields and switching roles later
/// becomes much easier.
/// </summary>
public class User
{
    public int Id { get; set; }

    // Unique across the system — used as the login identifier
    public string Email { get; set; } = string.Empty;

    // BCrypt hash — never store plain-text passwords
    public string PasswordHash { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    // Allows employers to optionally upload a profile picture
    public string? ProfilePictureUrl { get; set; }

    // Stored as string for flexible phone formats (+1-555-0100, etc.)
    public string? PhoneNumber { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Soft-delete: keeps history intact; just hides the user from queries
    public bool IsActive { get; set; } = true;

    // ── Navigation properties ──────────────────────────────────────────────
    // A user who is an Employer owns one Company (1-to-1 logical relationship)
    public Company? OwnedCompany { get; set; }

    // A JobSeeker can have one extended profile (live résumé)
    public JobSeekerProfile? JobSeekerProfile { get; set; }

    // A JobSeeker can submit many Applications
    public ICollection<Application> Applications { get; set; } = new List<Application>();

    // A JobSeeker can save many Jobs
    public ICollection<SavedJob> SavedJobs { get; set; } = new List<SavedJob>();

    // Tracks every job detail page this user opened
    public ICollection<JobView> JobViews { get; set; } = new List<JobView>();
}
