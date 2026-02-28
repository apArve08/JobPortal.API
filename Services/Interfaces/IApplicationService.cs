using JobPortal.API.DTOs.Applications;

namespace JobPortal.API.Services.Interfaces;

public interface IApplicationService
{
    // JobSeeker
    Task<ApplicationDto> ApplyAsync(CreateApplicationDto dto, int seekerUserId);
    Task<IEnumerable<ApplicationDto>> GetMyApplicationsAsync(int seekerUserId);
    Task WithdrawAsync(int applicationId, int seekerUserId);

    // Employer
    Task<IEnumerable<ApplicationDto>> GetApplicantsForJobAsync(int jobId, int employerUserId);
    Task<ApplicationDto> UpdateStatusAsync(int applicationId, UpdateApplicationStatusDto dto, int employerUserId);
}
