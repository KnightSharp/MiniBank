namespace MiniBank.Application.DTOs;

public sealed record AuthenticationDto(string UserId, string AccessToken, DateTime ExpiresAtUtc);
