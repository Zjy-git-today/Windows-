using FocusTodo.Core.Enums;
using FocusTodo.Core.Services;
using FocusTodo.Tests.Fakes;
using Xunit;

namespace FocusTodo.Tests;

public class TaskServiceTests
{
    [Fact]
    public async Task CreateTaskAsync_SavesTask_WhenInputIsValid()
    {
        var repository = new InMemoryTaskRepository();
        var service = new TaskService(repository);

        var task = await service.CreateTaskAsync("写项目方案", "整理 Project_Proposal.md", TaskPriority.High, 2);

        var savedTasks = await repository.GetAllAsync();
        Assert.Single(savedTasks);
        Assert.Equal(task.Id, savedTasks[0].Id);
        Assert.Equal("写项目方案", savedTasks[0].Title);
        Assert.Equal(TodoTaskStatus.NotStarted, savedTasks[0].Status);
    }

    [Fact]
    public async Task CreateTaskAsync_ThrowsArgumentException_WhenTitleIsEmpty()
    {
        var repository = new InMemoryTaskRepository();
        var service = new TaskService(repository);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateTaskAsync(" ", "描述", TaskPriority.Medium, 1));

        Assert.Contains("任务标题不能为空", exception.Message);
    }

    [Fact]
    public async Task CompleteTaskAsync_MarksTaskCompleted_AndSetsCompletedAt()
    {
        var repository = new InMemoryTaskRepository();
        var service = new TaskService(repository);
        var task = await service.CreateTaskAsync("完成单元测试", "", TaskPriority.Medium, 1);

        await service.CompleteTaskAsync(task.Id);

        var completed = await repository.GetByIdAsync(task.Id);
        Assert.NotNull(completed);
        Assert.Equal(TodoTaskStatus.Completed, completed.Status);
        Assert.NotNull(completed.CompletedAt);
    }

    [Fact]
    public async Task DeleteTaskAsync_RemovesTask()
    {
        var repository = new InMemoryTaskRepository();
        var service = new TaskService(repository);
        var task = await service.CreateTaskAsync("临时任务", "", TaskPriority.Low, 1);

        await service.DeleteTaskAsync(task.Id);

        var deleted = await repository.GetByIdAsync(task.Id);
        Assert.Null(deleted);
    }
}
