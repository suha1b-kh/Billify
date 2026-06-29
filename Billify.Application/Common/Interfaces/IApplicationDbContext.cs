using Billify.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Billify.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Plan> Plans { get; }
    DbSet<Subscription> Subscriptions { get; }
    DbSet<Invoice> Invoices { get; }
    DbSet<InvoiceLine> InvoiceLines { get; }
    DbSet<Payment> Payments { get; }
    DbSet<CustomerAccount> CustomerAccounts { get; }
    DbSet<Service> Services { get; }
    DbSet<LedgerEntry> LedgerEntries { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
