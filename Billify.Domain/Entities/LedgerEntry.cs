using Billify.Domain.Common;

namespace Billify.Domain.Entities;

public enum LedgerEntryType { Debit, Credit }

public class LedgerEntry : BaseEntity
{
    public long CustomerAccountId { get; private set; }
    public CustomerAccount CustomerAccount { get; private set; } = null!;
    public long ReferenceId { get; private set; }
    public string ReferenceType { get; private set; } = string.Empty;
    public LedgerEntryType EntryType { get; private set; }
    public decimal Amount { get; private set; }

    private LedgerEntry() { }

    public static LedgerEntry CreateDebit(long tenantId, long customerAccountId, long referenceId, string referenceType, decimal amount)
    {
        return new LedgerEntry
        {
            TenantId = tenantId,
            CustomerAccountId = customerAccountId,
            ReferenceId = referenceId,
            ReferenceType = referenceType,
            EntryType = LedgerEntryType.Debit,
            Amount = amount,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public static LedgerEntry CreateCredit(long tenantId, long customerAccountId, long referenceId, string referenceType, decimal amount)
    {
        return new LedgerEntry
        {
            TenantId = tenantId,
            CustomerAccountId = customerAccountId,
            ReferenceId = referenceId,
            ReferenceType = referenceType,
            EntryType = LedgerEntryType.Credit,
            Amount = amount,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}
