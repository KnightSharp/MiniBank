using MiniBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MiniBank.Infrastructure.Persistence.Configurations;

public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");
        builder.HasKey(account => account.Id);

        builder.Property(account => account.Iban)
            .HasMaxLength(34)
            .IsRequired();
        builder.HasIndex(account => account.Iban).IsUnique();

        builder.Property(account => account.Balance).HasPrecision(31, 2);
        builder.Property(account => account.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(account => account.RowVersion).IsRowVersion();
        builder.Property(account => account.CreatedAt).HasColumnType("datetime2");
        builder.Property(account => account.ClosedAt).HasColumnType("datetime2");

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(account => account.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(account => account.Transactions)
            .WithOne()
            .HasForeignKey(transaction => transaction.AccountId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(account => account.Transactions)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(account => account.CustomerId);
    }
}
