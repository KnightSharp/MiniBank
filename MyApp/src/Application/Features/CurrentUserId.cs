using MiniBank.Application.Abstractions.Services;
using MiniBank.Application.Exceptions;

namespace MiniBank.Application.Features;

internal static class CurrentUserId
{
    public static string Require(ICurrentUserService currentUserService)
    {
        ArgumentNullException.ThrowIfNull(currentUserService);

        return string.IsNullOrWhiteSpace(currentUserService.UserId)
            ? throw new UnauthenticatedUserException()
            : currentUserService.UserId;
    }
}
