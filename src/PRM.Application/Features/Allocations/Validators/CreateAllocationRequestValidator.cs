using FluentValidation;
using PRM.Application.Common.Interfaces.Services;

namespace PRM.Application.Features.Allocations.Validators;

public class CreateAllocationRequestValidator : AbstractValidator<CreateAllocationRequest>
{
    public CreateAllocationRequestValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("Employee ID is required.");

        RuleFor(x => x.ProjectId)
            .GreaterThan(0).WithMessage("Project ID is required.");

        RuleFor(x => x.UtilisationPercent)
            .InclusiveBetween(1, 100).WithMessage("Utilisation must be between 1% and 100%.");

        RuleFor(x => x.ToDate)
            .Must((req, to) => to > req.FromDate)
            .WithMessage("End date must be after start date.");
    }
}
