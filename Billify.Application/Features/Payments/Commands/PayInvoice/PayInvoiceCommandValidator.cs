using FluentValidation;

namespace Billify.Application.Features.Payments.Commands.PayInvoice;

public class PayInvoiceCommandValidator : AbstractValidator<PayInvoiceCommand>
{
    public PayInvoiceCommandValidator()
    {
        RuleFor(x => x.InvoiceId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Payment amount must be greater than 0.");
        RuleFor(x => x.IdempotencyKey).NotEmpty().WithMessage("Idempotency key is required.");
        RuleFor(x => x.Provider).NotEmpty().WithMessage("Payment provider is required.");
    }
}
