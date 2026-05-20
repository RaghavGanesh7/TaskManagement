using TaskManagement.Application.Tasks.Dtos;
using TaskManagement.Domain.Enums;
namespace TaskManagement.Api.Tests.TestHelpers;

internal static class TaskTestData
{
    internal static TaskResponse SampleTask(int id = 1) =>
        new(
            Id: id,
            Title: "Test",
            Description: "Desc",
            Status: TaskItemStatus.ToDo,
            Priority: TaskPriority.Medium,
            AssignedTo: "alice",
            CreatedDate: DateTimeOffset.UtcNow,
            ModifiedDate: DateTimeOffset.UtcNow,
            IsDeleted: false);
}