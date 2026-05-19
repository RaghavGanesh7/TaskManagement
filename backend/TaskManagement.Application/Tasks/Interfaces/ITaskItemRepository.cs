namespace TaskManagement.Application.Tasks.Interfaces;

using TaskManagement.Application.Tasks.Dtos;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

public interface ITaskItemRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync(TaskItemStatus? status, TaskPriority? priority, CancellationToken cancellationToken = default);
    Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken = default);
    Task UpdateAsync(TaskItem task, CancellationToken cancellationToken = default);
    Task<IEnumerable<TaskSummary>> GetSummaryAsync(CancellationToken cancellationToken = default);
}
