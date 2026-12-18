using MiniBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MiniBank.Infrastructure.Persistence.Configurations;

public sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");
        builder.HasKey(transaction => transaction.Id);

        builder.Property(transaction => transaction.Type)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(transaction => transaction.Amount).HasPrecision(31, 2);
        builder.Property(transaction => transaction.CreatedAt).HasColumnType("datetime2");

        builder.HasOne<Transfer>()
            .WithMany()
            .HasForeignKey(transaction => transaction.TransferId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(transaction => new { transaction.AccountId, transaction.CreatedAt });
        builder.HasIndex(transaction => transaction.TransferId);
    }
}
