using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniBank.Application.Features.Accounts;
using MiniBank.Application.Features.Transactions;

namespace MiniBank.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/accounts")]
public sealed class AccountsController(
    OpenAccountHandler openAccount,
    GetAccountHandler getAccount,
    ListAccountsHandler listAccounts,
    FreezeAccountHandler freezeAccount,
    UnfreezeAccountHandler unfreezeAccount,
    CloseAccountHandler closeAccount,
    DepositHandler deposit,
    WithdrawHandler withdraw,
    GetAccountTransactionsHandler getTransactions) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Open(OpenAccountRequest request, CancellationToken cancellationToken)
    {
        var account = await openAccount.HandleAsync(new OpenAccountCommand(request.Iban), cancellationToken);
        return Ok(account);
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        return Ok(await listAccounts.HandleAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await getAccount.HandleAsync(new GetAccountQuery(id), cancellationToken));
    }

    [HttpPost("{id:guid}/freeze")]
    public async Task<IActionResult> Freeze(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await freezeAccount.HandleAsync(new FreezeAccountCommand(id), cancellationToken));
    }

    [HttpPost("{id:guid}/unfreeze")]
    public async Task<IActionResult> Unfreeze(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await unfreezeAccount.HandleAsync(new UnfreezeAccountCommand(id), cancellationToken));
    }

    [HttpPost("{id:guid}/close")]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await closeAccount.HandleAsync(new CloseAccountCommand(id), cancellationToken));
    }

    [HttpPost("{id:guid}/deposit")]
    public async Task<IActionResult> Deposit(
        Guid id,
        AmountRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await deposit.HandleAsync(new DepositCommand(id, request.Amount), cancellationToken));
    }

    [HttpPost("{id:guid}/withdraw")]
    public async Task<IActionResult> Withdraw(
        Guid id,
        AmountRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await withdraw.HandleAsync(new WithdrawCommand(id, request.Amount), cancellationToken));
    }

    [HttpGet("{id:guid}/transactions")]
    public async Task<IActionResult> Transactions(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await getTransactions.HandleAsync(new GetAccountTransactionsQuery(id), cancellationToken));
    }
}

public sealed record OpenAccountRequest(string Iban);
public sealed record AmountRequest(decimal Amount);
