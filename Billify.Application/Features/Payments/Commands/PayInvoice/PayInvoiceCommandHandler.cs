using Billify.Application.Common.Exceptions;
using Billify.Application.Common.Interfaces;
using Billify.Domain.Entities;
using Billify.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Features.Payments.Commands.PayInvoice;

public class PayInvoiceCommandHandler : IRequestHandler<PayInvoiceCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentTenantService _tenantService;
    private readonly IRealtimeNotifier _notifier;

    public PayInvoiceCommandHandler(IApplicationDbContext context, ICurrentTenantService tenantService, IRealtimeNotifier notifier)
    {
        _context = context;
        _tenantService = tenantService;
        _notifier = notifier;
    }

    public async Task<long> Handle(PayInvoiceCommand request, CancellationToken cancellationToken)
    {
        // Idempotency check
        var existing = await _context.Payments
            .FirstOrDefaultAsync(p => p.IdempotencyKey == request.IdempotencyKey, cancellationToken);

        if (existing != null)
            return existing.Id;

        var invoice = await _context.Invoices
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceId, cancellationToken)
            ?? throw new NotFoundException(PaymentErrors.InvoiceNotFound(request.InvoiceId));

        if (invoice.Status == InvoiceStatus.Paid)
            throw new BusinessException(PaymentErrors.InvoiceAlreadyPaid);

        if (invoice.Status == InvoiceStatus.Cancelled)
            throw new BusinessException(PaymentErrors.InvoiceCancelled);

        var totalPaid = await _context.Payments
            .Where(p => p.InvoiceId == request.InvoiceId && p.Status == PaymentStatus.Completed)
            .SumAsync(p => p.Amount, cancellationToken);

        var outstanding = invoice.TotalAmount - totalPaid;
        if (request.Amount > outstanding)
            throw new BusinessException(PaymentErrors.ExceedsOutstanding(request.Amount, outstanding));

        var payment = Payment.Create(
            _tenantService.TenantId,
            request.InvoiceId,
            invoice.CustomerAccountId,
            request.Amount,
            request.IdempotencyKey,
            request.Provider);

        if (request.Amount >= outstanding)
            invoice.MarkAsPaid();

        await _context.Payments.AddAsync(payment, cancellationToken);

        var ledger = LedgerEntry.CreateCredit(_tenantService.TenantId, invoice.CustomerAccountId, payment.Id, "Payment", request.Amount);
        await _context.LedgerEntries.AddAsync(ledger, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        await _notifier.BroadcastToTenantAsync(_tenantService.TenantId, "InvoicePaid", new
        {
            payment.Id,
            payment.InvoiceId,
            payment.Amount,
            payment.CustomerAccountId
        });
        await _notifier.BroadcastToTenantAsync(_tenantService.TenantId, "DashboardUpdated", new { Event = "InvoicePaid" });
        await _notifier.BroadcastToTenantAsync(_tenantService.TenantId, "CustomerBalanceUpdated", new { invoice.CustomerAccountId });

        return payment.Id;
    }
}
