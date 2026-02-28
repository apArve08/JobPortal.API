using AutoMapper;
using JobPortal.API.DTOs.Applications;
using JobPortal.API.Models;

namespace JobPortal.API.Mappings;

public class SavedJobMappings : Profile
{
    public SavedJobMappings()
    {
        CreateMap<SavedJob, SavedJobDto>()
            .ForMember(dest => dest.SavedAt,      opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.JobId,         opt => opt.MapFrom(src => src.Job.Id))
            .ForMember(dest => dest.JobTitle,      opt => opt.MapFrom(src => src.Job.Title))
            .ForMember(dest => dest.CompanyName,   opt => opt.MapFrom(src => src.Job.Company.Name))
            .ForMember(dest => dest.CompanyLogoUrl,opt => opt.MapFrom(src => src.Job.Company.LogoUrl))
            .ForMember(dest => dest.Location,      opt => opt.MapFrom(src => src.Job.Location))
            .ForMember(dest => dest.JobType,       opt => opt.MapFrom(src => src.Job.JobType))
            .ForMember(dest => dest.SalaryMin,     opt => opt.MapFrom(src => src.Job.SalaryMin))
            .ForMember(dest => dest.SalaryMax,     opt => opt.MapFrom(src => src.Job.SalaryMax))
            .ForMember(dest => dest.JobStatus,     opt => opt.MapFrom(src => src.Job.Status));
    }
}
