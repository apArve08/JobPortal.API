using AutoMapper;

namespace JobPortal.API.Mappings;

/// <summary>
/// Central AutoMapper profile.
/// Individual module mappings (AuthMappings, JobMappings, etc.) are defined
/// in their own partial-class files in this same folder so this file
/// stays clean.  AutoMapper picks up all Profile subclasses automatically
/// via AddAutoMapper(Assembly).
///
/// Mappings are added in Steps 3-6 alongside each module's DTOs.
/// </summary>
public partial class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Auth mappings → See Mappings/AuthMappings.cs (added in Step 3)
        // Job mappings  → See Mappings/JobMappings.cs  (added in Step 4)
        // App mappings  → See Mappings/AppMappings.cs  (added in Step 5)
        ApplyAuthMappings();
    }

    // Partial methods allow us to split configuration into separate files
    // without scattering multiple Profile subclasses across the project.
    partial void ApplyAuthMappings();
}
