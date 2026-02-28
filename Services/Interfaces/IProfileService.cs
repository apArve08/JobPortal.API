using JobPortal.API.DTOs.Profile;

namespace JobPortal.API.Services.Interfaces;

public interface IProfileService
{
    /// <summary>Get the current seeker's own profile (404 if not yet created).</summary>
    Task<ProfileDto> GetMyProfileAsync(int userId);

    /// <summary>Create or update the current seeker's profile (full upsert).</summary>
    Task<ProfileDto> UpsertProfileAsync(int userId, UpsertProfileDto dto);

    /// <summary>Public profile view — any authenticated user can call this.</summary>
    Task<ProfileDto> GetProfileAsync(int userId);
}
