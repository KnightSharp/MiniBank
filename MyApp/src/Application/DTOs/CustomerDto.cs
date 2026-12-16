using MiniBank.Domain.Entities;

namespace MiniBank.Application.DTOs;

public sealed record CustomerDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    DateOnly DateOfBirth,
    DateTime CreatedAt)
{
    public static CustomerDto From(Customer customer) => new(
        customer.Id,
        customer.FirstName,
        customer.LastName,
        customer.Email,
        customer.DateOfBirth,
        customer.CreatedAt);
}
