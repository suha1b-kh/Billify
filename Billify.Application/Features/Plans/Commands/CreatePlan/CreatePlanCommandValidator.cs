using FluentValidation;

namespace Billify.Application.Features.Plans.Commands.CreatePlan;

public class CreatePlanCommandValidator : AbstractValidator<CreatePlanCommand>
{
    public CreatePlanCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Plan name is required.")
            .MaximumLength(100);

        RuleFor(x => x.MonthlyPrice)
            .GreaterThan(0).WithMessage("Monthly price must be greater than 0.");

        RuleFor(x => x.MaxUsers)
            .GreaterThan(0).WithMessage("Max users must be greater than 0.");
    }
}
