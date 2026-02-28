using AutoMapper;
using JobPortal.API.DTOs.Applications;
using JobPortal.API.Models;

namespace JobPortal.API.Mappings;

public class ApplicationMappings : Profile
{
    public ApplicationMappings()
    {
        CreateMap<Application, ApplicationDto>()
            .ForMember(dest => dest.Job,       opt => opt.MapFrom(src => src.Job))
            .ForMember(dest => dest.Applicant, opt => opt.MapFrom(src => src.User));

        // Job → ApplicationJobDto (flattens the Company.Name)
        CreateMap<Job, ApplicationJobDto>()
            .ForMember(dest => dest.CompanyName,    opt => opt.MapFrom(src => src.Company.Name))
            .ForMember(dest => dest.CompanyLogoUrl, opt => opt.MapFrom(src => src.Company.LogoUrl));

        // User → ApplicationApplicantDto
        CreateMap<User, ApplicationApplicantDto>();
    }
}
