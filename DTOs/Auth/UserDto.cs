using JobPortal.API.Models.Enums;

namespace JobPortal.API.DTOs.Auth;

/// <summary>
/// Safe public representation of a User.
/// We NEVER return the entity directly — that would expose PasswordHash.
/// </summary>
public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}
