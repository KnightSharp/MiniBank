using MiniBank.Domain.Entities;
using MiniBank.Domain.Enums;

namespace MiniBank.Application.DTOs;

public sealed record AccountDto(
    Guid Id,
    Guid CustomerId,
    string Iban,
    decimal Balance,
    AccountStatus Status,
    DateTime CreatedAt,
    DateTime? ClosedAt)
{
    public static AccountDto From(Account account) => new(
        account.Id,
        account.CustomerId,
        account.Iban,
        account.Balance,
        account.Status,
        account.CreatedAt,
        account.ClosedAt);
}
