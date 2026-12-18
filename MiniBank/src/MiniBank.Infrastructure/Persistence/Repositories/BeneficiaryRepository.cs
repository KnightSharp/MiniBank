using MiniBank.Application.Abstractions.Persistence;
using MiniBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MiniBank.Infrastructure.Persistence.Repositories;

public sealed class BeneficiaryRepository(ApplicationDbContext context) : IBeneficiaryRepository
{
    public Task<Beneficiary?> GetByIdForUserAsync(
        Guid id,
        string userId,
        CancellationToken cancellationToken = default)
    {
        return context.Beneficiaries.SingleOrDefaultAsync(
            beneficiary => beneficiary.Id == id
                && context.Customers.Any(customer =>
                    customer.Id == beneficiary.CustomerId && customer.UserId == userId),
            cancellationToken);
    }

    public async Task<IReadOnlyList<Beneficiary>> ListForUserAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await context.Beneficiaries
            .AsNoTracking()
            .Where(beneficiary => context.Customers.Any(customer =>
                customer.Id == beneficiary.CustomerId && customer.UserId == userId))
            .OrderBy(beneficiary => beneficiary.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Beneficiary beneficiary, CancellationToken cancellationToken = default)
    {
        await context.Beneficiaries.AddAsync(beneficiary, cancellationToken);
    }
}
