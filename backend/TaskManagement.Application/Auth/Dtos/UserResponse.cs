namespace TaskManagement.Application.Auth.Dtos;

public sealed record UserResponse(
    int            Id,
    string         Email,
    string         DisplayName,
    DateTimeOffset CreatedDate,
    bool           IsActive
);
