using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MiniBank.Application.Abstractions.Services;
using MiniBank.Application.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace MiniBank.Infrastructure.Identity;

public sealed class IdentityService(
    UserManager<ApplicationUser> userManager,
    IConfiguration configuration) : IIdentityService
{
    public async Task CreateUserAsync(
        string userId,
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = email,
            Email = email
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Impossible de créer l'utilisateur : {string.Join("; ", result.Errors.Select(error => error.Description))}");
        }
    }

    public async Task<AuthenticationDto> AuthenticateAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await userManager.FindByEmailAsync(email);
        if (user is null || !await userManager.CheckPasswordAsync(user, password))
        {
            throw new UnauthorizedAccessException("Adresse e-mail ou mot de passe invalide.");
        }

        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("La configuration Jwt:Key est manquante.");
        if (Encoding.UTF8.GetByteCount(key) < 32)
        {
            throw new InvalidOperationException("La clé Jwt:Key doit contenir au moins 32 octets.");
        }

        var issuer = configuration["Jwt:Issuer"] ?? "MiniBank";
        var audience = configuration["Jwt:Audience"] ?? "MiniBank.Api";
        var expiresAt = DateTime.UtcNow.AddHours(1);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? email),
            new Claim(ClaimTypes.NameIdentifier, user.Id)
        };
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(issuer, audience, claims, expires: expiresAt, signingCredentials: credentials);

        return new AuthenticationDto(user.Id, new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
