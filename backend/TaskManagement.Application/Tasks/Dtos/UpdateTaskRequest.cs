namespace TaskManagement.Application.Tasks.Dtos;

using System.ComponentModel.DataAnnotations;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

public sealed record UpdateTaskRequest
{
    [Required]
    [MaxLength(TaskItem.MaxTitleLength)]
    public string Title { get; init; } = string.Empty;

    [MaxLength(TaskItem.MaxDescriptionLength)]
    public string? Description { get; init; }

    public TaskItemStatus Status { get; init; }

    public TaskPriority Priority { get; init; }

    [MaxLength(TaskItem.MaxAssignedToLength)]
    public string? AssignedTo { get; init; }
}
