using JobPortal.API.DTOs.Companies;

namespace JobPortal.API.Services.Interfaces;

public interface ICompanyService
{
    Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto dto, int employerUserId);
    Task<CompanyDto> UpdateCompanyAsync(UpdateCompanyDto dto, int employerUserId);
    Task<CompanyDto> GetMyCompanyAsync(int employerUserId);
    Task<CompanyDto> GetByIdAsync(int companyId);
}
