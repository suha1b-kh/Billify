using Billify.Domain.Common;

namespace Billify.Domain.Entities;

public enum CustomerAccountStatus { Active, Suspended }

public class CustomerAccount : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public CustomerAccountStatus Status { get; private set; } = CustomerAccountStatus.Active;
    public decimal CreditLimit { get; private set; }

    private CustomerAccount() { }

    public static CustomerAccount Create(long tenantId, string name, string email, decimal creditLimit)
    {
        return new CustomerAccount
        {
            TenantId = tenantId,
            Name = name,
            Email = email,
            CreditLimit = creditLimit,
            Status = CustomerAccountStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Suspend()
    {
        Status = CustomerAccountStatus.Suspended;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        Status = CustomerAccountStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public ICollection<Invoice> Invoices { get; private set; } = new List<Invoice>();
    public ICollection<LedgerEntry> LedgerEntries { get; private set; } = new List<LedgerEntry>();
}
