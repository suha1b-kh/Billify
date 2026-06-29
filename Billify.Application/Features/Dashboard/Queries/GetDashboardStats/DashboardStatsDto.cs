namespace Billify.Application.Features.Dashboard.Queries.GetDashboardStats;

public class DashboardStatsDto
{
    public decimal TotalInvoiced { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal OutstandingBalance { get; set; }
    public decimal MonthlyRecurringRevenue { get; set; }
    public int ActiveCustomers { get; set; }
    public int OverdueInvoices { get; set; }
}
