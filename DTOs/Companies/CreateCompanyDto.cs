namespace JobPortal.API.DTOs.Companies;

public class CreateCompanyDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Website { get; set; }
    public string? Industry { get; set; }
    public string? CompanySize { get; set; }
    public string? Location { get; set; }
}
