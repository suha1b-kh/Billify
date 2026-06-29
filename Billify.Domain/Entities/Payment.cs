using Billify.Domain.Common;

namespace Billify.Domain.Entities;

public enum PaymentStatus { Pending, Completed, Failed }

public class Payment : BaseEntity
{
    public long InvoiceId { get; private set; }
    public Invoice Invoice { get; private set; } = null!;
    public long CustomerAccountId { get; private set; }
    public CustomerAccount CustomerAccount { get; private set; } = null!;
    public decimal Amount { get; private set; }
    public string Method { get; private set; } = string.Empty;
    public string IdempotencyKey { get; private set; } = string.Empty;
    public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
    public DateTime PaidAt { get; private set; }
    public bool IsRefunded { get; private set; }
    public decimal RefundAmount { get; private set; }

    private Payment() { }

    public static Payment Create(long tenantId, long invoiceId, long customerAccountId, decimal amount, string idempotencyKey, string method)
    {
        var payment = new Payment
        {
            TenantId = tenantId,
            InvoiceId = invoiceId,
            CustomerAccountId = customerAccountId,
            Amount = amount,
            Method = method,
            IdempotencyKey = idempotencyKey,
            Status = PaymentStatus.Completed,
            PaidAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        return payment;
    }

    public void Refund(decimal amount)
    {
        if (IsRefunded)
            throw new InvalidOperationException("This payment has already been refunded.");

        if (amount > Amount)
            throw new InvalidOperationException("Refund amount cannot exceed original payment amount.");

        IsRefunded = true;
        RefundAmount = amount;
        UpdatedAt = DateTime.UtcNow;
    }
}
