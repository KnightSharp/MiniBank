using MiniBank.Domain.Entities;

namespace MiniBank.Application.Abstractions.Persistence;

public interface ITransferRepository
{
    Task<Transfer?> GetByIdForUserAsync(Guid id, string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transfer>> ListForUserAsync(string userId, CancellationToken cancellationToken = default);
    Task AddAsync(Transfer transfer, CancellationToken cancellationToken = default);
}
