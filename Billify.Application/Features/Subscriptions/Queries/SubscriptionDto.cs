namespace Billify.Application.Features.Subscriptions.Queries;

public class SubscriptionDto
{
    public long Id { get; set; }
    public long PlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public long UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
