namespace JobPortal.API.DTOs.Profile;

/// <summary>
/// Public view of a job seeker's profile — combines User + JobSeekerProfile fields.
/// Returned to both the seeker (own profile) and employers (applicant view).
/// </summary>
public class ProfileDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? ProfilePictureUrl { get; set; }
    public string? PhoneNumber { get; set; }

    // From JobSeekerProfile
    public string? Headline { get; set; }
    public string? Summary { get; set; }
    public string? Location { get; set; }
    public string? Skills { get; set; }
    public int? YearsOfExperience { get; set; }

    public string? LinkedInUrl  { get; set; }
    public string? GitHubUrl    { get; set; }
    public string? PortfolioUrl { get; set; }

    public bool    HasResume      { get; set; }
    public string? ResumeFileName { get; set; }

    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Payload for creating or updating a job seeker's profile (upsert).
/// All fields are optional — only provided fields are meaningful to the client.
/// </summary>
public class UpsertProfileDto
{
    public string? Headline          { get; set; }
    public string? Summary           { get; set; }
    public string? Location          { get; set; }
    public string? Skills            { get; set; }
    public int?    YearsOfExperience { get; set; }
    public string? LinkedInUrl       { get; set; }
    public string? GitHubUrl         { get; set; }
    public string? PortfolioUrl      { get; set; }

    // Updates the User.PhoneNumber field (not on JobSeekerProfile)
    public string? PhoneNumber { get; set; }

    // Set after uploading a résumé via POST /api/uploads/resume
    public string? ResumeFileName { get; set; }
}
