using FluentValidation;
using PRM.Application.Common.Interfaces.Services;

namespace PRM.Application.Features.Users.Validators;

public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordRequestValidator()
    {
        RuleFor(x => x.NewTemporaryPassword)
            .NotEmpty().WithMessage("New temporary password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
            .Matches("[A-Z]").WithMessage("Password must have at least one uppercase letter.")
            .Matches("[0-9]").WithMessage("Password must have at least one number.");
    }
}
