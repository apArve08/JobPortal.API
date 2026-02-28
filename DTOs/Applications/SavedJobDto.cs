using JobPortal.API.Models.Enums;

namespace JobPortal.API.DTOs.Applications;

public class SavedJobDto
{
    public int Id { get; set; }
    public DateTime SavedAt { get; set; }

    // Job summary — same shape as the list item for consistency
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string? CompanyLogoUrl { get; set; }
    public string Location { get; set; } = string.Empty;
    public JobType JobType { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public JobStatus JobStatus { get; set; }
}
