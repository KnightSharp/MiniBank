using MiniBank.Application.Abstractions.Persistence;
using MiniBank.Domain.Entities;

namespace MiniBank.Infrastructure.Persistence.Repositories;

public sealed class AuditLogRepository(ApplicationDbContext context) : IAuditLogRepository
{
    public async Task AddAsync(AuditLog auditLog, CancellationToken cancellationToken = default)
    {
        await context.AuditLogs.AddAsync(auditLog, cancellationToken);
    }
}
