using JobPortal.API.Models.Enums;

namespace JobPortal.API.DTOs.Jobs;

/// <summary>
/// Lightweight summary used in the paginated job list.
/// We deliberately exclude the full Description to keep the list response small —
/// the frontend loads the full JobDto only when the user clicks into a job.
/// </summary>
public class JobListItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public JobType JobType { get; set; }
    public ExperienceLevel ExperienceLevel { get; set; }
    public string? Tags { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? CompanyLogoUrl { get; set; }
}
