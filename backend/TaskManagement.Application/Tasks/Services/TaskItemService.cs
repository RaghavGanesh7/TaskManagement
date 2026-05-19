namespace TaskManagement.Application.Tasks.Services;

using TaskManagement.Application.Tasks.Dtos;
using TaskManagement.Application.Tasks.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

public sealed class TaskItemService(ITaskItemRepository repository) : ITaskItemService
{
    public async Task<IEnumerable<TaskResponse>> GetAllAsync(
        TaskItemStatus? status,
        TaskPriority? priority,
        CancellationToken cancellationToken = default)
    {
        var tasks = await repository.GetAllAsync(status, priority, cancellationToken);
        return tasks.Select(ToResponse);
    }

    public async Task<TaskResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Task with id {id} was not found.");

        return ToResponse(task);
    }

    public async Task<TaskResponse> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var task = new TaskItem(
            request.Title,
            request.Description ?? string.Empty,
            request.Status,
            request.Priority,
            request.AssignedTo ?? string.Empty,
            DateTimeOffset.UtcNow);

        var created = await repository.AddAsync(task, cancellationToken);
        return ToResponse(created);
    }

    public async Task<TaskResponse> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var task = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Task with id {id} was not found.");

        task.UpdateDetails(request.Title, request.Description, request.AssignedTo);
        task.ChangeStatus(request.Status);
        task.ChangePriority(request.Priority);

        await repository.UpdateAsync(task, cancellationToken);
        return ToResponse(task);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Task with id {id} was not found.");

        task.SoftDelete();
        await repository.UpdateAsync(task, cancellationToken);
    }

    public Task<IEnumerable<TaskSummary>> GetSummaryAsync(CancellationToken cancellationToken = default)
        => repository.GetSummaryAsync(cancellationToken);

    private static TaskResponse ToResponse(TaskItem task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.Status,
        task.Priority,
        task.AssignedTo,
        task.CreatedDate,
        task.ModifiedDate,
        task.IsDeleted);
}
