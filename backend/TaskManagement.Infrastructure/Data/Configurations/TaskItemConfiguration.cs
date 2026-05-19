using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Infrastructure.Data.Configurations;
public sealed class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("TaskItems");
        builder.HasKey(task => task.Id);
        builder.Property(task => task.Id)
            .ValueGeneratedOnAdd();
        builder.Property(task => task.Title)
            .HasMaxLength(TaskItem.MaxTitleLength)
            .IsRequired();
        builder.Property(task => task.Description)
            .HasMaxLength(TaskItem.MaxDescriptionLength)
            .IsRequired();
        builder.Property(task => task.AssignedTo)
            .HasMaxLength(TaskItem.MaxAssignedToLength)
            .IsRequired();
        builder.Property(task => task.Status)
            .HasConversion<int>()
            .IsRequired();
        builder.Property(task => task.Priority)
            .HasConversion<int>()
            .IsRequired();
        builder.HasQueryFilter(task => !task.IsDeleted);
        builder.HasIndex(task => task.Priority);
        builder.HasIndex(task => task.IsDeleted);
        builder.HasIndex(task => new { task.Status, task.Priority });
        builder.HasData(
            CreateSeedTask(1, "Design task API", "Define REST endpoints for task management.", TaskItemStatus.ToDo, TaskPriority.High, "NFS", -10),
            CreateSeedTask(2, "Create domain model", "Create task entity and enums.", TaskItemStatus.Done, TaskPriority.High, "NFS", -9),
            CreateSeedTask(3, "Implement application service", "Add task use cases.", TaskItemStatus.Done, TaskPriority.Medium, "NFS", -8),
            CreateSeedTask(4, "Configure EF Core", "Add DbContext and entity mapping.", TaskItemStatus.InProgress, TaskPriority.High, "NFS", -7),
            CreateSeedTask(5, "Add SQL summary endpoint", "Return grouped task counts.", TaskItemStatus.ToDo, TaskPriority.Medium, "NFS", -6),
            CreateSeedTask(6, "Create React task list", "Display tasks in a table.", TaskItemStatus.ToDo, TaskPriority.Medium, "Frontend", -5),
            CreateSeedTask(7, "Add create task form", "Allow users to create tasks.", TaskItemStatus.ToDo, TaskPriority.Low, "Frontend", -4),
            CreateSeedTask(8, "Add status update UI", "Allow status changes from UI.", TaskItemStatus.ToDo, TaskPriority.Low, "Frontend", -3),
            CreateSeedTask(9, "Write README", "Document setup instructions.", TaskItemStatus.ToDo, TaskPriority.Medium, "NFS", -2),
            CreateSeedTask(10, "Final testing", "Verify API and UI flows.", TaskItemStatus.ToDo, TaskPriority.Critical, "NFS", -1));
    }
    private static object CreateSeedTask(
        int id,
        string title,
        string description,
        TaskItemStatus status,
        TaskPriority priority,
        string assignedTo,
        int daysFromSeedDate)
    {
        var date = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
            .AddDays(daysFromSeedDate);
        return new
        {
            Id = id,
            Title = title,
            Description = description,
            Status = status,
            Priority = priority,
            AssignedTo = assignedTo,
            CreatedDate = date,
            ModifiedDate = date,
            IsDeleted = false
        };
    }
}
