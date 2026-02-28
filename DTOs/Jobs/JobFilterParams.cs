using JobPortal.API.Helpers;
using JobPortal.API.Models.Enums;

namespace JobPortal.API.DTOs.Jobs;

/// <summary>
/// Extends base pagination with job-specific filters.
/// GET /jobs?search=developer&jobType=Remote&experienceLevel=Mid&location=NYC&page=1&pageSize=10
/// </summary>
public class JobFilterParams : PaginationParams
{
    public JobType? JobType { get; set; }
    public ExperienceLevel? ExperienceLevel { get; set; }
    public string? Location { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    /// <summary>Filter by company — used by the public company profile page.</summary>
    public int? CompanyId { get; set; }
}
