using MiniBank.Domain.Entities;

namespace MiniBank.Application.Abstractions.Persistence;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Account?> GetByIdForUserAsync(Guid id, string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Account>> ListForUserAsync(string userId, CancellationToken cancellationToken = default);
    Task AddAsync(Account account, CancellationToken cancellationToken = default);
}
