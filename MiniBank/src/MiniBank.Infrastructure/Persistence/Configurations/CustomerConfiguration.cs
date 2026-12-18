using MiniBank.Domain.Entities;
using MiniBank.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MiniBank.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(customer => customer.Id);

        builder.Property(customer => customer.UserId)
            .HasMaxLength(450)
            .IsRequired();
        builder.HasIndex(customer => customer.UserId).IsUnique();

        builder.Property(customer => customer.FirstName)
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(customer => customer.LastName)
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(customer => customer.Email)
            .HasMaxLength(256)
            .IsRequired();
        builder.HasIndex(customer => customer.Email).IsUnique();

        builder.Property(customer => customer.DateOfBirth).HasColumnType("date");
        builder.Property(customer => customer.CreatedAt).HasColumnType("datetime2");

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(customer => customer.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
