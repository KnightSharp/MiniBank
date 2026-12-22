using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniBank.Application.Features.Beneficiaries;

namespace MiniBank.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/beneficiaries")]
public sealed class BeneficiariesController(
    AddBeneficiaryHandler addBeneficiary,
    ListBeneficiariesHandler listBeneficiaries,
    DeactivateBeneficiaryHandler deactivateBeneficiary) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Add(
        AddBeneficiaryRequest request,
        CancellationToken cancellationToken)
    {
        var beneficiary = await addBeneficiary.HandleAsync(
            new AddBeneficiaryCommand(request.Name, request.Iban),
            cancellationToken);

        return Ok(beneficiary);
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        return Ok(await listBeneficiaries.HandleAsync(cancellationToken));
    }

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await deactivateBeneficiary.HandleAsync(
            new DeactivateBeneficiaryCommand(id),
            cancellationToken));
    }
}

public sealed record AddBeneficiaryRequest(string Name, string Iban);
