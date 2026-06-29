using Billify.Domain.Common;

namespace Billify.Domain.Entities;

public class InvoiceLine : BaseEntity
{
    public long InvoiceId { get; private set; }
    public Invoice Invoice { get; private set; } = null!;
    public long ServiceId { get; private set; }
    public Service Service { get; private set; } = null!;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal LineTotal { get; private set; }

    private InvoiceLine() { }

    public static InvoiceLine Create(long tenantId, long invoiceId, long serviceId, int quantity, decimal unitPrice)
    {
        return new InvoiceLine
        {
            TenantId = tenantId,
            InvoiceId = invoiceId,
            ServiceId = serviceId,
            Quantity = quantity,
            UnitPrice = unitPrice,
            LineTotal = quantity * unitPrice,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}
