using MiniBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MiniBank.Infrastructure.Persistence.Configurations;

public sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");
        builder.HasKey(auditLog => auditLog.Id);

        builder.Property(auditLog => auditLog.ActorId)
            .HasMaxLength(450)
            .IsRequired();
        builder.Property(auditLog => auditLog.Action)
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(auditLog => auditLog.EntityName)
            .HasMaxLength(128)
            .IsRequired();
        builder.Property(auditLog => auditLog.EntityId)
            .HasMaxLength(128)
            .IsRequired();
        builder.Property(auditLog => auditLog.CreatedAt).HasColumnType("datetime2");

        builder.HasIndex(auditLog => new { auditLog.ActorId, auditLog.CreatedAt });
    }
}
