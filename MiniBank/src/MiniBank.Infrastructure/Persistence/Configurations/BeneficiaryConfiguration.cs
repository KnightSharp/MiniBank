using MiniBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MiniBank.Infrastructure.Persistence.Configurations;

public sealed class BeneficiaryConfiguration : IEntityTypeConfiguration<Beneficiary>
{
    public void Configure(EntityTypeBuilder<Beneficiary> builder)
    {
        builder.ToTable("Beneficiaries");
        builder.HasKey(beneficiary => beneficiary.Id);

        builder.Property(beneficiary => beneficiary.Name)
            .HasMaxLength(150)
            .IsRequired();
        builder.Property(beneficiary => beneficiary.Iban)
            .HasMaxLength(34)
            .IsRequired();
        builder.Property(beneficiary => beneficiary.CreatedAt).HasColumnType("datetime2");

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(beneficiary => beneficiary.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(beneficiary => beneficiary.CustomerId);
    }
}
