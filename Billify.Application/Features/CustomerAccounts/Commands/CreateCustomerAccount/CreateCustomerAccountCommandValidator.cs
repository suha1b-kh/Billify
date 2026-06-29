using FluentValidation;

namespace Billify.Application.Features.CustomerAccounts.Commands.CreateCustomerAccount;

public class CreateCustomerAccountCommandValidator : AbstractValidator<CreateCustomerAccountCommand>
{
    public CreateCustomerAccountCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Customer name is required.")
            .MaximumLength(200);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MaximumLength(256);

        RuleFor(x => x.CreditLimit)
            .GreaterThanOrEqualTo(0).WithMessage("Credit limit cannot be negative.");
    }
}
