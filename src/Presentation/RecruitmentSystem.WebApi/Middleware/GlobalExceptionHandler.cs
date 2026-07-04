using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RecruitmentSystem.Domain.Exceptions;
using ValidationException = RecruitmentSystem.Domain.Exceptions.ValidationException;

namespace RecruitmentSystem.WebApi.Middleware;

/// <summary>
/// Central place where every unhandled exception in the pipeline is translated
/// into a consistent RFC 7807 ProblemDetails response.
/// </summary>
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
        var (statusCode, title) = MapException(exception);

        _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Detail = exception.Message,
            Instance = httpContext.Request.Path,
            Type = $"https://httpstatuses.io/{(int)statusCode}"
        };

        if (exception is ValidationException validationException)
        {
            problemDetails.Extensions["errors"] = validationException.Errors;
        }

        httpContext.Response.StatusCode = (int)statusCode;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static (HttpStatusCode StatusCode, string Title) MapException(Exception exception) => exception switch
    {
        NotFoundException => (HttpStatusCode.NotFound, "Resource not found"),
        ValidationException => (HttpStatusCode.BadRequest, "Validation failure"),
        BadRequestException => (HttpStatusCode.BadRequest, "Bad request"),
        ForbiddenAccessException => (HttpStatusCode.Forbidden, "Forbidden"),
        UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Unauthorized"),
        _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred")
    };
}
