using Billify.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Billify.Infrastructure.Configurations;

public class LedgerEntryConfiguration : IEntityTypeConfiguration<LedgerEntry>
{
    public void Configure(EntityTypeBuilder<LedgerEntry> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Amount).HasPrecision(18, 2);
        builder.Property(l => l.EntryType).HasConversion<string>();
        builder.Property(l => l.ReferenceType).HasMaxLength(50);
        builder.HasIndex(l => l.TenantId);
        builder.HasIndex(l => l.CustomerAccountId);
        builder.HasOne(l => l.CustomerAccount)
            .WithMany(c => c.LedgerEntries)
            .HasForeignKey(l => l.CustomerAccountId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
