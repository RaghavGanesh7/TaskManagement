using Moq;
using TaskManagement.Api.Tests.TestHelpers;
using TaskManagement.Application.Tasks.Dtos;
using TaskManagement.Application.Tasks.Interfaces;
using TaskManagement.Application.Tasks.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Api.Tests.Services;

[TestFixture]
public sealed class TaskItemServiceTests
{
    private Mock<ITaskItemRepository> _repoMock = null!;
    private TaskItemService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repoMock = new Mock<ITaskItemRepository>();
        _service = new TaskItemService(_repoMock.Object);
    }

    // ── GetAllAsync ───────────────────────────────────────────────────────────

    [Test]
    public async Task GetAllAsync_ReturnsMappedResponses()
    {
        var task1 = TaskEntityFactory.Create(title: "Alpha", status: TaskItemStatus.ToDo, priority: TaskPriority.High, assignedTo: "bob");
        var task2 = TaskEntityFactory.Create(title: "Beta", status: TaskItemStatus.Done, priority: TaskPriority.Low, assignedTo: "alice");
        _repoMock
            .Setup(r => r.GetAllAsync(null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync([task1, task2]);

        var results = (await _service.GetAllAsync(null, null)).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(results, Has.Count.EqualTo(2));
            Assert.That(results[0].Title, Is.EqualTo("Alpha"));
            Assert.That(results[0].Status, Is.EqualTo(TaskItemStatus.ToDo));
            Assert.That(results[0].Priority, Is.EqualTo(TaskPriority.High));
            Assert.That(results[0].AssignedTo, Is.EqualTo("bob"));
            Assert.That(results[1].Title, Is.EqualTo("Beta"));
        });
    }

    [Test]
    public async Task GetAllAsync_ReturnsEmpty_WhenRepositoryReturnsEmpty()
    {
        _repoMock
            .Setup(r => r.GetAllAsync(null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var results = await _service.GetAllAsync(null, null);

        Assert.That(results, Is.Empty);
    }

    [Test]
    public async Task GetAllAsync_PassesStatusAndPriorityFiltersToRepository()
    {
        _repoMock
            .Setup(r => r.GetAllAsync(TaskItemStatus.InProgress, TaskPriority.Critical, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await _service.GetAllAsync(TaskItemStatus.InProgress, TaskPriority.Critical);

        _repoMock.Verify(r => r.GetAllAsync(TaskItemStatus.InProgress, TaskPriority.Critical, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetAllAsync_WithNullFilters_PassesNullsToRepository()
    {
        _repoMock
            .Setup(r => r.GetAllAsync(null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await _service.GetAllAsync(null, null);

        _repoMock.Verify(r => r.GetAllAsync(null, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetAllAsync_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        _repoMock
            .Setup(r => r.GetAllAsync(null, null, cts.Token))
            .ReturnsAsync([]);

        await _service.GetAllAsync(null, null, cts.Token);

        _repoMock.Verify(r => r.GetAllAsync(null, null, cts.Token), Times.Once);
    }

    // ── GetByIdAsync ──────────────────────────────────────────────────────────

    [Test]
    public async Task GetByIdAsync_ReturnsMappedResponse()
    {
        var createdAt = new DateTimeOffset(2026, 1, 10, 12, 0, 0, TimeSpan.Zero);
        var task = TaskEntityFactory.Create(
            title: "My Task",
            description: "Some desc",
            status: TaskItemStatus.InProgress,
            priority: TaskPriority.High,
            assignedTo: "charlie",
            createdDate: createdAt);
        _repoMock
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);

        var response = await _service.GetByIdAsync(1);

        Assert.Multiple(() =>
        {
            Assert.That(response.Title, Is.EqualTo("My Task"));
            Assert.That(response.Description, Is.EqualTo("Some desc"));
            Assert.That(response.Status, Is.EqualTo(TaskItemStatus.InProgress));
            Assert.That(response.Priority, Is.EqualTo(TaskPriority.High));
            Assert.That(response.AssignedTo, Is.EqualTo("charlie"));
            Assert.That(response.CreatedDate, Is.EqualTo(createdAt));
            Assert.That(response.IsDeleted, Is.False);
        });
    }

    [Test]
    public void GetByIdAsync_ThrowsKeyNotFoundException_WhenRepositoryReturnsNull()
    {
        _repoMock
            .Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetByIdAsync(99));
    }

    [Test]
    public async Task GetByIdAsync_ExceptionMessageContainsId()
    {
        _repoMock
            .Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        var ex = Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetByIdAsync(99));
        Assert.That(ex!.Message, Does.Contain("99"));
    }

    [Test]
    public async Task GetByIdAsync_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        var task = TaskEntityFactory.Create();
        _repoMock
            .Setup(r => r.GetByIdAsync(1, cts.Token))
            .ReturnsAsync(task);

        await _service.GetByIdAsync(1, cts.Token);

        _repoMock.Verify(r => r.GetByIdAsync(1, cts.Token), Times.Once);
    }

    // ── CreateAsync ───────────────────────────────────────────────────────────

    [Test]
    public async Task CreateAsync_CreatesTaskItemWithCorrectProperties()
    {
        var request = new CreateTaskRequest
        {
            Title = "New Task",
            Description = "Details",
            Status = TaskItemStatus.InProgress,
            Priority = TaskPriority.Critical,
            AssignedTo = "dave"
        };
        TaskItem? captured = null;
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .Callback<TaskItem, CancellationToken>((t, _) => captured = t)
            .ReturnsAsync((TaskItem t, CancellationToken _) => t);

        await _service.CreateAsync(request);

        Assert.Multiple(() =>
        {
            Assert.That(captured, Is.Not.Null);
            Assert.That(captured!.Title, Is.EqualTo("New Task"));
            Assert.That(captured.Description, Is.EqualTo("Details"));
            Assert.That(captured.Status, Is.EqualTo(TaskItemStatus.InProgress));
            Assert.That(captured.Priority, Is.EqualTo(TaskPriority.Critical));
            Assert.That(captured.AssignedTo, Is.EqualTo("dave"));
        });
    }

    [Test]
    public async Task CreateAsync_SetsCreatedDateToUtcNow()
    {
        var before = DateTimeOffset.UtcNow;
        TaskItem? captured = null;
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .Callback<TaskItem, CancellationToken>((t, _) => captured = t)
            .ReturnsAsync((TaskItem t, CancellationToken _) => t);

        await _service.CreateAsync(new CreateTaskRequest { Title = "T" });

        Assert.That(captured!.CreatedDate, Is.GreaterThanOrEqualTo(before).And.LessThanOrEqualTo(DateTimeOffset.UtcNow));
    }

    [Test]
    public async Task CreateAsync_NullDescriptionDefaultsToEmptyString()
    {
        TaskItem? captured = null;
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .Callback<TaskItem, CancellationToken>((t, _) => captured = t)
            .ReturnsAsync((TaskItem t, CancellationToken _) => t);

        await _service.CreateAsync(new CreateTaskRequest { Title = "T", Description = null });

        Assert.That(captured!.Description, Is.EqualTo(string.Empty));
    }

    [Test]
    public async Task CreateAsync_NullAssignedToDefaultsToEmptyString()
    {
        TaskItem? captured = null;
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .Callback<TaskItem, CancellationToken>((t, _) => captured = t)
            .ReturnsAsync((TaskItem t, CancellationToken _) => t);

        await _service.CreateAsync(new CreateTaskRequest { Title = "T", AssignedTo = null });

        Assert.That(captured!.AssignedTo, Is.EqualTo(string.Empty));
    }

    [Test]
    public async Task CreateAsync_ReturnsResponseFromCreatedEntity()
    {
        var request = new CreateTaskRequest { Title = "Return Test", Status = TaskItemStatus.ToDo, Priority = TaskPriority.Medium };
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem t, CancellationToken _) => t);

        var response = await _service.CreateAsync(request);

        Assert.That(response.Title, Is.EqualTo("Return Test"));
    }

    [Test]
    public async Task CreateAsync_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<TaskItem>(), cts.Token))
            .ReturnsAsync((TaskItem t, CancellationToken _) => t);

        await _service.CreateAsync(new CreateTaskRequest { Title = "T" }, cts.Token);

        _repoMock.Verify(r => r.AddAsync(It.IsAny<TaskItem>(), cts.Token), Times.Once);
    }

    // ── UpdateAsync ───────────────────────────────────────────────────────────

    [Test]
    public async Task UpdateAsync_CallsUpdateDetailsOnEntity()
    {
        var task = TaskEntityFactory.Create(title: "Old", description: "Old desc", assignedTo: "alice");
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(task);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var request = new UpdateTaskRequest
        {
            Title = "New Title",
            Description = "New desc",
            AssignedTo = "bob",
            Status = TaskItemStatus.ToDo,
            Priority = TaskPriority.Medium
        };

        await _service.UpdateAsync(1, request);

        Assert.Multiple(() =>
        {
            Assert.That(task.Title, Is.EqualTo("New Title"));
            Assert.That(task.Description, Is.EqualTo("New desc"));
            Assert.That(task.AssignedTo, Is.EqualTo("bob"));
        });
    }

    [Test]
    public async Task UpdateAsync_ChangesStatusOnEntity()
    {
        var task = TaskEntityFactory.Create(status: TaskItemStatus.ToDo);
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(task);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        await _service.UpdateAsync(1, new UpdateTaskRequest
        {
            Title = "T",
            Status = TaskItemStatus.Done,
            Priority = TaskPriority.Medium
        });

        Assert.That(task.Status, Is.EqualTo(TaskItemStatus.Done));
    }

    [Test]
    public async Task UpdateAsync_ChangesPriorityOnEntity()
    {
        var task = TaskEntityFactory.Create(priority: TaskPriority.Low);
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(task);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        await _service.UpdateAsync(1, new UpdateTaskRequest
        {
            Title = "T",
            Status = TaskItemStatus.ToDo,
            Priority = TaskPriority.Critical
        });

        Assert.That(task.Priority, Is.EqualTo(TaskPriority.Critical));
    }

    [Test]
    public async Task UpdateAsync_CallsRepositoryUpdateAsync()
    {
        var task = TaskEntityFactory.Create();
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(task);
        _repoMock.Setup(r => r.UpdateAsync(task, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        await _service.UpdateAsync(1, new UpdateTaskRequest { Title = "T", Status = TaskItemStatus.ToDo, Priority = TaskPriority.Medium });

        _repoMock.Verify(r => r.UpdateAsync(task, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void UpdateAsync_ThrowsKeyNotFoundException_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((TaskItem?)null);

        Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.UpdateAsync(99, new UpdateTaskRequest { Title = "T", Status = TaskItemStatus.ToDo, Priority = TaskPriority.Medium }));
    }

    [Test]
    public async Task UpdateAsync_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        var task = TaskEntityFactory.Create();
        _repoMock.Setup(r => r.GetByIdAsync(1, cts.Token)).ReturnsAsync(task);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>(), cts.Token)).Returns(Task.CompletedTask);

        await _service.UpdateAsync(1, new UpdateTaskRequest { Title = "T", Status = TaskItemStatus.ToDo, Priority = TaskPriority.Medium }, cts.Token);

        _repoMock.Verify(r => r.GetByIdAsync(1, cts.Token), Times.Once);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>(), cts.Token), Times.Once);
    }

    // ── DeleteAsync (soft delete) ─────────────────────────────────────────────

    [Test]
    public async Task DeleteAsync_SetsIsDeletedTrue_OnEntity()
    {
        var task = TaskEntityFactory.Create();
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(task);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        await _service.DeleteAsync(1);

        Assert.That(task.IsDeleted, Is.True);
    }

    [Test]
    public async Task DeleteAsync_CallsRepositoryUpdateAsyncAfterSoftDelete()
    {
        var task = TaskEntityFactory.Create();
        _repoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(task);
        _repoMock.Setup(r => r.UpdateAsync(task, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        await _service.DeleteAsync(1);

        _repoMock.Verify(r => r.UpdateAsync(task, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void DeleteAsync_ThrowsKeyNotFoundException_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((TaskItem?)null);

        Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteAsync(99));
    }

    [Test]
    public async Task DeleteAsync_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        var task = TaskEntityFactory.Create();
        _repoMock.Setup(r => r.GetByIdAsync(1, cts.Token)).ReturnsAsync(task);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>(), cts.Token)).Returns(Task.CompletedTask);

        await _service.DeleteAsync(1, cts.Token);

        _repoMock.Verify(r => r.GetByIdAsync(1, cts.Token), Times.Once);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>(), cts.Token), Times.Once);
    }

    [Test]
    public async Task DeleteAsync_DoesNotCallRepositoryUpdate_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((TaskItem?)null);

        Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteAsync(99));

        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // ── GetSummaryAsync ───────────────────────────────────────────────────────

    [Test]
    public async Task GetSummaryAsync_DelegatesToRepository()
    {
        _repoMock
            .Setup(r => r.GetSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await _service.GetSummaryAsync();

        _repoMock.Verify(r => r.GetSummaryAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetSummaryAsync_ReturnsRepositoryResult()
    {
        var summary = new[] { new TaskSummary("ToDo", "High", 5) };
        _repoMock
            .Setup(r => r.GetSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(summary);

        var result = await _service.GetSummaryAsync();

        Assert.That(result, Is.SameAs(summary));
    }

    [Test]
    public async Task GetSummaryAsync_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        _repoMock
            .Setup(r => r.GetSummaryAsync(cts.Token))
            .ReturnsAsync([]);

        await _service.GetSummaryAsync(cts.Token);

        _repoMock.Verify(r => r.GetSummaryAsync(cts.Token), Times.Once);
    }
}
