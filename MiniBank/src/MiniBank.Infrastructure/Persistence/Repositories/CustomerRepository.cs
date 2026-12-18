using MiniBank.Application.Abstractions.Persistence;
using MiniBank.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MiniBank.Infrastructure.Persistence.Repositories;

public sealed class CustomerRepository(ApplicationDbContext context) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return context.Customers.SingleOrDefaultAsync(customer => customer.Id == id, cancellationToken);
    }

    public Task<Customer?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return context.Customers.SingleOrDefaultAsync(customer => customer.UserId == userId, cancellationToken);
    }

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        await context.Customers.AddAsync(customer, cancellationToken);
    }
}
