using FluentValidation;
using PRM.Application.Common.Interfaces.Services;

namespace PRM.Application.Features.Employees.Validators;

public class UpdateEmployeeRequestValidator : AbstractValidator<UpdateEmployeeRequest>
{
    public UpdateEmployeeRequestValidator()
    {
        RuleFor(x => x.FullName)
            .MaximumLength(200).WithMessage("Full name cannot exceed 200 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.FullName));

        RuleFor(x => x.Department)
            .MaximumLength(200).WithMessage("Department name cannot exceed 200 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Department));

        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.FullName) || !string.IsNullOrWhiteSpace(x.Department))
            .WithMessage("At least one field (Full Name or Department) must be provided.");
    }
}
