using Billify.Application.Common.Exceptions;
using Billify.Application.Common.Interfaces;
using Billify.Application.Features.Invoices.Queries.GetInvoices;
using Billify.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Features.Invoices.Queries.GetInvoiceById;

public record GetInvoiceByIdQuery(long Id) : IRequest<InvoiceDto>;

public class GetInvoiceByIdQueryHandler : IRequestHandler<GetInvoiceByIdQuery, InvoiceDto>
{
    private readonly IApplicationDbContext _context;
    public GetInvoiceByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<InvoiceDto> Handle(GetInvoiceByIdQuery request, CancellationToken ct)
    {
        var invoice = await _context.Invoices.FirstOrDefaultAsync(i => i.Id == request.Id, ct)
            ?? throw new NotFoundException(InvoiceErrors.NotFound(request.Id));

        var customer = await _context.CustomerAccounts.FirstOrDefaultAsync(c => c.Id == invoice.CustomerAccountId, ct);

        var lines = await _context.InvoiceLines
            .Where(l => l.InvoiceId == request.Id)
            .Join(_context.Services, l => l.ServiceId, s => s.Id, (l, s) => new InvoiceLineDto
            {
                Id = l.Id,
                ServiceId = l.ServiceId,
                ServiceName = s.Name,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice,
                LineTotal = l.Quantity * l.UnitPrice
            })
            .ToListAsync(ct);

        var payments = await _context.Payments
            .Where(p => p.InvoiceId == request.Id)
            .Select(p => new PaymentBriefDto
            {
                Id = p.Id,
                Amount = p.Amount,
                Method = p.Method,
                Status = p.Status.ToString(),
                IsRefunded = p.IsRefunded,
                RefundAmount = p.RefundAmount,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync(ct);

        var totalPaid = payments.Where(p => p.Status == "Completed").Sum(p => p.Amount - p.RefundAmount);

        return new InvoiceDto
        {
            Id = invoice.Id,
            CustomerAccountId = invoice.CustomerAccountId,
            CustomerName = customer?.Name ?? "Unknown",
            SubscriptionId = invoice.SubscriptionId,
            InvoiceNumber = invoice.InvoiceNumber,
            IssuedDate = invoice.IssuedDate,
            DueDate = invoice.DueDate,
            TotalAmount = invoice.TotalAmount,
            TaxAmount = invoice.TaxAmount,
            Status = invoice.Status.ToString(),
            TotalPaid = totalPaid,
            RemainingAmount = invoice.TotalAmount - totalPaid,
            Lines = lines,
            Payments = payments
        };
    }
}
