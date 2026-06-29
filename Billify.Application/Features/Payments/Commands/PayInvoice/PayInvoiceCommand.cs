using MediatR;

namespace Billify.Application.Features.Payments.Commands.PayInvoice;

public record PayInvoiceCommand(
    long InvoiceId,
    decimal Amount,
    string IdempotencyKey,
    string Provider
) : IRequest<long>;
