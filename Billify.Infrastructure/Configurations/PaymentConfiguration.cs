using Billify.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Billify.Infrastructure.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.IdempotencyKey).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Method).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Status).HasConversion<string>();
        builder.HasIndex(p => p.TenantId);
        builder.HasIndex(p => p.IdempotencyKey).IsUnique();
        builder.HasOne(p => p.Invoice).WithMany(i => i.Payments).HasForeignKey(p => p.InvoiceId).OnDelete(DeleteBehavior.NoAction);
    }
}
