using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Api.Tests.TestHelpers;

internal static class TaskEntityFactory
{
    internal static TaskItem Create(
        string title = "Test Task",
        string description = "",
        TaskItemStatus status = TaskItemStatus.ToDo,
        TaskPriority priority = TaskPriority.Medium,
        string assignedTo = "alice",
        DateTimeOffset? createdDate = null) =>
        new(title, description, status, priority, assignedTo, createdDate ?? DateTimeOffset.UtcNow);
}
