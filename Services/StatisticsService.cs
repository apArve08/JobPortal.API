using JobPortal.API.Data;
using JobPortal.API.DTOs.Statistics;
using JobPortal.API.Models.Enums;
using JobPortal.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.API.Services;

/// <summary>
/// All queries here go directly to ApplicationDbContext (not through UnitOfWork)
/// because they are complex analytical queries that join multiple tables and
/// use GroupBy/aggregations — scenarios where the generic repository's
/// IQueryable passthrough would result in verbose, hard-to-read service code.
///
/// PERFORMANCE STRATEGY:
///   • Each dashboard is assembled from 3-5 focused SQL queries rather than
///     one monster join — this is easier for MySQL's query optimiser.
///   • We project into anonymous types / DTOs immediately (.Select()) so EF
///     only fetches the columns we actually need, not full entity graphs.
///   • ToListAsync() is called once per query — no lazy loading, no N+1.
/// </summary>
public class StatisticsService : IStatisticsService
{
    private readonly ApplicationDbContext _db;

    public StatisticsService(ApplicationDbContext db)
    {
        _db = db;
    }

    // ═════════════════════════════════════════════════════════════════════
    // EMPLOYER DASHBOARD
    // ═════════════════════════════════════════════════════════════════════
    public async Task<EmployerDashboardDto> GetEmployerDashboardAsync(int employerUserId)
    {
        var now = DateTime.UtcNow;
        var sevenDaysAgo  = now.AddDays(-7);
        var thirtyDaysAgo = now.AddDays(-30);

        // ── 1. Get all job IDs that belong to this employer ────────────────
        // We do this first so every subsequent query can use a simple
        // .Where(x => jobIds.Contains(x.JobId)) — a single IN clause in SQL.
        var jobIds = await _db.Jobs
            .Where(j => j.CreatedBy == employerUserId)
            .Select(j => j.Id)
            .ToListAsync();

        if (jobIds.Count == 0)
        {
            return new EmployerDashboardDto
            {
                Overview = new EmployerOverviewDto(),
                JobStats = [],
                ApplicationsOverTime = [],
                ApplicationsByStatus = []
            };
        }

        // ── 2. Per-job stats (single query with GroupBy) ───────────────────
        // Generates SQL like:
        //   SELECT j.Id, j.Title, j.Status, j.CreatedAt,
        //          COUNT(DISTINCT a.Id), COUNT(DISTINCT v.Id), COUNT(DISTINCT s.Id)
        //   FROM Jobs j
        //   LEFT JOIN Applications a ON a.JobId = j.Id
        //   LEFT JOIN JobViews    v ON v.JobId = j.Id
        //   LEFT JOIN SavedJobs   s ON s.JobId = j.Id
        //   WHERE j.CreatedBy = @employerUserId
        //   GROUP BY j.Id
        var jobStats = await _db.Jobs
            .Where(j => jobIds.Contains(j.Id))
            .Select(j => new JobStatsDto
            {
                JobId             = j.Id,
                Title             = j.Title,
                Status            = j.Status.ToString(),
                CreatedAt         = j.CreatedAt,
                TotalApplications = j.Applications.Count,
                TotalViews        = j.JobViews.Count,
                TotalSaves        = j.SavedJobs.Count,
                NewApplications   = j.Applications
                                     .Count(a => a.AppliedAt >= sevenDaysAgo)
            })
            .OrderByDescending(j => j.TotalApplications)
            .ToListAsync();

        // ── 3. Overview totals (derived from jobStats — no extra DB round-trip) ──
        var activeJobCount = await _db.Jobs
            .CountAsync(j => jobIds.Contains(j.Id) && j.Status == JobStatus.Active);

        var newAppsThisWeek = await _db.Applications
            .CountAsync(a => jobIds.Contains(a.JobId) && a.AppliedAt >= sevenDaysAgo);

        var overview = new EmployerOverviewDto
        {
            TotalJobs              = jobStats.Count,
            ActiveJobs             = activeJobCount,
            TotalApplications      = jobStats.Sum(j => j.TotalApplications),
            TotalViews             = jobStats.Sum(j => j.TotalViews),
            TotalSaves             = jobStats.Sum(j => j.TotalSaves),
            NewApplicationsThisWeek = newAppsThisWeek
        };

        // ── 4. Applications over time — last 30 days, grouped by day ──────
        // MySQL DATE() truncates a DATETIME to just the date part.
        // EF Core translates DateOnly via .Date property.
        var rawDailyCounts = await _db.Applications
            .Where(a => jobIds.Contains(a.JobId) && a.AppliedAt >= thirtyDaysAgo)
            .GroupBy(a => a.AppliedAt.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .OrderBy(x => x.Date)
            .ToListAsync();

        // Fill gaps so the chart has a point for every day (zeros for quiet days)
        var applicationsOverTime = Enumerable
            .Range(0, 30)
            .Select(i => thirtyDaysAgo.AddDays(i).Date)
            .Select(date => new DailyCountDto
            {
                Date  = DateOnly.FromDateTime(date),
                Count = rawDailyCounts.FirstOrDefault(r => r.Date == date)?.Count ?? 0
            })
            .ToList();

        // ── 5. Applications grouped by status ─────────────────────────────
        var applicationsByStatus = await _db.Applications
            .Where(a => jobIds.Contains(a.JobId))
            .GroupBy(a => a.Status)
            .Select(g => new StatusCountDto
            {
                Status = g.Key.ToString(),
                Count  = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToListAsync();

        return new EmployerDashboardDto
        {
            Overview             = overview,
            JobStats             = jobStats,
            MostPopularJob       = jobStats.MaxBy(j => j.TotalApplications),
            ApplicationsOverTime = applicationsOverTime,
            ApplicationsByStatus = applicationsByStatus
        };
    }

    // ═════════════════════════════════════════════════════════════════════
    // JOBSEEKER DASHBOARD
    // ═════════════════════════════════════════════════════════════════════
    public async Task<JobSeekerDashboardDto> GetJobSeekerDashboardAsync(int seekerUserId)
    {
        // ── 1. Status breakdown (single GroupBy query) ────────────────────
        var statusCounts = await _db.Applications
            .Where(a => a.UserId == seekerUserId)
            .GroupBy(a => a.Status)
            .Select(g => new StatusCountDto
            {
                Status = g.Key.ToString(),
                Count  = g.Count()
            })
            .ToListAsync();

        // ── 2. Overview counters (derived from statusCounts — no extra query) ──
        int GetCount(ApplicationStatus s)
            => statusCounts.FirstOrDefault(x => x.Status == s.ToString())?.Count ?? 0;

        var totalApplications = statusCounts
            .Where(x => x.Status != ApplicationStatus.Withdrawn.ToString())
            .Sum(x => x.Count);

        var savedJobsCount = await _db.SavedJobs
            .CountAsync(s => s.UserId == seekerUserId);

        // ── 3. 5 most recent applications for the activity feed ───────────
        var recentApplications = await _db.Applications
            .Where(a => a.UserId == seekerUserId)
            .OrderByDescending(a => a.AppliedAt)
            .Take(5)
            .Select(a => new RecentApplicationDto
            {
                ApplicationId  = a.Id,
                JobTitle       = a.Job.Title,
                CompanyName    = a.Job.Company.Name,
                CompanyLogoUrl = a.Job.Company.LogoUrl,
                Status         = a.Status.ToString(),
                AppliedAt      = a.AppliedAt
            })
            .ToListAsync();

        return new JobSeekerDashboardDto
        {
            TotalApplications    = totalApplications,
            SavedJobs            = savedJobsCount,
            PendingApplications  = GetCount(ApplicationStatus.Submitted)
                                 + GetCount(ApplicationStatus.Reviewed),
            InterviewsScheduled  = GetCount(ApplicationStatus.Interview),
            Offers               = GetCount(ApplicationStatus.Offered),
            ApplicationsByStatus = statusCounts
                .Where(x => x.Status != ApplicationStatus.Withdrawn.ToString())
                .OrderByDescending(x => x.Count),
            RecentApplications   = recentApplications
        };
    }
}
