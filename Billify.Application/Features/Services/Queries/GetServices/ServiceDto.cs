namespace Billify.Application.Features.Services.Queries.GetServices;

public class ServiceDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PricingType { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsActive { get; set; }
}
