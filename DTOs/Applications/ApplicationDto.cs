using JobPortal.API.Models.Enums;

namespace JobPortal.API.DTOs.Applications;

/// <summary>Full application detail — used by both JobSeeker and Employer views.</summary>
public class ApplicationDto
{
    public int Id { get; set; }
    public string ResumePath { get; set; } = string.Empty;
    public string? CoverLetter { get; set; }
    public ApplicationStatus Status { get; set; }
    public string? EmployerNote { get; set; }
    public DateTime AppliedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Job summary — shown on the JobSeeker's "My Applications" page
    public ApplicationJobDto Job { get; set; } = null!;

    // Applicant summary — shown on the Employer's applicant list
    public ApplicationApplicantDto Applicant { get; set; } = null!;
}

public class ApplicationJobDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string? CompanyLogoUrl { get; set; }
    public string Location { get; set; } = string.Empty;
}

public class ApplicationApplicantDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? ProfilePictureUrl { get; set; }
}
