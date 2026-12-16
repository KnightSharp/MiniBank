using MiniBank.Domain.Enums;
using MiniBank.Domain.Exceptions;

namespace MiniBank.Domain.Entities;

public class Transaction
{
    public Guid Id { get; private set; }
    public Guid AccountId { get; private set; }
    public Guid? TransferId { get; private set; }
    public TransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Transaction() { }

    internal static Transaction Create(Guid accountId, TransactionType type, decimal amount, Guid? transferId = null)
    {
        if (amount <= 0m)
            throw new InvalidAmountException("Le montant de l'opération doit être strictement positif.");

        return new Transaction
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            TransferId = transferId,
            Type = type,
            Amount = amount,
            CreatedAt = DateTime.UtcNow
        };
    }
}
