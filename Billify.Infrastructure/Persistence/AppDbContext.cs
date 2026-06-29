using Billify.Application.Common.Interfaces;
using Billify.Domain.Common;
using Billify.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Billify.Infrastructure.Persistence;

public class AppDbContext : DbContext, IApplicationDbContext
{
    private readonly ICurrentTenantService _tenantService;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentTenantService tenantService)
        : base(options)
    {
        _tenantService = tenantService;
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<User>().HasQueryFilter(e => e.TenantId == _tenantService.TenantId);
        modelBuilder.Entity<Plan>().HasQueryFilter(e => e.TenantId == _tenantService.TenantId);
        modelBuilder.Entity<Subscription>().HasQueryFilter(e => e.TenantId == _tenantService.TenantId);
        modelBuilder.Entity<Invoice>().HasQueryFilter(e => e.TenantId == _tenantService.TenantId);
        modelBuilder.Entity<InvoiceLine>().HasQueryFilter(e => e.TenantId == _tenantService.TenantId);
        modelBuilder.Entity<Payment>().HasQueryFilter(e => e.TenantId == _tenantService.TenantId);
        modelBuilder.Entity<CustomerAccount>().HasQueryFilter(e => e.TenantId == _tenantService.TenantId);
        modelBuilder.Entity<Service>().HasQueryFilter(e => e.TenantId == _tenantService.TenantId);
        modelBuilder.Entity<LedgerEntry>().HasQueryFilter(e => e.TenantId == _tenantService.TenantId);

        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = now;
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
