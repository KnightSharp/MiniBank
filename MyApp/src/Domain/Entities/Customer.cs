using MiniBank.Domain.Exceptions;
using System.ComponentModel.DataAnnotations;

namespace MiniBank.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string UserId { get; private set; } = null!;
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public DateOnly DateOfBirth { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Customer() { }

    public static Customer Create(string userId, string firstName, string lastName, string email, DateOnly dateOfBirth)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new InvalidCustomerException("L'identifiant de l'utilisateur est obligatoire.");

        if (string.IsNullOrWhiteSpace(firstName))
            throw new InvalidCustomerException("Le prénom du client est obligatoire.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new InvalidCustomerException("Le nom du client est obligatoire.");

        // Vérification de l'adresse e-mail
        var normalizedEmail = email?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedEmail) || !new EmailAddressAttribute().IsValid(normalizedEmail))
            throw new InvalidCustomerException("L'adresse e-mail du client est invalide.");

        if (dateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new InvalidCustomerException("La date de naissance ne peut pas être dans le futur.");

        return new Customer
        {
            Id = Guid.NewGuid(),
            UserId = userId.Trim(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            Email = normalizedEmail,
            DateOfBirth = dateOfBirth,
            CreatedAt = DateTime.UtcNow
        };
    }

    public bool IsAdult => IsAdultOn(DateOnly.FromDateTime(DateTime.UtcNow));

    public bool IsAdultOn(DateOnly date)
    {
        var eighteenthBirthday = DateOfBirth.AddYears(18);
        return date >= eighteenthBirthday;
    }
}
