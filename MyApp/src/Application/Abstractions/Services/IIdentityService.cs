using MiniBank.Application.DTOs;

namespace MiniBank.Application.Abstractions.Services;

public interface IIdentityService
{
    Task CreateUserAsync(string userId, string email, string password, CancellationToken cancellationToken = default);
    Task<AuthenticationDto> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default);
}
