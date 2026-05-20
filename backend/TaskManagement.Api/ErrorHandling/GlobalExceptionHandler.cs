using Microsoft.AspNetCore.Diagnostics;
using System.Net.Mime;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Api.ErrorHandling;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var (status, title) = exception switch
        {
            DomainValidationException => (StatusCodes.Status400BadRequest,          "Validation Error"),
            DomainException           => (StatusCodes.Status409Conflict,            "Domain Rule Violation"),
            ArgumentException         => (StatusCodes.Status400BadRequest,          "Bad Request"),
            KeyNotFoundException      => (StatusCodes.Status404NotFound,            "Not Found"),
            _                         => (StatusCodes.Status500InternalServerError, "Internal Server Error")
        };

        var detail = status < StatusCodes.Status500InternalServerError
            ? exception.Message
            : "An unexpected error occurred. Please try again later.";

        var response = new ErrorResponse(
            Status:  status,
            Title:   title,
            Detail:  detail,
            TraceId: httpContext.TraceIdentifier
        );

        httpContext.Response.StatusCode  = status;
        httpContext.Response.ContentType = MediaTypeNames.Application.Json;

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
        return true;
    }
}
