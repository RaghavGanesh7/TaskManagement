namespace TaskManagement.Api.ErrorHandling;

public sealed record ErrorResponse(
    int Status,
    string Title,
    string Detail,
    string? TraceId = null
);
