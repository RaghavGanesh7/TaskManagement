namespace TaskManagement.Application.Tasks.Interfaces;

using TaskManagement.Application.Tasks.Dtos;
using TaskManagement.Domain.Enums;

public interface ITaskItemService
{
    Task<IEnumerable<TaskResponse>> GetAllAsync(TaskItemStatus? status, TaskPriority? priority, CancellationToken cancellationToken = default);
    Task<TaskResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TaskResponse> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default);
    Task<TaskResponse> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskSummary>> GetSummaryAsync(CancellationToken cancellationToken = default);
}
