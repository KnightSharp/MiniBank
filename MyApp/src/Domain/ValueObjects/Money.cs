using System;
using MiniBank.Domain.Exceptions;

namespace MiniBank.Domain.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }

    private Money(decimal amount)
    {
        Amount = amount;
    }

    public static Money Of(decimal amount)
    {
        if (amount <= 0)
            throw new InvalidAmountException("Le montant doit être strictement positif.");

        if (decimal.Round(amount, 2) != amount)
            throw new InvalidAmountException("Le montant ne peut pas avoir plus de 2 décimales.");

        return new Money(amount);
    }
}
