namespace TaskManagement.Application.Tasks.Dtos;

public sealed record TaskSummary(
    string Status,
    string Priority,
    int Count);
