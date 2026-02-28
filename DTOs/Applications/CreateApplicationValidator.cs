using FluentValidation;

namespace JobPortal.API.DTOs.Applications;

public class CreateApplicationValidator : AbstractValidator<CreateApplicationDto>
{
    public CreateApplicationValidator()
    {
        RuleFor(x => x.JobId)
            .GreaterThan(0).WithMessage("A valid Job ID is required.");

        RuleFor(x => x.ResumePath)
            .NotEmpty().WithMessage("Resume is required.");

        RuleFor(x => x.CoverLetter)
            .MaximumLength(3000).When(x => x.CoverLetter != null)
            .WithMessage("Cover letter must not exceed 3000 characters.");
    }
}
