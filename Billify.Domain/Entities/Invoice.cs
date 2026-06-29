using Billify.Domain.Common;

namespace Billify.Domain.Entities;

public enum InvoiceStatus { Draft, Issued, Paid, Overdue, Cancelled }

public class Invoice : BaseEntity
{
    public long CustomerAccountId { get; private set; }
    public CustomerAccount CustomerAccount { get; private set; } = null!;
    public long? SubscriptionId { get; private set; }
    public Subscription? Subscription { get; private set; }
    public string InvoiceNumber { get; private set; } = string.Empty;
    public DateTime IssuedDate { get; private set; }
    public DateTime DueDate { get; private set; }
    public decimal TotalAmount { get; private set; }
    public decimal TaxAmount { get; private set; }
    public InvoiceStatus Status { get; private set; } = InvoiceStatus.Draft;

    private Invoice() { }

    public static Invoice Create(
        long tenantId,
        long customerAccountId,
        decimal totalAmount,
        decimal taxAmount,
        DateTime issuedDate,
        DateTime dueDate,
        long? subscriptionId = null)
    {
        var invoice = new Invoice
        {
            TenantId = tenantId,
            CustomerAccountId = customerAccountId,
            SubscriptionId = subscriptionId,
            InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMM}-{Random.Shared.Next(10000000, 99999999)}",
            TotalAmount = totalAmount,
            TaxAmount = taxAmount,
            IssuedDate = issuedDate,
            DueDate = dueDate,
            Status = InvoiceStatus.Issued,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        return invoice;
    }

    public void MarkAsPaid()
    {
        if (Status == InvoiceStatus.Paid)
            throw new InvalidOperationException("Invoice is already paid.");

        Status = InvoiceStatus.Paid;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UnmarkAsPaid()
    {
        if (Status == InvoiceStatus.Paid)
        {
            Status = InvoiceStatus.Issued;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void MarkAsOverdue()
    {
        Status = InvoiceStatus.Overdue;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsCancelled()
    {
        if (Status == InvoiceStatus.Paid)
            throw new InvalidOperationException("Cannot cancel a paid invoice.");

        Status = InvoiceStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }

    public ICollection<InvoiceLine> InvoiceLines { get; private set; } = new List<InvoiceLine>();
    public ICollection<Payment> Payments { get; private set; } = new List<Payment>();
}
