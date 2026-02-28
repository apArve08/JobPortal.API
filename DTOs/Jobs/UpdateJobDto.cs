using JobPortal.API.Models.Enums;

namespace JobPortal.API.DTOs.Jobs;

public class UpdateJobDto
{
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
}
