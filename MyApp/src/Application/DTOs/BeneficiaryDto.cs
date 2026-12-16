using MiniBank.Domain.Entities;

namespace MiniBank.Application.DTOs;

public sealed record BeneficiaryDto(
    Guid Id,
    Guid CustomerId,
    string Name,
    string Iban,
    bool IsActive,
    DateTime CreatedAt)
{
    public static BeneficiaryDto From(Beneficiary beneficiary) => new(
        beneficiary.Id,
        beneficiary.CustomerId,
        beneficiary.Name,
        beneficiary.Iban,
        beneficiary.IsActive,
        beneficiary.CreatedAt);
}
