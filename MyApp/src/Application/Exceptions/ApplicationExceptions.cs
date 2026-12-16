namespace MiniBank.Application.Exceptions;

public abstract class ApplicationExceptionBase : Exception
{
    protected ApplicationExceptionBase(string message) : base(message) { }
}

public sealed class CustomerNotFoundException : ApplicationExceptionBase
{
    public CustomerNotFoundException() : base("Le profil client est introuvable.") { }
}

public sealed class AccountNotFoundException : ApplicationExceptionBase
{
    public AccountNotFoundException(Guid accountId)
        : base($"Le compte '{accountId}' est introuvable.") { }
}

public sealed class TransferNotFoundException : ApplicationExceptionBase
{
    public TransferNotFoundException(Guid transferId)
        : base($"Le virement '{transferId}' est introuvable.") { }
}

public sealed class BeneficiaryNotFoundException : ApplicationExceptionBase
{
    public BeneficiaryNotFoundException(Guid beneficiaryId)
        : base($"Le bénéficiaire '{beneficiaryId}' est introuvable.") { }
}

public sealed class UnauthenticatedUserException : ApplicationExceptionBase
{
    public UnauthenticatedUserException()
        : base("Une authentification est requise pour effectuer cette opération.") { }
}
