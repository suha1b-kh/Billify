namespace Billify.Application.Features.Plans.Queries;

public class PlanDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MonthlyPrice { get; set; }
    public int MaxUsers { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
