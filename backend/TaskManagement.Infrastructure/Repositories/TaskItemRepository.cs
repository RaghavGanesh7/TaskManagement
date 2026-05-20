using System.Data;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Tasks.Dtos;
using TaskManagement.Application.Tasks.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

public sealed class TaskItemRepository(TaskManagementDbContext dbContext) : ITaskItemRepository
{
    public async Task<IEnumerable<TaskItem>> GetAllAsync(
        TaskItemStatus? status,
        TaskPriority? priority,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TaskItem> query = dbContext.TaskItems.AsNoTracking().Where(task => !task.IsDeleted);

        if (status.HasValue)
        {
            query = query.Where(task => task.Status == status.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(task => task.Priority == priority.Value);
        }

        return await query
            .OrderByDescending(task => task.Priority)
            .ThenBy(task => task.Status)
            .ThenByDescending(task => task.CreatedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.TaskItems
            .FirstOrDefaultAsync(
                task => task.Id == id && !task.IsDeleted,
                cancellationToken);
    }

    public async Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        dbContext.TaskItems.Add(task);
        await dbContext.SaveChangesAsync(cancellationToken);

        return task;
    }

    public async Task UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        //dbContext.TaskItems.Update(task); Uncomment if you want to use the Update method, but it's not necessary if the task is already being tracked by the context.
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<TaskSummary>> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                CASE [Status]
                    WHEN 1 THEN 'ToDo'
                    WHEN 2 THEN 'InProgress'
                    WHEN 3 THEN 'Done'
                END AS [Status],
                CASE [Priority]
                    WHEN 1 THEN 'Low'
                    WHEN 2 THEN 'Medium'
                    WHEN 3 THEN 'High'
                    WHEN 4 THEN 'Critical'
                END AS [Priority],
                COUNT(*) AS [Count]
            FROM [TaskItems]
            WHERE [IsDeleted] = 0
            GROUP BY [Status], [Priority]
            ORDER BY [Status], [Priority];
            """;

        var summaries = new List<TaskSummary>();
        var connection = dbContext.Database.GetDbConnection();
        var shouldCloseConnection = connection.State != ConnectionState.Open;

        if (shouldCloseConnection)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = sql;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                summaries.Add(new TaskSummary(
                    reader.GetString(0),
                    reader.GetString(1),
                    reader.GetInt32(2)));
            }

            return summaries;
        }
        finally
        {
            if (shouldCloseConnection)
            {
                await connection.CloseAsync();
            }
        }
    }
}
