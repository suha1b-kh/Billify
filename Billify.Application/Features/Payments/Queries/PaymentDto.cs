namespace Billify.Application.Features.Payments.Queries;

public class PaymentDto
{
    public long Id { get; set; }
    public long InvoiceId { get; set; }
    public long CustomerAccountId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Method { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
    public bool IsRefunded { get; set; }
    public decimal RefundAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}
