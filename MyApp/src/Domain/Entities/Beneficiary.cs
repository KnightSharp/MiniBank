using MiniBank.Domain.Exceptions;

namespace MiniBank.Domain.Entities;

public class Beneficiary
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string Name { get; private set; } = null!;
    public string Iban { get; private set; } = null!;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Beneficiary() { }

    public static Beneficiary Create(Guid customerId, string name, string iban)
    {
        if (customerId == Guid.Empty)
            throw new InvalidBeneficiaryException("Le bénéficiaire doit être associé à un client.");

        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidBeneficiaryException("Le nom du bénéficiaire est obligatoire.");

        if (string.IsNullOrWhiteSpace(iban))
            throw new InvalidBeneficiaryException("L'IBAN du bénéficiaire est obligatoire.");

        return new Beneficiary
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Name = name.Trim(),
            Iban = iban.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
