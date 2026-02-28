using AutoMapper;
using JobPortal.API.DTOs.Jobs;
using JobPortal.API.Models;

namespace JobPortal.API.Mappings;

public class JobMappings : Profile
{
    public JobMappings()
    {
        // CreateJobDto → Job
        CreateMap<CreateJobDto, Job>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Status,    opt => opt.Ignore()) // Service sets Status = Draft
            .ForMember(dest => dest.CompanyId, opt => opt.Ignore()) // Service sets from employer profile
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore()); // Service sets from JWT claim

        // UpdateJobDto → Job
        CreateMap<UpdateJobDto, Job>()
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CompanyId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore());

        // Job → JobDto (full detail with nested company)
        CreateMap<Job, JobDto>()
            .ForMember(dest => dest.Company,          opt => opt.MapFrom(src => src.Company))
            .ForMember(dest => dest.TotalViews,       opt => opt.MapFrom(src => src.JobViews.Count))
            .ForMember(dest => dest.TotalApplications,opt => opt.MapFrom(src => src.Applications.Count))
            .ForMember(dest => dest.TotalSaves,       opt => opt.MapFrom(src => src.SavedJobs.Count));

        // Company → JobCompanyDto
        CreateMap<Company, JobCompanyDto>();

        // Job → JobListItemDto (lightweight, for paginated list)
        CreateMap<Job, JobListItemDto>()
            .ForMember(dest => dest.CompanyName,    opt => opt.MapFrom(src => src.Company.Name))
            .ForMember(dest => dest.CompanyLogoUrl, opt => opt.MapFrom(src => src.Company.LogoUrl));
    }
}
