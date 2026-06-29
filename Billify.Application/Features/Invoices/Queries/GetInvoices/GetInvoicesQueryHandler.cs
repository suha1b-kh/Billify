using Billify.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Features.Invoices.Queries.GetInvoices;

public class GetInvoicesQueryHandler : IRequestHandler<GetInvoicesQuery, List<InvoiceDto>>
{
    private readonly IApplicationDbContext _context;

    public GetInvoicesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<InvoiceDto>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Invoices
            .Include(i => i.CustomerAccount)
            .Include(i => i.InvoiceLines)
                .ThenInclude(il => il.Service)
            .AsQueryable();

        if (request.CustomerAccountId.HasValue)
            query = query.Where(i => i.CustomerAccountId == request.CustomerAccountId.Value);

        var invoices = await query
            .OrderByDescending(i => i.IssuedDate)
            .ToListAsync(cancellationToken);

        return invoices.Select(i => new InvoiceDto
        {
            Id = i.Id,
            CustomerAccountId = i.CustomerAccountId,
            CustomerName = i.CustomerAccount.Name,
            SubscriptionId = i.SubscriptionId,
            InvoiceNumber = i.InvoiceNumber,
            IssuedDate = i.IssuedDate,
            DueDate = i.DueDate,
            TotalAmount = i.TotalAmount,
            TaxAmount = i.TaxAmount,
            Status = i.Status.ToString(),
            Lines = i.InvoiceLines.Select(il => new InvoiceLineDto
            {
                Id = il.Id,
                ServiceId = il.ServiceId,
                ServiceName = il.Service.Name,
                Quantity = il.Quantity,
                UnitPrice = il.UnitPrice,
                LineTotal = il.LineTotal
            }).ToList()
        }).ToList();
    }
}
