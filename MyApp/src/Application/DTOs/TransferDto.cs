using MiniBank.Domain.Entities;
using MiniBank.Domain.Enums;

namespace MiniBank.Application.DTOs;

public sealed record TransferDto(
    Guid Id,
    Guid SourceAccountId,
    Guid DestinationAccountId,
    decimal Amount,
    TransferStatus Status,
    DateTime CreatedAt)
{
    public static TransferDto From(Transfer transfer) => new(
        transfer.Id,
        transfer.SourceAccountId,
        transfer.DestinationAccountId,
        transfer.Amount,
        transfer.Status,
        transfer.CreatedAt);
}
