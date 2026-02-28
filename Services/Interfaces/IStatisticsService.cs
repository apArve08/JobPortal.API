using JobPortal.API.DTOs.Statistics;

namespace JobPortal.API.Services.Interfaces;

public interface IStatisticsService
{
    Task<EmployerDashboardDto> GetEmployerDashboardAsync(int employerUserId);
    Task<JobSeekerDashboardDto> GetJobSeekerDashboardAsync(int seekerUserId);
}
