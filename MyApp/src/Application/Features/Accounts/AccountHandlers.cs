using MiniBank.Application.Abstractions.Persistence;
using MiniBank.Application.Abstractions.Services;
using MiniBank.Application.DTOs;
using MiniBank.Application.Exceptions;
using MiniBank.Domain.Entities;

namespace MiniBank.Application.Features.Accounts;

public sealed record OpenAccountCommand(string Iban);

public sealed class OpenAccountHandler(
    ICustomerRepository customerRepository,
    IAccountRepository accountRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork)
{
    public async Task<AccountDto> HandleAsync(
        OpenAccountCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        var userId = CurrentUserId.Require(currentUserService);
        var customer = await customerRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new CustomerNotFoundException();
        var account = Account.Open(customer, command.Iban);

        await accountRepository.AddAsync(account, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return AccountDto.From(account);
    }
}

public sealed record GetAccountQuery(Guid AccountId);

public sealed class GetAccountHandler(IAccountRepository accountRepository, ICurrentUserService currentUserService)
{
    public async Task<AccountDto> HandleAsync(
        GetAccountQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var userId = CurrentUserId.Require(currentUserService);
        var account = await accountRepository.GetByIdForUserAsync(query.AccountId, userId, cancellationToken)
            ?? throw new AccountNotFoundException(query.AccountId);

        return AccountDto.From(account);
    }
}

public sealed class ListAccountsHandler(IAccountRepository accountRepository, ICurrentUserService currentUserService)
{
    public async Task<IReadOnlyList<AccountDto>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var userId = CurrentUserId.Require(currentUserService);
        var accounts = await accountRepository.ListForUserAsync(userId, cancellationToken);
        return accounts.Select(AccountDto.From).ToArray();
    }
}

public sealed record FreezeAccountCommand(Guid AccountId);
public sealed record UnfreezeAccountCommand(Guid AccountId);
public sealed record CloseAccountCommand(Guid AccountId);

public sealed class FreezeAccountHandler(
    IAccountRepository accountRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork)
{
    public async Task<AccountDto> HandleAsync(FreezeAccountCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        var account = await FindAccountAsync(command.AccountId, cancellationToken);
        account.Freeze();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return AccountDto.From(account);
    }

    private async Task<Account> FindAccountAsync(Guid accountId, CancellationToken cancellationToken)
    {
        var userId = CurrentUserId.Require(currentUserService);
        return await accountRepository.GetByIdForUserAsync(accountId, userId, cancellationToken)
            ?? throw new AccountNotFoundException(accountId);
    }
}

public sealed class UnfreezeAccountHandler(
    IAccountRepository accountRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork)
{
    public async Task<AccountDto> HandleAsync(UnfreezeAccountCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        var userId = CurrentUserId.Require(currentUserService);
        var account = await accountRepository.GetByIdForUserAsync(command.AccountId, userId, cancellationToken)
            ?? throw new AccountNotFoundException(command.AccountId);
        account.Unfreeze();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return AccountDto.From(account);
    }
}

public sealed class CloseAccountHandler(
    IAccountRepository accountRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork)
{
    public async Task<AccountDto> HandleAsync(CloseAccountCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        var userId = CurrentUserId.Require(currentUserService);
        var account = await accountRepository.GetByIdForUserAsync(command.AccountId, userId, cancellationToken)
            ?? throw new AccountNotFoundException(command.AccountId);
        account.Close();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return AccountDto.From(account);
    }
}
