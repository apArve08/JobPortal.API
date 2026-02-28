using JobPortal.API.DTOs.Jobs;
using JobPortal.API.Helpers;

namespace JobPortal.API.Services.Interfaces;

public interface IJobService
{
    // Public
    Task<PagedResult<JobListItemDto>> GetJobsAsync(JobFilterParams filters);
    Task<JobDto> GetJobByIdAsync(int jobId, int? viewerUserId, string? ipAddress);

    // Employer
    Task<JobDto> CreateJobAsync(CreateJobDto dto, int employerUserId);
    Task<JobDto> UpdateJobAsync(int jobId, UpdateJobDto dto, int employerUserId);
    Task DeleteJobAsync(int jobId, int employerUserId);
}
