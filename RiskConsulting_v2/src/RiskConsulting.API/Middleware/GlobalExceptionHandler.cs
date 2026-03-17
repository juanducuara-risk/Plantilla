using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RiskConsulting.Domain.Exceptions;

namespace RiskConsulting.API.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is ValidationException validationEx)
        {
            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

            var errors = validationEx.Errors
                .Select(e => new { e.PropertyName, e.ErrorMessage })
                .ToList();

            var validationProblem = new
            {
                Status = StatusCodes.Status400BadRequest,
                Title  = "Error de validación",
                Errors = errors
            };

            _logger.LogWarning("Validación fallida: {Errors}", errors);
            await httpContext.Response.WriteAsJsonAsync(validationProblem, cancellationToken);
            return true;
        }

        var (statusCode, title) = exception switch
        {
            AccesoNoAutorizadoException => (StatusCodes.Status401Unauthorized, "No autorizado"),
            NotFoundException           => (StatusCodes.Status404NotFound,     "Recurso no encontrado"),
            EstadoInvalidoException     => (StatusCodes.Status422UnprocessableEntity, "Estado inválido"),
            DocumentoDuplicadoException => (StatusCodes.Status409Conflict,     "Documento duplicado"),
            _                          => (StatusCodes.Status500InternalServerError, "Error interno del servidor")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
            _logger.LogError(exception, "Excepción no controlada: {Message}", exception.Message);
        else
            _logger.LogWarning("Excepción controlada [{StatusCode}]: {Message}", statusCode, exception.Message);

        httpContext.Response.StatusCode = statusCode;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title  = title,
            Detail = exception.Message
        };

        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
