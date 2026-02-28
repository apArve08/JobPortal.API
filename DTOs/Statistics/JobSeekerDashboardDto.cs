namespace JobPortal.API.DTOs.Statistics;

/// <summary>
/// Summary for GET /api/statistics/seeker/dashboard
/// Powers the JobSeeker's personal dashboard overview cards.
/// </summary>
public class JobSeekerDashboardDto
{
    public int TotalApplications { get; set; }
    public int SavedJobs { get; set; }
    public int PendingApplications { get; set; }   // Submitted + Reviewed
    public int InterviewsScheduled { get; set; }   // Status == Interview
    public int Offers { get; set; }                // Status == Offered

    /// <summary>Application pipeline — drives a status funnel chart.</summary>
    public IEnumerable<StatusCountDto> ApplicationsByStatus { get; set; } = [];

    /// <summary>The 5 most recent applications for the activity feed.</summary>
    public IEnumerable<RecentApplicationDto> RecentApplications { get; set; } = [];
}

public class RecentApplicationDto
{
    public int ApplicationId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string? CompanyLogoUrl { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime AppliedAt { get; set; }
}
