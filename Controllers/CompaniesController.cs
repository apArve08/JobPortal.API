using JobPortal.API.DTOs.Companies;
using JobPortal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobPortal.API.Controllers;

/// <summary>
/// Route: /api/companies
/// Employers manage their own company profile here.
/// </summary>
public class CompaniesController : BaseApiController
{
    private readonly ICompanyService _companyService;

    public CompaniesController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    // ── GET /api/companies/{id}  (public) ─────────────────────────────────
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _companyService.GetByIdAsync(id);
        return Success(result);
    }

    // ── GET /api/companies/mine  (Employer only) ──────────────────────────
    [HttpGet("mine")]
    [Authorize(Roles = "Employer")]
    public async Task<IActionResult> GetMyCompany()
    {
        var result = await _companyService.GetMyCompanyAsync(GetCurrentUserId());
        return Success(result);
    }

    // ── POST /api/companies  (Employer only, once per account) ────────────
    [HttpPost]
    [Authorize(Roles = "Employer")]
    public async Task<IActionResult> Create([FromBody] CreateCompanyDto dto)
    {
        var result = await _companyService.CreateCompanyAsync(dto, GetCurrentUserId());
        return Created(result, "Company profile created successfully.");
    }

    // ── PUT /api/companies  (Employer only, updates their own company) ─────
    [HttpPut]
    [Authorize(Roles = "Employer")]
    public async Task<IActionResult> Update([FromBody] UpdateCompanyDto dto)
    {
        var result = await _companyService.UpdateCompanyAsync(dto, GetCurrentUserId());
        return Success(result, "Company profile updated successfully.");
    }
}
