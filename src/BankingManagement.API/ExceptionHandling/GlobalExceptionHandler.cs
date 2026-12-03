
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BankingManagement.API.ExceptionHandling;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            ArgumentNullException =>
        (StatusCodes.Status400BadRequest,
         "Missing required value",
         "A required value was not provided."),

            ArgumentException =>
                (StatusCodes.Status400BadRequest,
                 "Invalid request",
                 "One or more request values are invalid."),

            InvalidOperationException =>
                (StatusCodes.Status409Conflict,
                 "Operation conflict",
                 "The requested operation cannot be completed in the current state."),

            _ =>
                (StatusCodes.Status500InternalServerError,
                 "Internal server error",
                 "An unexpected error occurred. Please try again later.")
        };

        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "An unexpected error occurred while processing {Path}",
                httpContext.Request.Path);
        }
        else
        {
            _logger.LogWarning(
                "Request failed with status {StatusCode}: {Message}",
                statusCode,
                exception.Message);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;

        await _problemDetailsService.WriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });

        return true;
    }
}
