using JobPortal.API.Models.Enums;

namespace JobPortal.API.DTOs.Jobs;

/// <summary>Full job detail — returned by GET /jobs/{id}</summary>
public class JobDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public JobType JobType { get; set; }
    public ExperienceLevel ExperienceLevel { get; set; }
    public JobStatus Status { get; set; }
    public string? Tags { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }

    // Company summary nested in the response so the frontend doesn't need a second call
    public JobCompanyDto Company { get; set; } = null!;

    // Stats shown on the detail page
    public int TotalViews { get; set; }
    public int TotalApplications { get; set; }
    public int TotalSaves { get; set; }
}

public class JobCompanyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? Location { get; set; }
    public string? Industry { get; set; }
    public string? Website { get; set; }
}
