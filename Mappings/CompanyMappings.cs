using AutoMapper;
using JobPortal.API.DTOs.Companies;
using JobPortal.API.Models;

namespace JobPortal.API.Mappings;

public class CompanyMappings : Profile
{
    public CompanyMappings()
    {
        CreateMap<CreateCompanyDto, Company>()
            .ForMember(dest => dest.OwnerId,   opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.LogoUrl,   opt => opt.Ignore());

        CreateMap<UpdateCompanyDto, Company>()
            .ForMember(dest => dest.OwnerId,   opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

        CreateMap<Company, CompanyDto>();
    }
}
