using System;
using System.Collections.Generic;
using System.Text;

namespace MiniBank.Domain.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}

public class InvalidAmountException : DomainException
{
    public InvalidAmountException(string message) : base(message) { }
}

public class InsufficientFundsException : DomainException
{
    public InsufficientFundsException()
        : base("Solde insuffisant pour effectuer cette opération.") { }
}

public class AccountFrozenException : DomainException
{
    public AccountFrozenException()
        : base("Le compte est gelé : aucune opération n'est autorisée.") { }
}

public class AccountClosedException : DomainException
{
    public AccountClosedException()
        : base("Le compte est clôturé : aucune opération n'est autorisée.") { }
}

public class AccountNotEmptyException : DomainException
{
    public AccountNotEmptyException()
        : base("Un compte ne peut être clôturé que si son solde est nul.") { }
}

public class UnderageCustomerException : DomainException
{
    public UnderageCustomerException()
        : base("Un client mineur ne peut pas ouvrir de compte.") { }
}

public class InvalidCustomerException : DomainException
{
    public InvalidCustomerException(string message) : base(message) { }
}

public class InvalidAccountException : DomainException
{
    public InvalidAccountException(string message) : base(message) { }
}

public class InvalidAccountStateException : DomainException
{
    public InvalidAccountStateException(string message) : base(message) { }
}

public class InvalidTransferException : DomainException
{
    public InvalidTransferException(string message) : base(message) { }
}

public class InvalidBeneficiaryException : DomainException
{
    public InvalidBeneficiaryException(string message) : base(message) { }
}

public class InvalidAuditLogException : DomainException
{
    public InvalidAuditLogException(string message) : base(message) { }
}
