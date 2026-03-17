using System.Diagnostics;
using FluentValidation;
using RiskConsulting.Application.Common.Models;
using RiskConsulting.Domain.Exceptions;

namespace RiskConsulting.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate                          _next;
    private readonly ILogger<ExceptionHandlingMiddleware>    _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
            var path    = context.Request.Path;
            var user    = context.User.FindFirst("sub")?.Value ?? "anonymous";

            _logger.LogError(ex,
                "Unhandled exception — TraceId: {TraceId} | Path: {Path} | User: {User}",
                traceId, path, user);

            var (statusCode, errorCode, message, validationErrors) = ex switch
            {
                ValidationException ve => (
                    StatusCodes.Status422UnprocessableEntity,
                    "VALIDATION_ERROR",
                    "One or more validation errors occurred.",
                    (IDictionary<string, string[]>?)ve.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(e => e.ErrorMessage).ToArray())),

                NotFoundException nfe => (
                    StatusCodes.Status404NotFound,
                    nfe.ErrorCode,
                    nfe.Message,
                    (IDictionary<string, string[]>?)null),

                EstadoInvalidoException eie => (
                    StatusCodes.Status409Conflict,
                    "ESTADO_INVALIDO",
                    eie.Message,
                    (IDictionary<string, string[]>?)null),

                DocumentoDuplicadoException dde => (
                    StatusCodes.Status409Conflict,
                    "DOCUMENTO_DUPLICADO",
                    dde.Message,
                    (IDictionary<string, string[]>?)null),

                AccesoNoAutorizadoException ane => (
                    StatusCodes.Status403Forbidden,
                    "FORBIDDEN",
                    ane.Message,
                    (IDictionary<string, string[]>?)null),

                ExternalServiceException ese => (
                    StatusCodes.Status502BadGateway,
                    ese.ErrorCode,
                    ese.Message,
                    (IDictionary<string, string[]>?)null),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "INTERNAL_ERROR",
                    "Ocurrió un error inesperado. Por favor contacte al administrador.",
                    (IDictionary<string, string[]>?)null)
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode  = statusCode;

            var response = validationErrors is not null
                ? new ApiResponse<object>
                {
                    Success = false,
                    TraceId = traceId,
                    Error   = new ApiError
                    {
                        Code             = "VALIDATION_ERROR",
                        Message          = "One or more validation errors occurred.",
                        ValidationErrors = validationErrors
                    }
                }
                : new ApiResponse<object>
                {
                    Success = false,
                    TraceId = traceId,
                    Error   = new ApiError { Code = errorCode, Message = message }
                };

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
