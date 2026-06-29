using Billify.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Billify.Infrastructure.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.InvoiceNumber).IsRequired().HasMaxLength(60);
        builder.Property(i => i.TotalAmount).HasPrecision(18, 2);
        builder.Property(i => i.TaxAmount).HasPrecision(18, 2);
        builder.Property(i => i.Status).HasConversion<string>();
        builder.HasIndex(i => i.TenantId);
        builder.HasIndex(i => i.CustomerAccountId);
        builder.HasOne(i => i.CustomerAccount).WithMany(c => c.Invoices).HasForeignKey(i => i.CustomerAccountId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(i => i.Subscription).WithMany(s => s.Invoices).HasForeignKey(i => i.SubscriptionId).IsRequired(false).OnDelete(DeleteBehavior.NoAction);
    }
}
