using MediatR;

namespace Billify.Application.Features.Invoices.Commands.CreateInvoice;

public record CreateInvoiceCommand(
    long CustomerAccountId,
    List<InvoiceLineItem> Lines,
    DateTime DueDate,
    decimal TaxRate = 0.0m
) : IRequest<long>;

public record InvoiceLineItem(long ServiceId, int Quantity);
