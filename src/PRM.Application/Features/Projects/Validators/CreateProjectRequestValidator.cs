using FluentValidation;
using PRM.Application.Common.Interfaces.Services;

namespace PRM.Application.Features.Projects.Validators;

public class CreateProjectRequestValidator : AbstractValidator<CreateProjectRequest>
{
    public CreateProjectRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Project name is required.")
            .MaximumLength(200).WithMessage("Project name cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.EndDate)
            .Must((req, end) => end > req.StartDate)
            .WithMessage("End date must be after start date.");

        RuleFor(x => x.ManagerId)
            .GreaterThan(0).WithMessage("A valid manager must be selected.");

        RuleFor(x => x.TotalStoryPoints)
            .GreaterThanOrEqualTo(0).WithMessage("Total story points cannot be negative.");
    }
}
