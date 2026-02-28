using AutoMapper;
using JobPortal.API.DTOs.Applications;
using JobPortal.API.Models;
using JobPortal.API.Repositories.Interfaces;
using JobPortal.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.API.Services;

public class SavedJobService : ISavedJobService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public SavedJobService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<SavedJobDto> SaveJobAsync(int jobId, int userId)
    {
        // Job must exist
        var jobExists = await _uow.Jobs.ExistsAsync(j => j.Id == jobId);
        if (!jobExists)
            throw new KeyNotFoundException("Job not found.");

        // Prevent duplicate save — give a friendly message before DB constraint fires
        var alreadySaved = await _uow.SavedJobs.ExistsAsync(
            s => s.JobId == jobId && s.UserId == userId);

        if (alreadySaved)
            throw new InvalidOperationException("You have already saved this job.");

        var savedJob = new SavedJob
        {
            JobId  = jobId,
            UserId = userId
        };

        await _uow.SavedJobs.AddAsync(savedJob);
        await _uow.SaveAsync();

        // Reload with navigation properties for the DTO
        var loaded = await _uow.SavedJobs.Query()
            .Include(s => s.Job)
                .ThenInclude(j => j.Company)
            .FirstOrDefaultAsync(s => s.Id == savedJob.Id)
            ?? throw new Exception("Failed to load saved job.");

        return _mapper.Map<SavedJobDto>(loaded);
    }

    public async Task UnsaveJobAsync(int jobId, int userId)
    {
        var savedJob = await _uow.SavedJobs.FirstOrDefaultAsync(
            s => s.JobId == jobId && s.UserId == userId)
            ?? throw new KeyNotFoundException("Saved job not found.");

        _uow.SavedJobs.Remove(savedJob);
        await _uow.SaveAsync();
    }

    public async Task<IEnumerable<SavedJobDto>> GetSavedJobsAsync(int userId)
    {
        var savedJobs = await _uow.SavedJobs.Query()
            .Include(s => s.Job)
                .ThenInclude(j => j.Company)
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        return _mapper.Map<IEnumerable<SavedJobDto>>(savedJobs);
    }

    public async Task<bool> IsJobSavedAsync(int jobId, int userId)
        => await _uow.SavedJobs.ExistsAsync(s => s.JobId == jobId && s.UserId == userId);
}
