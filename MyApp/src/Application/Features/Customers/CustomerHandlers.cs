using MiniBank.Application.Abstractions.Persistence;
using MiniBank.Application.Abstractions.Services;
using MiniBank.Application.DTOs;
using MiniBank.Application.Exceptions;
using MiniBank.Domain.Entities;

namespace MiniBank.Application.Features.Customers;

public sealed record RegisterCustomerCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    DateOnly DateOfBirth);

public sealed class RegisterCustomerHandler(
    IIdentityService identityService,
    ICustomerRepository customerRepository,
    IUnitOfWork unitOfWork)
{
    public async Task<CustomerDto> HandleAsync(
        RegisterCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var userId = Guid.NewGuid().ToString();
        var customer = Customer.Create(
            userId,
            command.FirstName,
            command.LastName,
            command.Email,
            command.DateOfBirth);

        await identityService.CreateUserAsync(userId, customer.Email, command.Password, cancellationToken);
        await customerRepository.AddAsync(customer, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return CustomerDto.From(customer);
    }
}

public sealed record AuthenticateCustomerCommand(string Email, string Password);

public sealed class AuthenticateCustomerHandler(IIdentityService identityService)
{
    public Task<AuthenticationDto> HandleAsync(
        AuthenticateCustomerCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        return identityService.AuthenticateAsync(command.Email, command.Password, cancellationToken);
    }
}

public sealed class GetMyCustomerProfileHandler(
    ICustomerRepository customerRepository,
    ICurrentUserService currentUserService)
{
    public async Task<CustomerDto> HandleAsync(CancellationToken cancellationToken = default)
    {
        var userId = CurrentUserId.Require(currentUserService);
        var customer = await customerRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new CustomerNotFoundException();

        return CustomerDto.From(customer);
    }
}
