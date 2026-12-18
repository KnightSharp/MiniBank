using MiniBank.Application.Abstractions.Persistence;
using MiniBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MiniBank.Infrastructure.Persistence.Repositories;

public sealed class TransferRepository(ApplicationDbContext context) : ITransferRepository
{
    public Task<Transfer?> GetByIdForUserAsync(
        Guid id,
        string userId,
        CancellationToken cancellationToken = default)
    {
        return context.Transfers.SingleOrDefaultAsync(
            transfer => transfer.Id == id
                && context.Accounts.Any(account =>
                    account.Id == transfer.SourceAccountId
                    && context.Customers.Any(customer =>
                        customer.Id == account.CustomerId && customer.UserId == userId)),
            cancellationToken);
    }

    public async Task<IReadOnlyList<Transfer>> ListForUserAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await context.Transfers
            .AsNoTracking()
            .Where(transfer => context.Accounts.Any(account =>
                account.Id == transfer.SourceAccountId
                && context.Customers.Any(customer =>
                    customer.Id == account.CustomerId && customer.UserId == userId)))
            .OrderBy(transfer => transfer.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Transfer transfer, CancellationToken cancellationToken = default)
    {
        await context.Transfers.AddAsync(transfer, cancellationToken);
    }
}
