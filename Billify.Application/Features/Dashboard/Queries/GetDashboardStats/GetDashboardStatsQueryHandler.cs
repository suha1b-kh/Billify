using Billify.Application.Common.Interfaces;
using Billify.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Features.Dashboard.Queries.GetDashboardStats;

public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    private readonly IApplicationDbContext _context;

    public GetDashboardStatsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatsDto> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        // Total Invoiced = sum of all issued/paid invoices
        var totalInvoiced = await _context.Invoices
            .Where(i => i.Status != InvoiceStatus.Draft && i.Status != InvoiceStatus.Cancelled)
            .SumAsync(i => i.TotalAmount, cancellationToken);

        // Total Paid = sum of completed payments
        var totalPaid = await _context.Payments
            .Where(p => p.Status == PaymentStatus.Completed)
            .SumAsync(p => p.Amount, cancellationToken);

        // Outstanding Balance = TotalInvoiced - TotalPaid
        var outstandingBalance = totalInvoiced - totalPaid;

        // MRR from active subscriptions
        var mrr = await _context.Subscriptions
            .Where(s => s.Status == SubscriptionStatus.Active)
            .Join(_context.Plans, s => s.PlanId, p => p.Id, (s, p) => p.MonthlyPrice)
            .SumAsync(cancellationToken);

        // Active Customers
        var activeCustomers = await _context.CustomerAccounts
            .CountAsync(c => c.Status == CustomerAccountStatus.Active, cancellationToken);

        // Overdue Invoices
        var overdueInvoices = await _context.Invoices
            .CountAsync(i => i.Status == InvoiceStatus.Overdue || 
                (i.Status == InvoiceStatus.Issued && i.DueDate < DateTime.UtcNow), cancellationToken);

        return new DashboardStatsDto
        {
            TotalInvoiced = totalInvoiced,
            TotalPaid = totalPaid,
            OutstandingBalance = outstandingBalance,
            MonthlyRecurringRevenue = mrr,
            ActiveCustomers = activeCustomers,
            OverdueInvoices = overdueInvoices
        };
    }
}
