namespace MiniBank.Application.Abstractions.Persistence;

public interface IUnitOfWork
{
    /// <summary>
    /// Persists all changes tracked by the repositories as one atomic unit.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
