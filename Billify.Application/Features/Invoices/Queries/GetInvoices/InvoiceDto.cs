namespace Billify.Application.Features.Invoices.Queries.GetInvoices;

public class InvoiceDto
{
    public long Id { get; set; }
    public long CustomerAccountId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public long? SubscriptionId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime IssuedDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalPaid { get; set; }
    public decimal RemainingAmount { get; set; }
    public List<InvoiceLineDto> Lines { get; set; } = new();
    public List<PaymentBriefDto> Payments { get; set; } = new();
}

public class PaymentBriefDto
{
    public long Id { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool IsRefunded { get; set; }
    public decimal RefundAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class InvoiceLineDto
{
    public long Id { get; set; }
    public long ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
