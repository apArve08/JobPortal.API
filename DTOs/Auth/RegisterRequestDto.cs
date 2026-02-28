using JobPortal.API.Models.Enums;

namespace JobPortal.API.DTOs.Auth;

/// <summary>
/// Data sent by the client when creating a new account.
/// Validation rules are defined in RegisterRequestValidator (same folder).
/// </summary>
public class RegisterRequestDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;

    // Client chooses role at registration: Employer or JobSeeker.
    // Admin accounts are created manually (never via public endpoint).
    public UserRole Role { get; set; } = UserRole.JobSeeker;
}
