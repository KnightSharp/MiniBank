using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniBank.Application.Features.Customers;

namespace MiniBank.Api.Controllers;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController(
    RegisterCustomerHandler registerCustomer,
    AuthenticateCustomerHandler authenticateCustomer,
    GetMyCustomerProfileHandler getMyCustomerProfile) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = await registerCustomer.HandleAsync(
            new RegisterCustomerCommand(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Password,
                request.DateOfBirth),
            cancellationToken);

        return Ok(customer);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var authentication = await authenticateCustomer.HandleAsync(
            new AuthenticateCustomerCommand(request.Email, request.Password),
            cancellationToken);

        return Ok(authentication);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken)
    {
        var customer = await getMyCustomerProfile.HandleAsync(cancellationToken);
        return Ok(customer);
    }
}

public sealed record RegisterCustomerRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    DateOnly DateOfBirth);

public sealed record LoginRequest(string Email, string Password);
