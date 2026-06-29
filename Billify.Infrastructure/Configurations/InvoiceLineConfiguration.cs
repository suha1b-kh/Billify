using Billify.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Billify.Infrastructure.Configurations;

public class InvoiceLineConfiguration : IEntityTypeConfiguration<InvoiceLine>
{
    public void Configure(EntityTypeBuilder<InvoiceLine> builder)
    {
        builder.HasKey(il => il.Id);
        builder.Property(il => il.UnitPrice).HasPrecision(18, 2);
        builder.Property(il => il.LineTotal).HasPrecision(18, 2);
        builder.HasIndex(il => il.TenantId);
        builder.HasOne(il => il.Invoice).WithMany(i => i.InvoiceLines).HasForeignKey(il => il.InvoiceId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(il => il.Service).WithMany(s => s.InvoiceLines).HasForeignKey(il => il.ServiceId).OnDelete(DeleteBehavior.NoAction);
    }
}
