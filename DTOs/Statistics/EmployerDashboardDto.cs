namespace JobPortal.API.DTOs.Statistics;

/// <summary>
/// Top-level response for GET /api/statistics/employer/dashboard
/// Everything the Employer dashboard page needs in a single request.
/// </summary>
public class EmployerDashboardDto
{
    /// <summary>Totals across ALL of the employer's jobs.</summary>
    public EmployerOverviewDto Overview { get; set; } = null!;

    /// <summary>Per-job breakdown shown in the "My Jobs" table.</summary>
    public IEnumerable<JobStatsDto> JobStats { get; set; } = [];

    /// <summary>Most applied-to job — shown as a highlight card.</summary>
    public JobStatsDto? MostPopularJob { get; set; }

    /// <summary>Daily application counts for the last 30 days — drives the chart.</summary>
    public IEnumerable<DailyCountDto> ApplicationsOverTime { get; set; } = [];

    /// <summary>Breakdown of all applications by their current status.</summary>
    public IEnumerable<StatusCountDto> ApplicationsByStatus { get; set; } = [];
}

public class EmployerOverviewDto
{
    public int TotalJobs { get; set; }
    public int ActiveJobs { get; set; }
    public int TotalApplications { get; set; }
    public int TotalViews { get; set; }
    public int TotalSaves { get; set; }

    /// <summary>Applications received in the last 7 days.</summary>
    public int NewApplicationsThisWeek { get; set; }
}

public class JobStatsDto
{
    public int JobId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int TotalApplications { get; set; }
    public int TotalViews { get; set; }
    public int TotalSaves { get; set; }

    /// <summary>New applications since the last 7 days.</summary>
    public int NewApplications { get; set; }
}

/// <summary>One point on a "applications over time" line chart.</summary>
public class DailyCountDto
{
    public DateOnly Date { get; set; }
    public int Count { get; set; }
}

/// <summary>One slice of a "applications by status" pie/bar chart.</summary>
public class StatusCountDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}
