using FluentValidation;
using JobPortal.API.Models.Enums;

namespace JobPortal.API.DTOs.Auth;

/// <summary>
/// FluentValidation runs automatically before the controller action executes
/// (because we added AddFluentValidationAutoValidation() in Program.cs).
/// If validation fails, ASP.NET Core returns a 400 with field errors —
/// the controller never even runs.
/// </summary>
public class RegisterRequestValidator : AbstractValidator<RegisterRequestDto>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MaximumLength(200).WithMessage("Full name must not exceed 200 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one number.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password).WithMessage("Passwords do not match.");

        RuleFor(x => x.Role)
            .Must(r => r == UserRole.Employer || r == UserRole.JobSeeker)
            .WithMessage("Role must be Employer or JobSeeker. Admin accounts cannot be self-registered.");
    }
}
