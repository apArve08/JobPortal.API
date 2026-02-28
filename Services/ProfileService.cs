using AutoMapper;
using JobPortal.API.DTOs.Profile;
using JobPortal.API.Models;
using JobPortal.API.Repositories.Interfaces;
using JobPortal.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.API.Services;

public class ProfileService : IProfileService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ProfileService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    // ── Get own profile ───────────────────────────────────────────────────
    public async Task<ProfileDto> GetMyProfileAsync(int userId)
    {
        var user = await LoadUserWithProfile(userId)
            ?? throw new KeyNotFoundException("User not found.");
        return BuildDto(user);
    }

    // ── Create or update profile ──────────────────────────────────────────
    public async Task<ProfileDto> UpsertProfileAsync(int userId, UpsertProfileDto dto)
    {
        var user = await LoadUserWithProfile(userId)
            ?? throw new KeyNotFoundException("User not found.");

        if (user.JobSeekerProfile == null)
        {
            // First time — create a new profile
            var newProfile = _mapper.Map<JobSeekerProfile>(dto);
            newProfile.UserId = userId;
            await _uow.JobSeekerProfiles.AddAsync(newProfile);
            user.JobSeekerProfile = newProfile; // keep in-memory ref in sync
        }
        else
        {
            // Already exists — overwrite all editable fields
            _mapper.Map(dto, user.JobSeekerProfile);
            _uow.JobSeekerProfiles.Update(user.JobSeekerProfile);
        }

        // PhoneNumber lives on User, not on JobSeekerProfile
        if (dto.PhoneNumber != null)
        {
            user.PhoneNumber = dto.PhoneNumber;
            _uow.Users.Update(user);
        }

        await _uow.SaveAsync();
        return BuildDto(user);
    }

    // ── Public profile view ───────────────────────────────────────────────
    public async Task<ProfileDto> GetProfileAsync(int userId)
    {
        var user = await LoadUserWithProfile(userId, activeOnly: true)
            ?? throw new KeyNotFoundException("Profile not found.");
        return BuildDto(user);
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private Task<User?> LoadUserWithProfile(int userId, bool activeOnly = false)
    {
        var q = _uow.Users.Query().Include(u => u.JobSeekerProfile);
        return activeOnly
            ? q.FirstOrDefaultAsync(u => u.Id == userId && u.IsActive)
            : q.FirstOrDefaultAsync(u => u.Id == userId);
    }

    private static ProfileDto BuildDto(User user)
    {
        var dto = new ProfileDto
        {
            UserId            = user.Id,
            FullName          = user.FullName,
            Email             = user.Email,
            ProfilePictureUrl = user.ProfilePictureUrl,
            PhoneNumber       = user.PhoneNumber,
        };

        if (user.JobSeekerProfile is { } p)
        {
            dto.Headline          = p.Headline;
            dto.Summary           = p.Summary;
            dto.Location          = p.Location;
            dto.Skills            = p.Skills;
            dto.YearsOfExperience = p.YearsOfExperience;
            dto.LinkedInUrl       = p.LinkedInUrl;
            dto.GitHubUrl         = p.GitHubUrl;
            dto.PortfolioUrl      = p.PortfolioUrl;
            dto.ResumeFileName    = p.ResumeFileName;
            dto.HasResume         = p.ResumeFileName != null;
            dto.UpdatedAt         = p.UpdatedAt == default ? null : p.UpdatedAt;
        }

        return dto;
    }
}
