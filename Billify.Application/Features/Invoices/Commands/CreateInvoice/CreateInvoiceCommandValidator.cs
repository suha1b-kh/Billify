using FluentValidation;

namespace Billify.Application.Features.Invoices.Commands.CreateInvoice;

public class CreateInvoiceCommandValidator : AbstractValidator<CreateInvoiceCommand>
{
    public CreateInvoiceCommandValidator()
    {
        RuleFor(x => x.CustomerAccountId).NotEmpty().WithMessage("Customer account is required.");

        RuleFor(x => x.Lines).NotEmpty().WithMessage("Invoice must have at least one line item.");

        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.ServiceId).NotEmpty().WithMessage("Service ID is required.");
            line.RuleFor(l => l.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than 0.");
        });

        RuleFor(x => x.DueDate).GreaterThan(DateTime.UtcNow.Date).WithMessage("Due date must be in the future.");

        RuleFor(x => x.TaxRate).InclusiveBetween(0, 1).WithMessage("Tax rate must be between 0 and 1 (e.g. 0.15 for 15%).");
    }
}
