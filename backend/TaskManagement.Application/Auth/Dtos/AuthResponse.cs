namespace TaskManagement.Application.Auth.Dtos;

public sealed record AuthResponse(
    string         Token,
    string         Email,
    string         DisplayName,
    DateTimeOffset ExpiresAt
);
