using MiniBank.Application.Abstractions.Persistence;
using MiniBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MiniBank.Infrastructure.Persistence.Repositories;

public sealed class TransactionRepository(ApplicationDbContext context) : ITransactionRepository
{
    public async Task<IReadOnlyList<Transaction>> ListForAccountAsync(
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        return await context.Transactions
            .AsNoTracking()
            .Where(transaction => transaction.AccountId == accountId)
            .OrderBy(transaction => transaction.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
