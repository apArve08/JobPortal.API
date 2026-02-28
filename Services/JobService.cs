using AutoMapper;
using JobPortal.API.DTOs.Jobs;
using JobPortal.API.Helpers;
using JobPortal.API.Models;
using JobPortal.API.Models.Enums;
using JobPortal.API.Repositories.Interfaces;
using JobPortal.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.API.Services;

public class JobService : IJobService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public JobService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    // ── GET /jobs  (public, paginated, filtered) ──────────────────────────
    public async Task<PagedResult<JobListItemDto>> GetJobsAsync(JobFilterParams filters)
    {
        var query = _uow.Jobs.Query()
            .Include(j => j.Company)
            .Where(j => j.Status == JobStatus.Active);

        // ── Search (title OR company name OR tags) ─────────────────────
        if (!string.IsNullOrWhiteSpace(filters.Search))
        {
            var term = filters.Search.ToLower();
            query = query.Where(j =>
                j.Title.ToLower().Contains(term) ||
                j.Company.Name.ToLower().Contains(term) ||
                (j.Tags != null && j.Tags.ToLower().Contains(term)));
        }

        // ── Filters ────────────────────────────────────────────────────
        if (filters.JobType.HasValue)
            query = query.Where(j => j.JobType == filters.JobType.Value);

        if (filters.ExperienceLevel.HasValue)
            query = query.Where(j => j.ExperienceLevel == filters.ExperienceLevel.Value);

        if (!string.IsNullOrWhiteSpace(filters.Location))
            query = query.Where(j => j.Location.ToLower().Contains(filters.Location.ToLower()));

        if (filters.MinSalary.HasValue)
            query = query.Where(j => j.SalaryMin >= filters.MinSalary.Value);

        if (filters.MaxSalary.HasValue)
            query = query.Where(j => j.SalaryMax <= filters.MaxSalary.Value);

        if (filters.CompanyId.HasValue)
            query = query.Where(j => j.CompanyId == filters.CompanyId.Value);

        // ── Sorting ────────────────────────────────────────────────────
        query = (filters.SortBy?.ToLower(), filters.SortDesc) switch
        {
            ("salary",  false) => query.OrderBy(j => j.SalaryMin),
            ("salary",  true)  => query.OrderByDescending(j => j.SalaryMin),
            ("title",   false) => query.OrderBy(j => j.Title),
            ("title",   true)  => query.OrderByDescending(j => j.Title),
            _                  => query.OrderByDescending(j => j.CreatedAt) // default: newest first
        };

        // ── Pagination ─────────────────────────────────────────────────
        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((filters.Page - 1) * filters.PageSize)
            .Take(filters.PageSize)
            .ToListAsync();

        var dtos = _mapper.Map<List<JobListItemDto>>(items);
        return PagedResult<JobListItemDto>.Create(dtos, totalCount, filters.Page, filters.PageSize);
    }

    // ── GET /jobs/{id}  (public, records a view) ──────────────────────────
    public async Task<JobDto> GetJobByIdAsync(int jobId, int? viewerUserId, string? ipAddress)
    {
        var job = await _uow.Jobs.Query()
            .Include(j => j.Company)
            .Include(j => j.JobViews)
            .Include(j => j.Applications)
            .Include(j => j.SavedJobs)
            .FirstOrDefaultAsync(j => j.Id == jobId && j.Status == JobStatus.Active)
            ?? throw new KeyNotFoundException("Job not found.");

        // Record this page view asynchronously
        await RecordViewAsync(jobId, viewerUserId, ipAddress);

        return _mapper.Map<JobDto>(job);
    }

    // ── POST /jobs  (Employer only) ───────────────────────────────────────
    public async Task<JobDto> CreateJobAsync(CreateJobDto dto, int employerUserId)
    {
        // Employer must have a registered company before posting
        var company = await _uow.Companies.FirstOrDefaultAsync(c => c.OwnerId == employerUserId)
            ?? throw new InvalidOperationException(
                "You must create a Company profile before posting jobs.");

        var job = _mapper.Map<Job>(dto);
        job.CompanyId = company.Id;
        job.CreatedBy = employerUserId;
        job.Status = JobStatus.Active; // New jobs go live immediately (employer can pause later)

        await _uow.Jobs.AddAsync(job);
        await _uow.SaveAsync();

        // Reload with Company navigation for the response DTO
        return await GetJobDtoWithRelationsAsync(job.Id);
    }

    // ── PUT /jobs/{id}  (owner Employer only) ─────────────────────────────
    public async Task<JobDto> UpdateJobAsync(int jobId, UpdateJobDto dto, int employerUserId)
    {
        var job = await _uow.Jobs.FirstOrDefaultAsync(j => j.Id == jobId)
            ?? throw new KeyNotFoundException("Job not found.");

        // Only the employer who created the job can edit it
        if (job.CreatedBy != employerUserId)
            throw new UnauthorizedAccessException("You do not have permission to edit this job.");

        _mapper.Map(dto, job); // Maps updated fields onto existing entity
        _uow.Jobs.Update(job);
        await _uow.SaveAsync();

        return await GetJobDtoWithRelationsAsync(job.Id);
    }

    // ── DELETE /jobs/{id}  (owner Employer only) ──────────────────────────
    public async Task DeleteJobAsync(int jobId, int employerUserId)
    {
        var job = await _uow.Jobs.FirstOrDefaultAsync(j => j.Id == jobId)
            ?? throw new KeyNotFoundException("Job not found.");

        if (job.CreatedBy != employerUserId)
            throw new UnauthorizedAccessException("You do not have permission to delete this job.");

        _uow.Jobs.Remove(job);
        await _uow.SaveAsync();
    }

    // ── Private helpers ───────────────────────────────────────────────────

    private async Task RecordViewAsync(int jobId, int? userId, string? ipAddress)
    {
        var view = new JobView
        {
            JobId = jobId,
            UserId = userId,
            IpAddress = ipAddress,
            ViewedAt = DateTime.UtcNow
        };
        await _uow.JobViews.AddAsync(view);
        await _uow.SaveAsync();
    }

    private async Task<JobDto> GetJobDtoWithRelationsAsync(int jobId)
    {
        var job = await _uow.Jobs.Query()
            .Include(j => j.Company)
            .Include(j => j.JobViews)
            .Include(j => j.Applications)
            .Include(j => j.SavedJobs)
            .FirstOrDefaultAsync(j => j.Id == jobId)
            ?? throw new KeyNotFoundException("Job not found.");

        return _mapper.Map<JobDto>(job);
    }
}
