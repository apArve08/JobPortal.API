using AutoMapper;
using JobPortal.API.DTOs.Companies;
using JobPortal.API.Models;
using JobPortal.API.Repositories.Interfaces;
using JobPortal.API.Services.Interfaces;

namespace JobPortal.API.Services;

public class CompanyService : ICompanyService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CompanyService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto dto, int employerUserId)
    {
        // One employer = one company
        var exists = await _uow.Companies.ExistsAsync(c => c.OwnerId == employerUserId);
        if (exists)
            throw new InvalidOperationException(
                "You already have a company profile. Use PUT /api/companies to update it.");

        var company = _mapper.Map<Company>(dto);
        company.OwnerId = employerUserId;

        await _uow.Companies.AddAsync(company);
        await _uow.SaveAsync();

        return _mapper.Map<CompanyDto>(company);
    }

    public async Task<CompanyDto> UpdateCompanyAsync(UpdateCompanyDto dto, int employerUserId)
    {
        var company = await _uow.Companies.FirstOrDefaultAsync(c => c.OwnerId == employerUserId)
            ?? throw new KeyNotFoundException(
                "Company profile not found. Create one first via POST /api/companies.");

        _mapper.Map(dto, company);
        _uow.Companies.Update(company);
        await _uow.SaveAsync();

        return _mapper.Map<CompanyDto>(company);
    }

    public async Task<CompanyDto> GetMyCompanyAsync(int employerUserId)
    {
        var company = await _uow.Companies.FirstOrDefaultAsync(c => c.OwnerId == employerUserId)
            ?? throw new KeyNotFoundException("Company profile not found.");

        return _mapper.Map<CompanyDto>(company);
    }

    public async Task<CompanyDto> GetByIdAsync(int companyId)
    {
        var company = await _uow.Companies.GetByIdAsync(companyId)
            ?? throw new KeyNotFoundException("Company not found.");

        return _mapper.Map<CompanyDto>(company);
    }
}
