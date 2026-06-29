using FluentValidation;

namespace Billify.Application.Features.Services.Commands.CreateService;

public class CreateServiceCommandValidator : AbstractValidator<CreateServiceCommand>
{
    public CreateServiceCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Service name is required.")
            .MaximumLength(200);

        RuleFor(x => x.PricingType)
            .NotEmpty().WithMessage("Pricing type is required.")
            .Must(x => x == "Flat" || x == "UsageBased")
            .WithMessage("Pricing type must be 'Flat' or 'UsageBased'.");

        RuleFor(x => x.UnitPrice)
            .GreaterThan(0).WithMessage("Unit price must be greater than 0.");
    }
}
