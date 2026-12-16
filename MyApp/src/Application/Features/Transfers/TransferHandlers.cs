using MiniBank.Application.Abstractions.Persistence;
using MiniBank.Application.Abstractions.Services;
using MiniBank.Application.DTOs;
using MiniBank.Application.Exceptions;
using MiniBank.Domain.Entities;
using MiniBank.Domain.ValueObjects;

namespace MiniBank.Application.Features.Transfers;

public sealed record CreateTransferCommand(Guid SourceAccountId, Guid DestinationAccountId, decimal Amount);
public sealed record GetTransferQuery(Guid TransferId);

public sealed class CreateTransferHandler(
    IAccountRepository accountRepository,
    ITransferRepository transferRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork)
{
    public async Task<TransferDto> HandleAsync(
        CreateTransferCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        var userId = CurrentUserId.Require(currentUserService);
        var source = await accountRepository.GetByIdForUserAsync(command.SourceAccountId, userId, cancellationToken)
            ?? throw new AccountNotFoundException(command.SourceAccountId);
        var destination = await accountRepository.GetByIdAsync(command.DestinationAccountId, cancellationToken)
            ?? throw new AccountNotFoundException(command.DestinationAccountId);

        var transfer = Transfer.Execute(source, destination, Money.Of(command.Amount));
        await transferRepository.AddAsync(transfer, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return TransferDto.From(transfer);
    }
}

public sealed class GetTransferHandler(
    ITransferRepository transferRepository,
    ICurrentUserService currentUserService)
{
    public async Task<TransferDto> HandleAsync(GetTransferQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var userId = CurrentUserId.Require(currentUserService);
        var transfer = await transferRepository.GetByIdForUserAsync(query.TransferId, userId, cancellationToken)
            ?? throw new TransferNotFoundException(query.TransferId);

        return TransferDto.From(transfer);
    }
}

public sealed class ListTransfersHandler(
    ITransferRepository transferRepository,
    ICurrentUserService currentUserService)
{
    public async Task<IReadOnlyList<TransferDto>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var userId = CurrentUserId.Require(currentUserService);
        var transfers = await transferRepository.ListForUserAsync(userId, cancellationToken);

        return transfers
            .OrderBy(transfer => transfer.CreatedAt)
            .Select(TransferDto.From)
            .ToArray();
    }
}
