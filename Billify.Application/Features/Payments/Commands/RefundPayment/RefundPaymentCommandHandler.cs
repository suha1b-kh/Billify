using Billify.Application.Common.Exceptions;
using Billify.Application.Common.Interfaces;
using Billify.Domain.Entities;
using Billify.Domain.Errors;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Features.Payments.Commands.RefundPayment;

public class RefundPaymentCommandHandler : IRequestHandler<RefundPaymentCommand, long>
{
    private readonly IApplicationDbContext _context;

    public RefundPaymentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<long> Handle(RefundPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _context.Payments
            .Include(p => p.Invoice)
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, cancellationToken)
            ?? throw new NotFoundException(PaymentErrors.NotFound(request.PaymentId));

        if (payment.IsRefunded)
            throw new BusinessException(PaymentErrors.AlreadyRefunded);

        var refundAmount = request.Amount ?? payment.Amount;

        payment.Refund(refundAmount);

        var totalPaidAfterRefund = await _context.Payments
            .Where(p => p.InvoiceId == payment.InvoiceId && p.Status == PaymentStatus.Completed && p.Id != payment.Id)
            .SumAsync(p => p.Amount, cancellationToken) + (payment.Amount - refundAmount);

        if (totalPaidAfterRefund < payment.Invoice.TotalAmount)
            payment.Invoice.UnmarkAsPaid();

        var ledger = LedgerEntry.CreateDebit(
            payment.TenantId, payment.CustomerAccountId, payment.Id, "Refund", refundAmount);
        await _context.LedgerEntries.AddAsync(ledger, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return payment.Id;
    }
}
