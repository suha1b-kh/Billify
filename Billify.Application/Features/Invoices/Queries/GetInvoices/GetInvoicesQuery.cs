using MediatR;

namespace Billify.Application.Features.Invoices.Queries.GetInvoices;

public record GetInvoicesQuery(long? CustomerAccountId = null) : IRequest<List<InvoiceDto>>;
