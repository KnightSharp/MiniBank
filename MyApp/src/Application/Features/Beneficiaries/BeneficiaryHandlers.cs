using MiniBank.Application.Abstractions.Persistence;
using MiniBank.Application.Abstractions.Services;
using MiniBank.Application.DTOs;
using MiniBank.Application.Exceptions;
using MiniBank.Domain.Entities;

namespace MiniBank.Application.Features.Beneficiaries;

public sealed record AddBeneficiaryCommand(string Name, string Iban);
public sealed record DeactivateBeneficiaryCommand(Guid BeneficiaryId);

public sealed class AddBeneficiaryHandler(
    ICustomerRepository customerRepository,
    IBeneficiaryRepository beneficiaryRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork)
{
    public async Task<BeneficiaryDto> HandleAsync(
        AddBeneficiaryCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        var userId = CurrentUserId.Require(currentUserService);
        var customer = await customerRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new CustomerNotFoundException();
        var beneficiary = Beneficiary.Create(customer.Id, command.Name, command.Iban);

        await beneficiaryRepository.AddAsync(beneficiary, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return BeneficiaryDto.From(beneficiary);
    }
}

public sealed class ListBeneficiariesHandler(
    IBeneficiaryRepository beneficiaryRepository,
    ICurrentUserService currentUserService)
{
    public async Task<IReadOnlyList<BeneficiaryDto>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var userId = CurrentUserId.Require(currentUserService);
        var beneficiaries = await beneficiaryRepository.ListForUserAsync(userId, cancellationToken);
        return beneficiaries.Select(BeneficiaryDto.From).ToArray();
    }
}

public sealed class DeactivateBeneficiaryHandler(
    IBeneficiaryRepository beneficiaryRepository,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork)
{
    public async Task<BeneficiaryDto> HandleAsync(
        DeactivateBeneficiaryCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        var userId = CurrentUserId.Require(currentUserService);
        var beneficiary = await beneficiaryRepository.GetByIdForUserAsync(command.BeneficiaryId, userId, cancellationToken)
            ?? throw new BeneficiaryNotFoundException(command.BeneficiaryId);
        beneficiary.Deactivate();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return BeneficiaryDto.From(beneficiary);
    }
}
