using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Tests.Entities;

[TestFixture]
public sealed class TaskItemTests
{
    private static readonly DateTimeOffset PastDate = new(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private static TaskItem CreateValidTask() =>
        new(
            title: "Test task",
            description: "Description",
            status: TaskItemStatus.ToDo,
            priority: TaskPriority.Medium,
            assignedTo: "alice",
            createdDate: PastDate);

    // ── Constructor: valid input ────────────────────────────────────────────

    [Test]
    public void Constructor_WithValidInput_SetsProperties()
    {
        var task = CreateValidTask();

        Assert.That(task.Title, Is.EqualTo("Test task"));
        Assert.That(task.IsDeleted, Is.False);
        Assert.That(task.IsActive, Is.True);
    }

    [Test]
    public void Constructor_TrimsWhitespace()
    {
        var task = new TaskItem("  My Task  ", "  desc  ", TaskItemStatus.ToDo, TaskPriority.Low, "  bob  ", PastDate);

        Assert.Multiple(() =>
        {
            Assert.That(task.Title, Is.EqualTo("My Task"));
            Assert.That(task.Description, Is.EqualTo("desc"));
            Assert.That(task.AssignedTo, Is.EqualTo("bob"));
        });
    }

    [Test]
    public void Constructor_SetsCreatedDateAndModifiedDateToPassedValue()
    {
        var task = CreateValidTask();

        Assert.Multiple(() =>
        {
            Assert.That(task.CreatedDate, Is.EqualTo(PastDate));
            Assert.That(task.ModifiedDate, Is.EqualTo(PastDate));
        });
    }

    // ── Constructor: validation errors ─────────────────────────────────────

    [Test]
    public void Constructor_WithEmptyTitle_ThrowsDomainValidationException()
    {
        Assert.Throws<DomainValidationException>(() =>
            new TaskItem("", "desc", TaskItemStatus.ToDo, TaskPriority.Low, "bob", PastDate));
    }

    [Test]
    public void Constructor_WithWhitespaceTitle_ThrowsDomainValidationException()
    {
        Assert.Throws<DomainValidationException>(() =>
            new TaskItem("   ", "desc", TaskItemStatus.ToDo, TaskPriority.Low, "bob", PastDate));
    }

    [Test]
    public void Constructor_WithTitleTooLong_ThrowsDomainValidationException()
    {
        var longTitle = new string('a', TaskItem.MaxTitleLength + 1);

        Assert.Throws<DomainValidationException>(() =>
            new TaskItem(longTitle, "desc", TaskItemStatus.ToDo, TaskPriority.Low, "bob", PastDate));
    }

    [Test]
    public void Constructor_WithDescriptionTooLong_ThrowsDomainValidationException()
    {
        var longDesc = new string('a', TaskItem.MaxDescriptionLength + 1);

        Assert.Throws<DomainValidationException>(() =>
            new TaskItem("title", longDesc, TaskItemStatus.ToDo, TaskPriority.Low, "bob", PastDate));
    }

    [Test]
    public void Constructor_WithAssignedToTooLong_ThrowsDomainValidationException()
    {
        var longAssignee = new string('a', TaskItem.MaxAssignedToLength + 1);

        Assert.Throws<DomainValidationException>(() =>
            new TaskItem("title", "desc", TaskItemStatus.ToDo, TaskPriority.Low, longAssignee, PastDate));
    }

    [Test]
    public void Constructor_WithInvalidStatus_ThrowsDomainValidationException()
    {
        Assert.Throws<DomainValidationException>(() =>
            new TaskItem("title", "desc", (TaskItemStatus)99, TaskPriority.Low, "bob", PastDate));
    }

    [Test]
    public void Constructor_WithInvalidPriority_ThrowsDomainValidationException()
    {
        Assert.Throws<DomainValidationException>(() =>
            new TaskItem("title", "desc", TaskItemStatus.ToDo, (TaskPriority)99, "bob", PastDate));
    }

    // ── Computed properties ─────────────────────────────────────────────────

    [TestCase(TaskItemStatus.ToDo, false)]
    [TestCase(TaskItemStatus.InProgress, false)]
    [TestCase(TaskItemStatus.Done, true)]
    public void IsCompleted_ReflectsStatusDone(TaskItemStatus status, bool expected)
    {
        var task = new TaskItem("title", "desc", status, TaskPriority.Low, "bob", PastDate);

        Assert.That(task.IsCompleted, Is.EqualTo(expected));
    }

    [Test]
    public void IsActive_AfterSoftDelete_ReturnsFalse()
    {
        var task = CreateValidTask();
        task.SoftDelete();

        Assert.That(task.IsActive, Is.False);
    }

    // ── SoftDelete ──────────────────────────────────────────────────────────

    [Test]
    public void SoftDelete_SetsIsDeletedTrue()
    {
        var task = CreateValidTask();
        task.SoftDelete();

        Assert.That(task.IsDeleted, Is.True);
    }

    [Test]
    public void SoftDelete_UpdatesModifiedDate()
    {
        var task = CreateValidTask();

        task.SoftDelete();

        Assert.That(task.ModifiedDate, Is.GreaterThan(PastDate));
    }

    [Test]
    public void SoftDelete_WhenAlreadyDeleted_ThrowsDomainException()
    {
        var task = CreateValidTask();
        task.SoftDelete();
        var modifiedAfterFirst = task.ModifiedDate;

        Assert.DoesNotThrow(() => task.SoftDelete());
        Assert.That(task.ModifiedDate, Is.EqualTo(modifiedAfterFirst));
    }

    // ── UpdateDetails ───────────────────────────────────────────────────────

    [Test]
    public void UpdateDetails_WithValidInput_UpdatesPropertiesAndModifiedDate()
    {
        var task = CreateValidTask();

        task.UpdateDetails("New title", "New desc", "charlie");

        Assert.That(task.Title, Is.EqualTo("New title"));
        Assert.That(task.Description, Is.EqualTo("New desc"));
        Assert.That(task.AssignedTo, Is.EqualTo("charlie"));
        Assert.That(task.ModifiedDate, Is.GreaterThan(PastDate));
    }

    [Test]
    public void UpdateDetails_WithNullDescription_SetsDescriptionToEmpty()
    {
        var task = CreateValidTask();
        task.UpdateDetails("title", null, "bob");

        Assert.That(task.Description, Is.EqualTo(string.Empty));
    }

    [Test]
    public void UpdateDetails_WithNullAssignedTo_SetsAssignedToEmpty()
    {
        var task = CreateValidTask();
        task.UpdateDetails("title", "desc", null);

        Assert.That(task.AssignedTo, Is.EqualTo(string.Empty));
    }

    [Test]
    public void UpdateDetails_WithEmptyTitle_ThrowsDomainValidationException()
    {
        var task = CreateValidTask();

        Assert.Throws<DomainValidationException>(() => task.UpdateDetails("", null, null));
    }

    [Test]
    public void UpdateDetails_WithTitleTooLong_ThrowsDomainValidationException()
    {
        var task = CreateValidTask();
        var longTitle = new string('a', TaskItem.MaxTitleLength + 1);

        Assert.Throws<DomainValidationException>(() => task.UpdateDetails(longTitle, null, null));
    }

    [Test]
    public void SoftDelete_ThenUpdateDetails_ThrowsDomainException()
    {
        var task = CreateValidTask();
        task.SoftDelete();

        Assert.Throws<DomainException>(() =>
            task.UpdateDetails("New title", null, null));
    }

    // ── ChangeStatus ────────────────────────────────────────────────────────

    [Test]
    public void ChangeStatus_WithValidStatus_UpdatesStatusAndModifiedDate()
    {
        var task = CreateValidTask();

        task.ChangeStatus(TaskItemStatus.InProgress);

        Assert.Multiple(() =>
        {
            Assert.That(task.Status, Is.EqualTo(TaskItemStatus.InProgress));
            Assert.That(task.ModifiedDate, Is.GreaterThan(PastDate));
        });
    }

    [Test]
    public void ChangeStatus_OnDeletedTask_ThrowsDomainException()
    {
        var task = CreateValidTask();
        task.SoftDelete();

        Assert.Throws<DomainException>(() => task.ChangeStatus(TaskItemStatus.Done));
    }

    [Test]
    public void ChangeStatus_WithInvalidEnum_ThrowsDomainValidationException()
    {
        var task = CreateValidTask();

        Assert.Throws<DomainValidationException>(() => task.ChangeStatus((TaskItemStatus)99));
    }

    // ── ChangePriority ──────────────────────────────────────────────────────

    [Test]
    public void ChangePriority_WithValidPriority_UpdatesPriorityAndModifiedDate()
    {
        var task = CreateValidTask();

        task.ChangePriority(TaskPriority.Critical);

        Assert.Multiple(() =>
        {
            Assert.That(task.Priority, Is.EqualTo(TaskPriority.Critical));
            Assert.That(task.ModifiedDate, Is.GreaterThan(PastDate));
        });
    }

    [Test]
    public void ChangePriority_OnDeletedTask_ThrowsDomainException()
    {
        var task = CreateValidTask();
        task.SoftDelete();

        Assert.Throws<DomainException>(() => task.ChangePriority(TaskPriority.High));
    }

    [Test]
    public void ChangePriority_WithInvalidEnum_ThrowsDomainValidationException()
    {
        var task = CreateValidTask();

        Assert.Throws<DomainValidationException>(() => task.ChangePriority((TaskPriority)99));
    }

    // ── Reassign ────────────────────────────────────────────────────────────

    [Test]
    public void Reassign_WithValidAssignee_UpdatesAssignedToAndModifiedDate()
    {
        var task = CreateValidTask();

        task.Reassign("dave");

        Assert.That(task.AssignedTo, Is.EqualTo("dave"));
        Assert.That(task.ModifiedDate, Is.GreaterThan(PastDate));
    }

    [Test]
    public void Reassign_WithNull_SetsAssignedToEmpty()
    {
        var task = CreateValidTask();
        task.Reassign(null);

        Assert.That(task.AssignedTo, Is.EqualTo(string.Empty));
    }

    [Test]
    public void Reassign_WithAssigneeTooLong_ThrowsDomainValidationException()
    {
        var task = CreateValidTask();
        var longAssignee = new string('a', TaskItem.MaxAssignedToLength + 1);

        Assert.Throws<DomainValidationException>(() => task.Reassign(longAssignee));
    }

    [Test]
    public void Reassign_OnDeletedTask_ThrowsDomainException()
    {
        var task = CreateValidTask();
        task.SoftDelete();

        Assert.Throws<DomainException>(() => task.Reassign("dave"));
    }
}