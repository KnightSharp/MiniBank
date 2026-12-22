using MiniBank.Application.Exceptions;
using MiniBank.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MiniBank.Api.Infrastructure;

public sealed class ApiExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted)
        {
            return false;
        }

        var (statusCode, title, detail) = exception switch
        {
            UnauthorizedAccessException or UnauthenticatedUserException =>
                (StatusCodes.Status401Unauthorized, "Non autorisé", "Authentification requise ou identifiants invalides."),
            CustomerNotFoundException or AccountNotFoundException or TransferNotFoundException or BeneficiaryNotFoundException =>
                (StatusCodes.Status404NotFound, "Ressource introuvable", exception.Message),
            DomainException =>
                (StatusCodes.Status400BadRequest, "Requête invalide", exception.Message),
            _ =>
                (StatusCodes.Status500InternalServerError, "Erreur interne", "Une erreur inattendue s'est produite.")
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Erreur non gérée pendant le traitement de {RequestPath}.", httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning(exception, "La requête {RequestPath} a échoué avec le statut {StatusCode}.", httpContext.Request.Path, statusCode);
        }

        httpContext.Response.StatusCode = statusCode;
        await problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            }
        });

        return true;
    }
}
