using Billify.Domain.Entities;
using Billify.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Billify.Infrastructure;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Users.IgnoreQueryFilters().AnyAsync())
            return;

        const long tenantId = 2;

        // Demo credentials, stored hashed. Change these in any real deployment:
        // the plaintext is public in this repository.
        var admin = User.Create(tenantId, "admin@billify.com",
            BCrypt.Net.BCrypt.HashPassword("Admin@123"), "Admin User", "Admin");
        var member = User.Create(tenantId, "member@test.com",
            BCrypt.Net.BCrypt.HashPassword("Member@123"), "Sarah Member", "Member");
        context.Users.AddRange(admin, member);
        await context.SaveChangesAsync();

        var cust1 = CustomerAccount.Create(tenantId, "Acme Corporation", "billing@acme.com", 50000m);
        var cust2 = CustomerAccount.Create(tenantId, "Globex Industries", "finance@globex.com", 75000m);
        var cust3 = CustomerAccount.Create(tenantId, "Wayne Enterprises", "accounts@wayne.com", 100000m);
        var cust4 = CustomerAccount.Create(tenantId, "Stark Technologies", "billing@stark.com", 120000m);
        var cust5 = CustomerAccount.Create(tenantId, "Umbrella Corp", "payments@umbrella.com", 30000m);
        context.CustomerAccounts.AddRange(cust1, cust2, cust3, cust4, cust5);
        await context.SaveChangesAsync();

        var svc1 = Service.Create(tenantId, "Cloud Hosting - Basic", PricingType.Flat, 49.99m);
        var svc2 = Service.Create(tenantId, "Cloud Hosting - Pro", PricingType.Flat, 149.99m);
        var svc3 = Service.Create(tenantId, "API Calls", PricingType.UsageBased, 0.005m);
        var svc4 = Service.Create(tenantId, "Data Storage (GB)", PricingType.UsageBased, 0.10m);
        var svc5 = Service.Create(tenantId, "SSL Certificate", PricingType.Flat, 29.99m);
        var svc6 = Service.Create(tenantId, "Priority Support", PricingType.Flat, 199.99m);
        context.Services.AddRange(svc1, svc2, svc3, svc4, svc5, svc6);
        await context.SaveChangesAsync();

        var plan1 = Plan.Create(tenantId, "Starter", "Basic features for small teams", 29.00m, 5);
        var plan2 = Plan.Create(tenantId, "Professional", "Advanced features for growing businesses", 99.00m, 25);
        var plan3 = Plan.Create(tenantId, "Enterprise", "Full-featured plan with unlimited users", 299.00m, 0);
        context.Plans.AddRange(plan1, plan2, plan3);
        await context.SaveChangesAsync();

        var sub1 = Subscription.Create(tenantId, plan2.Id, admin.Id, DateTime.UtcNow.AddMonths(-3));
        var sub2 = Subscription.Create(tenantId, plan1.Id, member.Id, DateTime.UtcNow.AddMonths(-1));
        context.Subscriptions.AddRange(sub1, sub2);
        await context.SaveChangesAsync();

        // Invoice 1: Acme - Paid
        var inv1 = Invoice.Create(tenantId, cust1.Id, 1649.87m, 149.99m, DateTime.UtcNow.AddDays(-30), DateTime.UtcNow.AddDays(-1));
        context.Invoices.Add(inv1);
        await context.SaveChangesAsync();
        context.InvoiceLines.AddRange(
            InvoiceLine.Create(tenantId, inv1.Id, svc2.Id, 10, 149.99m),
            InvoiceLine.Create(tenantId, inv1.Id, svc5.Id, 1, 29.99m));
        context.LedgerEntries.Add(LedgerEntry.CreateDebit(tenantId, cust1.Id, inv1.Id, "Invoice", 1649.87m));
        var pay1 = Payment.Create(tenantId, inv1.Id, cust1.Id, 1649.87m, Guid.NewGuid().ToString(), "CreditCard");
        context.Payments.Add(pay1);
        inv1.MarkAsPaid();
        await context.SaveChangesAsync();
        context.LedgerEntries.Add(LedgerEntry.CreateCredit(tenantId, cust1.Id, pay1.Id, "Payment", 1649.87m));
        await context.SaveChangesAsync();

        // Invoice 2: Globex - Issued (outstanding)
        var inv2 = Invoice.Create(tenantId, cust2.Id, 3299.78m, 299.98m, DateTime.UtcNow.AddDays(-10), DateTime.UtcNow.AddDays(20));
        context.Invoices.Add(inv2);
        await context.SaveChangesAsync();
        context.InvoiceLines.AddRange(
            InvoiceLine.Create(tenantId, inv2.Id, svc2.Id, 20, 149.99m),
            InvoiceLine.Create(tenantId, inv2.Id, svc6.Id, 1, 199.99m));
        context.LedgerEntries.Add(LedgerEntry.CreateDebit(tenantId, cust2.Id, inv2.Id, "Invoice", 3299.78m));
        await context.SaveChangesAsync();

        // Invoice 3: Wayne - Overdue
        var inv3 = Invoice.Create(tenantId, cust3.Id, 549.89m, 49.99m, DateTime.UtcNow.AddDays(-45), DateTime.UtcNow.AddDays(-15));
        context.Invoices.Add(inv3);
        await context.SaveChangesAsync();
        inv3.MarkAsOverdue();
        context.InvoiceLines.AddRange(
            InvoiceLine.Create(tenantId, inv3.Id, svc1.Id, 10, 49.99m),
            InvoiceLine.Create(tenantId, inv3.Id, svc5.Id, 1, 29.99m));
        context.LedgerEntries.Add(LedgerEntry.CreateDebit(tenantId, cust3.Id, inv3.Id, "Invoice", 549.89m));
        await context.SaveChangesAsync();

        // Invoice 4: Stark - Partially paid
        var inv4 = Invoice.Create(tenantId, cust4.Id, 2199.87m, 199.99m, DateTime.UtcNow.AddDays(-20), DateTime.UtcNow.AddDays(10));
        context.Invoices.Add(inv4);
        await context.SaveChangesAsync();
        context.InvoiceLines.AddRange(
            InvoiceLine.Create(tenantId, inv4.Id, svc2.Id, 10, 149.99m),
            InvoiceLine.Create(tenantId, inv4.Id, svc6.Id, 2, 199.99m),
            InvoiceLine.Create(tenantId, inv4.Id, svc5.Id, 5, 29.99m));
        context.LedgerEntries.Add(LedgerEntry.CreateDebit(tenantId, cust4.Id, inv4.Id, "Invoice", 2199.87m));
        var pay4 = Payment.Create(tenantId, inv4.Id, cust4.Id, 1000.00m, Guid.NewGuid().ToString(), "BankTransfer");
        context.Payments.Add(pay4);
        await context.SaveChangesAsync();
        context.LedgerEntries.Add(LedgerEntry.CreateCredit(tenantId, cust4.Id, pay4.Id, "Payment", 1000.00m));
        await context.SaveChangesAsync();

        // Invoice 5: Umbrella - Paid
        var inv5 = Invoice.Create(tenantId, cust5.Id, 329.89m, 29.99m, DateTime.UtcNow.AddDays(-15), DateTime.UtcNow.AddDays(-5));
        context.Invoices.Add(inv5);
        await context.SaveChangesAsync();
        context.InvoiceLines.AddRange(
            InvoiceLine.Create(tenantId, inv5.Id, svc1.Id, 5, 49.99m),
            InvoiceLine.Create(tenantId, inv5.Id, svc4.Id, 500, 0.10m),
            InvoiceLine.Create(tenantId, inv5.Id, svc5.Id, 1, 29.99m));
        context.LedgerEntries.Add(LedgerEntry.CreateDebit(tenantId, cust5.Id, inv5.Id, "Invoice", 329.89m));
        var pay5 = Payment.Create(tenantId, inv5.Id, cust5.Id, 329.89m, Guid.NewGuid().ToString(), "CreditCard");
        context.Payments.Add(pay5);
        inv5.MarkAsPaid();
        await context.SaveChangesAsync();
        context.LedgerEntries.Add(LedgerEntry.CreateCredit(tenantId, cust5.Id, pay5.Id, "Payment", 329.89m));
        await context.SaveChangesAsync();
    }
}
