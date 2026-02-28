using JobPortal.API.DTOs.Applications;

namespace JobPortal.API.Services.Interfaces;

public interface ISavedJobService
{
    Task<SavedJobDto> SaveJobAsync(int jobId, int userId);
    Task UnsaveJobAsync(int jobId, int userId);
    Task<IEnumerable<SavedJobDto>> GetSavedJobsAsync(int userId);
    Task<bool> IsJobSavedAsync(int jobId, int userId);
}
