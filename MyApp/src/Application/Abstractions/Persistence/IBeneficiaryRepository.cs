using MiniBank.Domain.Entities;

namespace MiniBank.Application.Abstractions.Persistence;

public interface IBeneficiaryRepository
{
    Task<Beneficiary?> GetByIdForUserAsync(Guid id, string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Beneficiary>> ListForUserAsync(string userId, CancellationToken cancellationToken = default);
    Task AddAsync(Beneficiary beneficiary, CancellationToken cancellationToken = default);
}
