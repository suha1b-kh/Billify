using Billify.Domain.Common;

namespace Billify.Domain.Entities;

public enum SubscriptionStatus { Active, Cancelled, Expired, PastDue }

public class Subscription : BaseEntity
{
    public long PlanId { get; private set; }
    public Plan Plan { get; private set; } = null!;
    public long UserId { get; private set; }
    public User User { get; private set; } = null!;
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public SubscriptionStatus Status { get; private set; } = SubscriptionStatus.Active;

    private Subscription() { }

    public static Subscription Create(long tenantId, long planId, long userId, DateTime startDate)
    {
        return new Subscription
        {
            TenantId = tenantId,
            PlanId = planId,
            UserId = userId,
            StartDate = startDate,
            Status = SubscriptionStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Cancel()
    {
        Status = SubscriptionStatus.Cancelled;
        EndDate = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public ICollection<Invoice> Invoices { get; private set; } = new List<Invoice>();
}
