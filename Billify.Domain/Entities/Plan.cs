using Billify.Domain.Common;

namespace Billify.Domain.Entities;

public class Plan : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal MonthlyPrice { get; private set; }
    public int MaxUsers { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Plan() { }

    public static Plan Create(long tenantId, string name, string description, decimal monthlyPrice, int maxUsers)
    {
        return new Plan
        {
            TenantId = tenantId,
            Name = name,
            Description = description,
            MonthlyPrice = monthlyPrice,
            MaxUsers = maxUsers,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public ICollection<Subscription> Subscriptions { get; private set; } = new List<Subscription>();
}
