using Billify.Application.Common.Exceptions;
using Billify.Application.Common.Interfaces;
using Billify.Domain.Entities;
using Billify.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Features.Invoices.Commands.CreateInvoice;

public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentTenantService _tenantService;
    private readonly IRealtimeNotifier _notifier;

    public CreateInvoiceCommandHandler(IApplicationDbContext context, ICurrentTenantService tenantService, IRealtimeNotifier notifier)
    {
        _context = context;
        _tenantService = tenantService;
        _notifier = notifier;
    }

    public async Task<long> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantService.TenantId;

        var customer = await _context.CustomerAccounts
            .FirstOrDefaultAsync(c => c.Id == request.CustomerAccountId, cancellationToken)
            ?? throw new NotFoundException(CustomerAccountErrors.NotFound(request.CustomerAccountId));

        if (customer.Status == CustomerAccountStatus.Suspended)
            throw new BusinessException(CustomerAccountErrors.Suspended);

        var serviceIds = request.Lines.Select(l => l.ServiceId).Distinct().ToList();
        var services = await _context.Services
            .Where(s => serviceIds.Contains(s.Id) && s.IsActive)
            .ToDictionaryAsync(s => s.Id, cancellationToken);

        if (services.Count != serviceIds.Count)
        {
            var missing = serviceIds.Except(services.Keys);
            throw new NotFoundException(ServiceErrors.NotFoundOrInactive(missing));
        }

        decimal subtotal = 0;
        var invoiceLines = new List<(long ServiceId, int Quantity, decimal UnitPrice, decimal LineTotal)>();
        foreach (var line in request.Lines)
        {
            var service = services[line.ServiceId];
            var lineTotal = line.Quantity * service.UnitPrice;
            subtotal += lineTotal;
            invoiceLines.Add((line.ServiceId, line.Quantity, service.UnitPrice, lineTotal));
        }

        var taxAmount = subtotal * request.TaxRate;
        var totalAmount = subtotal + taxAmount;

        var invoice = Invoice.Create(
            tenantId,
            request.CustomerAccountId,
            totalAmount,
            taxAmount,
            DateTime.UtcNow,
            request.DueDate);

        await _context.Invoices.AddAsync(invoice, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        foreach (var line in invoiceLines)
        {
            var invoiceLine = InvoiceLine.Create(
                tenantId, invoice.Id, line.ServiceId, line.Quantity, line.UnitPrice);
            await _context.InvoiceLines.AddAsync(invoiceLine, cancellationToken);
        }

        var ledger = LedgerEntry.CreateDebit(tenantId, request.CustomerAccountId, invoice.Id, "Invoice", totalAmount);
        await _context.LedgerEntries.AddAsync(ledger, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        await _notifier.BroadcastToTenantAsync(tenantId, "InvoiceCreated", new
        {
            invoice.Id,
            invoice.TotalAmount,
            invoice.CustomerAccountId
        });
        await _notifier.BroadcastToTenantAsync(tenantId, "DashboardUpdated", new { Event = "InvoiceCreated" });

        return invoice.Id;
    }
}
