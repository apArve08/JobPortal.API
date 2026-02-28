using JobPortal.API.Models.Enums;

namespace JobPortal.API.DTOs.Applications;

/// <summary>
/// Employer uses this to move an application through the pipeline:
/// Submitted → Reviewed → Shortlisted → Interview → Offered | Rejected
/// </summary>
public class UpdateApplicationStatusDto
{
    public ApplicationStatus Status { get; set; }
    public string? EmployerNote { get; set; }
}
