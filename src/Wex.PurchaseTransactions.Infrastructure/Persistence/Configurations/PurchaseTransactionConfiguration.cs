using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wex.PurchaseTransactions.Domain.Entities;

namespace Wex.PurchaseTransactions.Infrastructure.Persistence.Configurations;

public sealed class PurchaseTransactionConfiguration : IEntityTypeConfiguration<PurchaseTransaction>
{
    public void Configure(EntityTypeBuilder<PurchaseTransaction> builder)
    {
        builder.ToTable("PurchaseTransactions");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(PurchaseTransaction.MaxDescriptionLength);

        builder.Property(x => x.TransactionDate)
            .IsRequired();

        builder.Property(x => x.AmountUsd)
            .IsRequired()
            .HasPrecision(18, 2)
            .HasConversion<string>();

        builder.HasIndex(x => x.TransactionDate);
    }
}
