using AutoMapper;
using JobPortal.API.DTOs.Profile;
using JobPortal.API.Models;

namespace JobPortal.API.Mappings;

/// <summary>
/// AutoMapper mappings for JobSeekerProfile.
/// Discovered automatically via AddAutoMapper(Assembly) alongside MappingProfile.
/// </summary>
public class ProfileMappings : Profile
{
    public ProfileMappings()
    {
        // UpsertProfileDto → JobSeekerProfile (used for both create and update)
        // PhoneNumber in source has no matching property on JobSeekerProfile
        // — AutoMapper silently ignores unmapped source members.
        CreateMap<UpsertProfileDto, JobSeekerProfile>()
            .ForMember(d => d.Id,        o => o.Ignore())
            .ForMember(d => d.UserId,    o => o.Ignore())
            .ForMember(d => d.User,      o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore());
    }
}
