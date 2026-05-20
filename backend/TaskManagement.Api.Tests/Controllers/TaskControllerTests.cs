using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskManagement.Api.Controllers;
using TaskManagement.Application.Tasks.Dtos;
using TaskManagement.Application.Tasks.Interfaces;
using TaskManagement.Api.Tests.TestHelpers;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Api.Tests.Controllers;

[TestFixture]
public sealed class TasksControllerTests
{
    private Mock<ITaskItemService> _serviceMock = null!;
    private TasksController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _serviceMock = new Mock<ITaskItemService>();
        _controller = new TasksController(_serviceMock.Object);
    }

    [Test]
    public async Task GetAll_ReturnsOkWithTasks()
    {
        var tasks = new[] { TaskTestData.SampleTask() };
        _serviceMock
            .Setup(s => s.GetAllAsync(null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tasks);

        var result = await _controller.GetAll(null, null, CancellationToken.None);

        var ok = result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.SameAs(tasks));
    }

    [Test]
    public async Task GetAll_PassesFiltersToService()
    {
        _serviceMock
            .Setup(s => s.GetAllAsync(TaskItemStatus.InProgress, TaskPriority.High, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<TaskResponse>());

        await _controller.GetAll(TaskItemStatus.InProgress, TaskPriority.High, CancellationToken.None);

        _serviceMock.Verify(
            s => s.GetAllAsync(TaskItemStatus.InProgress, TaskPriority.High, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GetById_ReturnsOkWithTask()
    {
        var task = TaskTestData.SampleTask(5);
        _serviceMock
            .Setup(s => s.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);

        var result = await _controller.GetById(5, CancellationToken.None);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        var ok = (OkObjectResult)result.Result!;
        Assert.That(ok.Value, Is.EqualTo(task));
    }

    [Test]
    public async Task Create_ReturnsCreatedAtAction()
    {
        var request = new CreateTaskRequest { Title = "New task" };
        var created = TaskTestData.SampleTask(42);
        _serviceMock
            .Setup(s => s.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        var result = await _controller.Create(request, CancellationToken.None);

        Assert.That(result.Result, Is.InstanceOf<CreatedAtActionResult>());
        var createdResult = (CreatedAtActionResult)result.Result!;
        Assert.Multiple(() =>
        {
            Assert.That(createdResult.ActionName, Is.EqualTo(nameof(TasksController.GetById)));
            Assert.That(createdResult.RouteValues!["id"], Is.EqualTo(42));
            Assert.That(createdResult.Value, Is.EqualTo(created));
        });
    }

    [Test]
    public async Task Update_ReturnsOkWithUpdatedTask()
    {
        var request = new UpdateTaskRequest
        {
            Title = "Updated",
            Status = TaskItemStatus.Done,
            Priority = TaskPriority.High
        };
        var updated = TaskTestData.SampleTask();
        _serviceMock
            .Setup(s => s.UpdateAsync(1, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updated);

        var result = await _controller.Update(1, request, CancellationToken.None);

        Assert.That(result.Result, Is.InstanceOf<OkObjectResult>());
        Assert.That(((OkObjectResult)result.Result!).Value, Is.EqualTo(updated));
    }

    [Test]
    public async Task Delete_ReturnsNoContent()
    {
        _serviceMock
            .Setup(s => s.DeleteAsync(3, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _controller.Delete(3, CancellationToken.None);

        Assert.That(result, Is.InstanceOf<NoContentResult>());
        _serviceMock.Verify(s => s.DeleteAsync(3, It.IsAny<CancellationToken>()), Times.Once);
    }

    // ── GetAll: edge cases ────────────────────────────────────────────────────

    [Test]
    public async Task GetAll_ReturnsEmptyList_WhenNoTasksExist()
    {
        _serviceMock
            .Setup(s => s.GetAllAsync(null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var result = await _controller.GetAll(null, null, CancellationToken.None);

        var ok = result as OkObjectResult;
        Assert.Multiple(() =>
        {
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.InstanceOf<IEnumerable<TaskResponse>>());
            Assert.That((IEnumerable<TaskResponse>)ok.Value!, Is.Empty);
        });
    }

    [Test]
    public async Task GetAll_WithOnlyStatusFilter_PassesNullPriorityToService()
    {
        _serviceMock
            .Setup(s => s.GetAllAsync(TaskItemStatus.Done, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await _controller.GetAll(TaskItemStatus.Done, null, CancellationToken.None);

        _serviceMock.Verify(s => s.GetAllAsync(TaskItemStatus.Done, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetAll_WithOnlyPriorityFilter_PassesNullStatusToService()
    {
        _serviceMock
            .Setup(s => s.GetAllAsync(null, TaskPriority.Critical, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await _controller.GetAll(null, TaskPriority.Critical, CancellationToken.None);

        _serviceMock.Verify(s => s.GetAllAsync(null, TaskPriority.Critical, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetAll_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        _serviceMock
            .Setup(s => s.GetAllAsync(null, null, cts.Token))
            .ReturnsAsync([]);

        await _controller.GetAll(null, null, cts.Token);

        _serviceMock.Verify(s => s.GetAllAsync(null, null, cts.Token), Times.Once);
    }

    // ── GetSummary ────────────────────────────────────────────────────────────

    [Test]
    public async Task GetSummary_ReturnsOkWithSummary()
    {
        var summary = new[]
        {
            new TaskSummary("ToDo", "High", 3),
            new TaskSummary("Done", "Low", 1)
        };
        _serviceMock
            .Setup(s => s.GetSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(summary);

        var result = await _controller.GetSummary(CancellationToken.None);

        var ok = result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.SameAs(summary));
    }

    [Test]
    public async Task GetSummary_ReturnsEmptyList_WhenNoData()
    {
        _serviceMock
            .Setup(s => s.GetSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var result = await _controller.GetSummary(CancellationToken.None);

        var ok = result as OkObjectResult;
        Assert.Multiple(() =>
        {
            Assert.That(ok, Is.Not.Null);
            Assert.That((IEnumerable<TaskSummary>)ok!.Value!, Is.Empty);
        });
    }

    [Test]
    public async Task GetSummary_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        _serviceMock
            .Setup(s => s.GetSummaryAsync(cts.Token))
            .ReturnsAsync([]);

        await _controller.GetSummary(cts.Token);

        _serviceMock.Verify(s => s.GetSummaryAsync(cts.Token), Times.Once);
    }

    // ── GetById: not found + CT ───────────────────────────────────────────────

    [Test]
    public void GetById_BubblesUpKeyNotFoundException_WhenNotFound()
    {
        _serviceMock
            .Setup(s => s.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Task with id 99 was not found."));

        Assert.ThrowsAsync<KeyNotFoundException>(() => _controller.GetById(99, CancellationToken.None));
    }

    [Test]
    public async Task GetById_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        var task = TaskTestData.SampleTask(7);
        _serviceMock
            .Setup(s => s.GetByIdAsync(7, cts.Token))
            .ReturnsAsync(task);

        await _controller.GetById(7, cts.Token);

        _serviceMock.Verify(s => s.GetByIdAsync(7, cts.Token), Times.Once);
    }

    // ── Create: exception propagation + CT ───────────────────────────────────

    [Test]
    public void Create_BubblesUpDomainValidationException()
    {
        var request = new CreateTaskRequest { Title = "" };
        _serviceMock
            .Setup(s => s.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DomainValidationException("Title is required."));

        Assert.ThrowsAsync<DomainValidationException>(() => _controller.Create(request, CancellationToken.None));
    }

    [Test]
    public async Task Create_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        var request = new CreateTaskRequest { Title = "Task" };
        var created = TaskTestData.SampleTask(10);
        _serviceMock
            .Setup(s => s.CreateAsync(request, cts.Token))
            .ReturnsAsync(created);

        await _controller.Create(request, cts.Token);

        _serviceMock.Verify(s => s.CreateAsync(request, cts.Token), Times.Once);
    }

    // ── Update: not found + validation + CT ──────────────────────────────────

    [Test]
    public void Update_BubblesUpKeyNotFoundException_WhenNotFound()
    {
        var request = new UpdateTaskRequest { Title = "Updated", Status = TaskItemStatus.Done, Priority = TaskPriority.High };
        _serviceMock
            .Setup(s => s.UpdateAsync(99, request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Task with id 99 was not found."));

        Assert.ThrowsAsync<KeyNotFoundException>(() => _controller.Update(99, request, CancellationToken.None));
    }

    [Test]
    public void Update_BubblesUpDomainValidationException()
    {
        var request = new UpdateTaskRequest { Title = "", Status = TaskItemStatus.ToDo, Priority = TaskPriority.Low };
        _serviceMock
            .Setup(s => s.UpdateAsync(1, request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DomainValidationException("Title is required."));

        Assert.ThrowsAsync<DomainValidationException>(() => _controller.Update(1, request, CancellationToken.None));
    }

    [Test]
    public async Task Update_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        var request = new UpdateTaskRequest { Title = "Updated", Status = TaskItemStatus.Done, Priority = TaskPriority.High };
        var updated = TaskTestData.SampleTask(1);
        _serviceMock
            .Setup(s => s.UpdateAsync(1, request, cts.Token))
            .ReturnsAsync(updated);

        await _controller.Update(1, request, cts.Token);

        _serviceMock.Verify(s => s.UpdateAsync(1, request, cts.Token), Times.Once);
    }

    // ── Authorization ─────────────────────────────────────────────────────────

    [Test]
    public void TasksController_HasClassLevelAuthorizeAttribute()
    {
        Assert.That(Attribute.IsDefined(typeof(TasksController), typeof(AuthorizeAttribute)), Is.True);
    }

    // ── Delete: not found + CT ────────────────────────────────────────────────

    [Test]
    public void Delete_BubblesUpKeyNotFoundException_WhenNotFound()
    {
        _serviceMock
            .Setup(s => s.DeleteAsync(99, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Task with id 99 was not found."));

        Assert.ThrowsAsync<KeyNotFoundException>(() => _controller.Delete(99, CancellationToken.None));
    }

    [Test]
    public async Task Delete_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();
        _serviceMock
            .Setup(s => s.DeleteAsync(5, cts.Token))
            .Returns(Task.CompletedTask);

        await _controller.Delete(5, cts.Token);

        _serviceMock.Verify(s => s.DeleteAsync(5, cts.Token), Times.Once);
    }
}