using JobPortal.API.DTOs.Auth;
using JobPortal.API.Models;

namespace JobPortal.API.Mappings;

public partial class MappingProfile
{
    partial void ApplyAuthMappings()
    {
        // RegisterRequestDto → User
        // We map only the safe fields; PasswordHash is set manually in the service
        CreateMap<RegisterRequestDto, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt,    opt => opt.Ignore())
            .ForMember(dest => dest.IsActive,     opt => opt.Ignore());

        // User → UserDto (never expose PasswordHash to the client)
        CreateMap<User, UserDto>();
    }
}
