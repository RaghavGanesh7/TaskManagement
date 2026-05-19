namespace TaskManagement.Application.Tasks.Dtos;

using TaskManagement.Domain.Enums;

public sealed record TaskResponse(
    int Id,
    string Title,
    string Description,
    TaskItemStatus Status,
    TaskPriority Priority,
    string AssignedTo,
    DateTimeOffset CreatedDate,
    DateTimeOffset ModifiedDate,
    bool IsDeleted);
