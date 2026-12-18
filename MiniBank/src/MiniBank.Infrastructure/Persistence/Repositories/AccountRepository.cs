using MiniBank.Application.Abstractions.Persistence;
using MiniBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MiniBank.Infrastructure.Persistence.Repositories;

public sealed class AccountRepository(ApplicationDbContext context) : IAccountRepository
{
    public Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Accounts
            .Include(account => account.Transactions)
            .SingleOrDefaultAsync(account => account.Id == id, cancellationToken);
    }

    public Task<Account?> GetByIdForUserAsync(
        Guid id,
        string userId,
        CancellationToken cancellationToken = default)
    {
        return context.Accounts
            .Include(account => account.Transactions)
            .SingleOrDefaultAsync(
                account => account.Id == id
                    && context.Customers.Any(customer =>
                        customer.Id == account.CustomerId && customer.UserId == userId),
                cancellationToken);
    }

    public async Task<IReadOnlyList<Account>> ListForUserAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await context.Accounts
            .AsNoTracking()
            .Where(account => context.Customers.Any(customer =>
                customer.Id == account.CustomerId && customer.UserId == userId))
            .OrderBy(account => account.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Account account, CancellationToken cancellationToken = default)
    {
        await context.Accounts.AddAsync(account, cancellationToken);
    }
}
