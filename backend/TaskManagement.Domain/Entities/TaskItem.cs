using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Entities;

public sealed class TaskItem
{
    public const int MaxTitleLength       = 200;
    public const int MaxDescriptionLength = 2000;
    public const int MaxAssignedToLength  = 256;

    // Required by EF Core for entity materialization.
    private TaskItem() { }

    public TaskItem(
        string title,
        string description,
        TaskItemStatus status,
        TaskPriority priority,
        string assignedTo,
        DateTimeOffset createdDate)
    {
        ValidateTitle(title);
        ValidateDescription(description);
        ValidateAssignedTo(assignedTo);
        ValidateStatus(status);
        ValidatePriority(priority);

        Title        = title.Trim();
        Description  = description.Trim();
        Status       = status;
        Priority     = priority;
        AssignedTo   = assignedTo.Trim();
        CreatedDate  = createdDate;
        ModifiedDate = createdDate;
        IsDeleted    = false;
    }

    public int            Id          { get; private set; }
    public string         Title       { get; private set; } = string.Empty;
    public string         Description { get; private set; } = string.Empty;
    public TaskItemStatus Status      { get; private set; }
    public TaskPriority   Priority    { get; private set; }
    public string         AssignedTo  { get; private set; } = string.Empty;
    public DateTimeOffset CreatedDate { get; private set; }
    public DateTimeOffset ModifiedDate { get; private set; }
    public bool           IsDeleted   { get; private set; }

    public bool IsCompleted => Status == TaskItemStatus.Done;
    public bool IsActive    => !IsDeleted;

    public void UpdateDetails(string title, string? description, string? assignedTo)
    {
        EnsureNotDeleted();
        ValidateTitle(title);
        ValidateDescription(description);
        ValidateAssignedTo(assignedTo);

        Title        = title.Trim();
        Description  = description?.Trim() ?? string.Empty;
        AssignedTo   = assignedTo?.Trim() ?? string.Empty;
        ModifiedDate = DateTimeOffset.UtcNow;
    }

    public void ChangeStatus(TaskItemStatus newStatus)
    {
        EnsureNotDeleted();
        ValidateStatus(newStatus);

        Status       = newStatus;
        ModifiedDate = DateTimeOffset.UtcNow;
    }

    public void ChangePriority(TaskPriority newPriority)
    {
        EnsureNotDeleted();
        ValidatePriority(newPriority);

        Priority     = newPriority;
        ModifiedDate = DateTimeOffset.UtcNow;
    }

    public void Reassign(string? assignedTo)
    {
        EnsureNotDeleted();
        ValidateAssignedTo(assignedTo);

        AssignedTo   = assignedTo?.Trim() ?? string.Empty;
        ModifiedDate = DateTimeOffset.UtcNow;
    }

    public void SoftDelete()
    {
        if (IsDeleted)
            throw new DomainException("Task is already deleted.");

        IsDeleted    = true;
        ModifiedDate = DateTimeOffset.UtcNow;
    }

    private void EnsureNotDeleted()
    {
        if (IsDeleted)
            throw new DomainException("Operation is not permitted on a deleted task.");
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainValidationException("Title is required.");

        if (title.Trim().Length > MaxTitleLength)
            throw new DomainValidationException(
                $"Title must not exceed {MaxTitleLength} characters.");
    }

    private static void ValidateDescription(string? description)
    {
        if (description is not null && description.Length > MaxDescriptionLength)
            throw new DomainValidationException(
                $"Description must not exceed {MaxDescriptionLength} characters.");
    }

    private static void ValidateAssignedTo(string? assignedTo)
    {
        if (assignedTo is not null && assignedTo.Trim().Length > MaxAssignedToLength)
            throw new DomainValidationException(
                $"AssignedTo must not exceed {MaxAssignedToLength} characters.");
    }

    private static void ValidateStatus(TaskItemStatus status)
    {
        if (!Enum.IsDefined(status))
            throw new DomainValidationException($"'{status}' is not a valid task status.");
    }

    private static void ValidatePriority(TaskPriority priority)
    {
        if (!Enum.IsDefined(priority))
            throw new DomainValidationException($"'{priority}' is not a valid task priority.");
    }
}
