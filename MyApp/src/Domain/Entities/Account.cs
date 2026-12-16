using MiniBank.Domain.Enums;
using MiniBank.Domain.Exceptions;
using MiniBank.Domain.ValueObjects;

namespace MiniBank.Domain.Entities;

public class Account
{
    private readonly List<Transaction> _transactions = [];

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string Iban { get; private set; } = null!;
    public decimal Balance { get; private set; }
    public AccountStatus Status { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    public DateTime CreatedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }
    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

    private Account() { }

    public static Account Open(Customer customer, string iban)
    {
        ArgumentNullException.ThrowIfNull(customer);

        if (!customer.IsAdult)
            throw new UnderageCustomerException();

        if (string.IsNullOrWhiteSpace(iban))
            throw new InvalidAccountException("L'IBAN du compte est obligatoire.");
        //supprimer les espaces et mettre en majuscule pour normaliser l'IBAN
        var normalizedIban = iban.Replace(" ", "").ToUpperInvariant();

        return new Account
        {
            Id = Guid.NewGuid(),
            CustomerId = customer.Id,
            Iban = normalizedIban,
            Balance = 0m,
            Status = AccountStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Deposit(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        EnsureCanOperate();
        EnsureCanReceive(amount.Amount);
        var transaction = Transaction.Create(Id, TransactionType.Deposit, amount.Amount);
        _transactions.EnsureCapacity(_transactions.Count + 1);

        Balance += amount.Amount;
        _transactions.Add(transaction);
    }

    public void Withdraw(Money amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        EnsureCanOperate();
        EnsureCanWithdraw(amount.Amount);
        var transaction = Transaction.Create(Id, TransactionType.Withdrawal, amount.Amount);
        _transactions.EnsureCapacity(_transactions.Count + 1);

        Balance -= amount.Amount;
        _transactions.Add(transaction);
    }

    public void Freeze()
    {
        if (Status == AccountStatus.Closed)
            throw new AccountClosedException();

        Status = AccountStatus.Frozen;
    }

    public void Unfreeze()
    {
        if (Status != AccountStatus.Frozen)
            throw new InvalidAccountStateException("Seul un compte gelé peut être réactivé.");

        Status = AccountStatus.Active;
    }

    public void Close()
    {
        if (Status == AccountStatus.Closed)
            throw new AccountClosedException();

        if (Balance != 0m)
            throw new AccountNotEmptyException();

        Status = AccountStatus.Closed;
        ClosedAt = DateTime.UtcNow;
    }

    internal void EnsureCanOperate()
    {
        if (Status == AccountStatus.Frozen)
            throw new AccountFrozenException();

        if (Status == AccountStatus.Closed)
            throw new AccountClosedException();
    }

    internal void EnsureCanWithdraw(decimal amount)
    {
        if (Balance < amount)
            throw new InsufficientFundsException();
    }

    internal void EnsureCanReceive(decimal amount)
    {
        if (Balance > decimal.MaxValue - amount)
            throw new InvalidAmountException("Le solde maximal du compte serait dépassé.");
    }

    internal void PrepareForTransfer()
    {
        _transactions.EnsureCapacity(_transactions.Count + 1);
    }

    internal void ApplyTransferDebit(decimal amount, Transaction transaction)
    {
        Balance -= amount;
        _transactions.Add(transaction);
    }

    internal void ApplyTransferCredit(decimal amount, Transaction transaction)
    {
        Balance += amount;
        _transactions.Add(transaction);
    }
}