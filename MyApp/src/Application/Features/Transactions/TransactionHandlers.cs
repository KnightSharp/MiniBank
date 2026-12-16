using MiniBank.Application.Abstractions.Persistence;
using MiniBank.Application.Abstractions.Services;
using MiniBank.Application.DTOs;
using MiniBank.Application.Exceptions;
using MiniBank.Domain.ValueObjects;

namespace MiniBank.Application.Features.Transactions;

public sealed record DepositCommand(Guid AccountId, decimal Amount);
public sealed record WithdrawCommand(Guid AccountId, decimal Amount);
public sealed record GetAccountTransactionsQuery(Guid AccountId);

public sealed class DepositHandler(
    IAccountRepository accountRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork)
{
    public async Task<AccountDto> HandleAsync(DepositCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        var userId = CurrentUserId.Require(currentUserService);
        var account = await accountRepository.GetByIdForUserAsync(command.AccountId, userId, cancellationToken)
            ?? throw new AccountNotFoundException(command.AccountId);

        account.Deposit(Money.Of(command.Amount));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return AccountDto.From(account);
    }
}

public sealed class WithdrawHandler(
    IAccountRepository accountRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork)
{
    public async Task<AccountDto> HandleAsync(WithdrawCommand command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        var userId = CurrentUserId.Require(currentUserService);
        var account = await accountRepository.GetByIdForUserAsync(command.AccountId, userId, cancellationToken)
            ?? throw new AccountNotFoundException(command.AccountId);

        account.Withdraw(Money.Of(command.Amount));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return AccountDto.From(account);
    }
}

public sealed class GetAccountTransactionsHandler(
    IAccountRepository accountRepository,
    ITransactionRepository transactionRepository,
    ICurrentUserService currentUserService)
{
    public async Task<IReadOnlyList<TransactionDto>> HandleAsync(
        GetAccountTransactionsQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var userId = CurrentUserId.Require(currentUserService);
        var account = await accountRepository.GetByIdForUserAsync(query.AccountId, userId, cancellationToken)
            ?? throw new AccountNotFoundException(query.AccountId);
        var transactions = await transactionRepository.ListForAccountAsync(account.Id, cancellationToken);

        return transactions
            .OrderBy(transaction => transaction.CreatedAt)
            .Select(TransactionDto.From)
            .ToArray();
    }
}
