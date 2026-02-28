namespace JobPortal.API.Models;

/// <summary>
/// Extended profile for JobSeeker users — acts as their live résumé.
/// One profile per JobSeeker (one-to-one with User).
/// </summary>
public class JobSeekerProfile
{
    public int Id { get; set; }

    // FK to User — cascade delete so profile is removed with the account
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    /// Professional headline shown under the name, e.g. "Frontend Developer | React"
    public string? Headline { get; set; }

    /// Career summary / about me section
    public string? Summary { get; set; }

    public string? Location { get; set; }

    /// Comma-separated skill tags: "C#, React, TypeScript, Docker"
    public string? Skills { get; set; }

    public int? YearsOfExperience { get; set; }

    // External profile links
    public string? LinkedInUrl  { get; set; }
    public string? GitHubUrl    { get; set; }
    public string? PortfolioUrl { get; set; }

    /// File name of the uploaded résumé (stored in uploads/resumes/).
    /// Null means no résumé uploaded yet.
    public string? ResumeFileName { get; set; }

    public DateTime UpdatedAt { get; set; }
}
