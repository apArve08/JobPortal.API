using AutoMapper;
using JobPortal.API.DTOs.Applications;
using JobPortal.API.Models;
using JobPortal.API.Models.Enums;
using JobPortal.API.Repositories.Interfaces;
using JobPortal.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.API.Services;

public class ApplicationService : IApplicationService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ApplicationService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    // ── POST /api/applications  (JobSeeker applies) ───────────────────────
    public async Task<ApplicationDto> ApplyAsync(CreateApplicationDto dto, int seekerUserId)
    {
        // 1. Job must exist and be active
        var job = await _uow.Jobs.Query()
            .Include(j => j.Company)
            .FirstOrDefaultAsync(j => j.Id == dto.JobId && j.Status == JobStatus.Active)
            ?? throw new KeyNotFoundException("Job not found or is no longer accepting applications.");

        // 2. Prevent duplicate application — DB unique constraint is the final guard,
        //    but checking here gives a friendlier error message than a DB exception.
        var alreadyApplied = await _uow.Applications.ExistsAsync(
            a => a.JobId == dto.JobId && a.UserId == seekerUserId);

        if (alreadyApplied)
            throw new InvalidOperationException("You have already applied for this job.");

        // 3. JobSeekers cannot apply to their own company's jobs
        //    (edge case: an employer who also has a seeker account)
        if (job.Company.OwnerId == seekerUserId)
            throw new InvalidOperationException("You cannot apply to your own company's jobs.");

        // 4. Create and save
        var application = new Application
        {
            JobId     = dto.JobId,
            UserId    = seekerUserId,
            ResumePath  = dto.ResumePath,
            CoverLetter = dto.CoverLetter,
            Status    = ApplicationStatus.Submitted,
            AppliedAt = DateTime.UtcNow
        };

        await _uow.Applications.AddAsync(application);
        await _uow.SaveAsync();

        return await LoadApplicationDtoAsync(application.Id);
    }

    // ── GET /api/applications/mine  (JobSeeker) ───────────────────────────
    public async Task<IEnumerable<ApplicationDto>> GetMyApplicationsAsync(int seekerUserId)
    {
        var applications = await _uow.Applications.Query()
            .Include(a => a.Job)
                .ThenInclude(j => j.Company)
            .Include(a => a.User)
            .Where(a => a.UserId == seekerUserId)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();

        return _mapper.Map<IEnumerable<ApplicationDto>>(applications);
    }

    // ── DELETE /api/applications/{id}/withdraw  (JobSeeker) ───────────────
    public async Task WithdrawAsync(int applicationId, int seekerUserId)
    {
        var application = await _uow.Applications.FirstOrDefaultAsync(
            a => a.Id == applicationId && a.UserId == seekerUserId)
            ?? throw new KeyNotFoundException("Application not found.");

        // Can only withdraw if not already processed past shortlisting
        if (application.Status is ApplicationStatus.Offered or ApplicationStatus.Rejected)
            throw new InvalidOperationException(
                "This application has already been finalised and cannot be withdrawn.");

        application.Status = ApplicationStatus.Withdrawn;
        _uow.Applications.Update(application);
        await _uow.SaveAsync();
    }

    // ── GET /api/applications/job/{jobId}  (Employer) ─────────────────────
    public async Task<IEnumerable<ApplicationDto>> GetApplicantsForJobAsync(int jobId, int employerUserId)
    {
        // Verify the employer owns this job
        var job = await _uow.Jobs.FirstOrDefaultAsync(
            j => j.Id == jobId && j.CreatedBy == employerUserId)
            ?? throw new KeyNotFoundException("Job not found or you are not the owner.");

        var applications = await _uow.Applications.Query()
            .Include(a => a.Job)
                .ThenInclude(j => j.Company)
            .Include(a => a.User)
            .Where(a => a.JobId == jobId)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();

        return _mapper.Map<IEnumerable<ApplicationDto>>(applications);
    }

    // ── PATCH /api/applications/{id}/status  (Employer) ───────────────────
    public async Task<ApplicationDto> UpdateStatusAsync(
        int applicationId, UpdateApplicationStatusDto dto, int employerUserId)
    {
        var application = await _uow.Applications.Query()
            .Include(a => a.Job)
            .FirstOrDefaultAsync(a => a.Id == applicationId)
            ?? throw new KeyNotFoundException("Application not found.");

        // Only the employer who owns the job can change status
        if (application.Job.CreatedBy != employerUserId)
            throw new UnauthorizedAccessException("You do not have permission to update this application.");

        // Prevent changing status of a withdrawn application
        if (application.Status == ApplicationStatus.Withdrawn)
            throw new InvalidOperationException("Cannot update a withdrawn application.");

        application.Status = dto.Status;

        if (!string.IsNullOrWhiteSpace(dto.EmployerNote))
            application.EmployerNote = dto.EmployerNote;

        _uow.Applications.Update(application);
        await _uow.SaveAsync();

        return await LoadApplicationDtoAsync(applicationId);
    }

    // ── Private helper ────────────────────────────────────────────────────
    private async Task<ApplicationDto> LoadApplicationDtoAsync(int applicationId)
    {
        var application = await _uow.Applications.Query()
            .Include(a => a.Job)
                .ThenInclude(j => j.Company)
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == applicationId)
            ?? throw new KeyNotFoundException("Application not found.");

        return _mapper.Map<ApplicationDto>(application);
    }
}
