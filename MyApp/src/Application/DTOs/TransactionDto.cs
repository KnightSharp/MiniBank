using MiniBank.Domain.Entities;
using MiniBank.Domain.Enums;

namespace MiniBank.Application.DTOs;

public sealed record TransactionDto(
    Guid Id,
    Guid AccountId,
    Guid? TransferId,
    TransactionType Type,
    decimal Amount,
    DateTime CreatedAt)
{
    public static TransactionDto From(Transaction transaction) => new(
        transaction.Id,
        transaction.AccountId,
        transaction.TransferId,
        transaction.Type,
        transaction.Amount,
        transaction.CreatedAt);
}
