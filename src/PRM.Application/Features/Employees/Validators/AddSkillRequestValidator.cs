using FluentValidation;
using PRM.Application.Common.Interfaces.Services;

namespace PRM.Application.Features.Employees.Validators;

public class AddSkillRequestValidator : AbstractValidator<AddSkillRequest>
{
    private static readonly string[] ValidCategories = ["Backend", "Frontend", "DevOps", "QA", "Other"];
    private static readonly string[] ValidProficiencies = ["Beginner", "Intermediate", "Advanced"];

    public AddSkillRequestValidator()
    {
        RuleFor(x => x.SkillName)
            .NotEmpty().WithMessage("Skill name is required.")
            .MaximumLength(100).WithMessage("Skill name cannot exceed 100 characters.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required.")
            .Must(c => ValidCategories.Contains(c, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Category must be Backend, Frontend, DevOps, QA, or Other.");

        RuleFor(x => x.ProficiencyLevel)
            .NotEmpty().WithMessage("Proficiency level is required.")
            .Must(p => ValidProficiencies.Contains(p, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Proficiency must be Beginner, Intermediate, or Advanced.");
    }
}
