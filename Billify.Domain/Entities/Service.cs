using Billify.Domain.Common;

namespace Billify.Domain.Entities;

public enum PricingType { Flat, UsageBased }

public class Service : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public PricingType PricingType { get; private set; } = PricingType.Flat;
    public decimal UnitPrice { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Service() { }

    public static Service Create(long tenantId, string name, PricingType pricingType, decimal unitPrice)
    {
        return new Service
        {
            TenantId = tenantId,
            Name = name,
            PricingType = pricingType,
            UnitPrice = unitPrice,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public ICollection<InvoiceLine> InvoiceLines { get; private set; } = new List<InvoiceLine>();
}
