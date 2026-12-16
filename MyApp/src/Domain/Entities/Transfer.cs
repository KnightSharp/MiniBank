using MiniBank.Domain.Enums;
using MiniBank.Domain.Exceptions;
using MiniBank.Domain.ValueObjects;

namespace MiniBank.Domain.Entities;

public class Transfer
{
    public Guid Id { get; private set; }
    public Guid SourceAccountId { get; private set; }
    public Guid DestinationAccountId { get; private set; }
    public decimal Amount { get; private set; }
    public TransferStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Transfer() { }

    public static Transfer Execute(Account source, Account destination, Money amount)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(amount);

        if (source.Id == destination.Id)
            throw new InvalidTransferException("Un virement doit concerner deux comptes différents.");

        source.EnsureCanOperate();
        destination.EnsureCanOperate();
        source.EnsureCanWithdraw(amount.Amount);
        destination.EnsureCanReceive(amount.Amount);

        var transferId = Guid.NewGuid();
        var sourceTransaction = Transaction.Create(source.Id, TransactionType.TransferSent, amount.Amount, transferId);
        var destinationTransaction = Transaction.Create(destination.Id, TransactionType.TransferReceived, amount.Amount, transferId);
        var transfer = new Transfer
        {
            Id = transferId,
            SourceAccountId = source.Id,
            DestinationAccountId = destination.Id,
            Amount = amount.Amount,
            Status = TransferStatus.Completed,
            CreatedAt = DateTime.UtcNow
        };

        source.PrepareForTransfer();
        destination.PrepareForTransfer();
        source.ApplyTransferDebit(amount.Amount, sourceTransaction);
        destination.ApplyTransferCredit(amount.Amount, destinationTransaction);

        return transfer;
    }
}
