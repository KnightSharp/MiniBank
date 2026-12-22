using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniBank.Application.Features.Transfers;

namespace MiniBank.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/transfers")]
public sealed class TransfersController(
    CreateTransferHandler createTransfer,
    GetTransferHandler getTransfer,
    ListTransfersHandler listTransfers) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateTransferRequest request,
        CancellationToken cancellationToken)
    {
        var transfer = await createTransfer.HandleAsync(
            new CreateTransferCommand(request.SourceAccountId, request.DestinationAccountId, request.Amount),
            cancellationToken);

        return Ok(transfer);
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        return Ok(await listTransfers.HandleAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await getTransfer.HandleAsync(new GetTransferQuery(id), cancellationToken));
    }
}

public sealed record CreateTransferRequest(Guid SourceAccountId, Guid DestinationAccountId, decimal Amount);
