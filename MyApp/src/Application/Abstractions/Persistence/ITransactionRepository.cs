using MiniBank.Domain.Entities;

namespace MiniBank.Application.Abstractions.Persistence;

public interface ITransactionRepository
{
    Task<IReadOnlyList<Transaction>> ListForAccountAsync(Guid accountId, CancellationToken cancellationToken = default);
}
