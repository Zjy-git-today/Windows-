using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Core.Repositories;
using FocusTodo.Core.Services;
using FocusTodo.Tests.Fakes;
using Xunit;

namespace FocusTodo.Tests;

public class PomodoroServiceTests
{
    [Fact]
    public async Task CompletePomodoroAsync_IncrementsCompletedPomodoros()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        var taskService = new TaskService(taskRepository);
        var task = await taskService.CreateTaskAsync("写代码", "", TaskPriority.High, 2);
        var service = new PomodoroService(taskRepository, sessionRepository);

        await service.CompletePomodoroAsync(task.Id, 25);

        var updated = await taskRepository.GetByIdAsync(task.Id);
        Assert.NotNull(updated);
        Assert.Equal(1, updated.CompletedPomodoros);
        Assert.Equal(TodoTaskStatus.InProgress, updated.Status);
    }

    [Fact]
    public async Task CompletePomodoroAsync_MarksTaskCompleted_WhenCompletedPomodorosReachEstimate()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        var taskService = new TaskService(taskRepository);
        var task = await taskService.CreateTaskAsync("完成文档", "", TaskPriority.Medium, 1);
        var service = new PomodoroService(taskRepository, sessionRepository);

        await service.CompletePomodoroAsync(task.Id, 25);

        var updated = await taskRepository.GetByIdAsync(task.Id);
        Assert.NotNull(updated);
        Assert.Equal(1, updated.CompletedPomodoros);
        Assert.Equal(TodoTaskStatus.Completed, updated.Status);
        Assert.NotNull(updated.CompletedAt);
    }

    [Fact]
    public async Task CompletePomodoroAsync_DoesNotExceedEstimatedPomodoros()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        var taskService = new TaskService(taskRepository);
        var task = await taskService.CreateTaskAsync("复习测试", "", TaskPriority.Low, 1);
        var service = new PomodoroService(taskRepository, sessionRepository);

        await service.CompletePomodoroAsync(task.Id, 25);
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CompletePomodoroAsync(task.Id, 25));

        var updated = await taskRepository.GetByIdAsync(task.Id);
        Assert.NotNull(updated);
        Assert.Equal(1, updated.CompletedPomodoros);
        Assert.Contains("任务已完成，不能继续增加番茄数", exception.Message);
    }

    [Fact]
    public async Task CompletePomodoroAsync_SavesCompletedSession()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        var taskService = new TaskService(taskRepository);
        var task = await taskService.CreateTaskAsync("记录番茄钟", "", TaskPriority.Medium, 2);
        var service = new PomodoroService(taskRepository, sessionRepository);

        var session = await service.CompletePomodoroAsync(task.Id, 25);

        var sessions = await sessionRepository.GetByDateAsync(DateOnly.FromDateTime(DateTime.Now));
        Assert.Single(sessions);
        Assert.Equal(session.Id, sessions[0].Id);
        Assert.Equal(task.Id, sessions[0].TaskId);
        Assert.True(sessions[0].IsCompleted);
        Assert.Equal(25, sessions[0].DurationMinutes);
    }

    [Fact]
    public async Task CompletePomodoroAsync_UsesCompletionRepository_WhenProvided()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        var completionRepository = new RecordingPomodoroCompletionRepository();
        var taskService = new TaskService(taskRepository);
        var task = await taskService.CreateTaskAsync("事务保存", "", TaskPriority.Medium, 2);
        var service = new PomodoroService(taskRepository, sessionRepository, completionRepository);

        var session = await service.CompletePomodoroAsync(task.Id, 25);

        Assert.Equal(session.Id, completionRepository.Session?.Id);
        Assert.Equal(task.Id, completionRepository.Task?.Id);
        Assert.Equal(1, completionRepository.Task?.CompletedPomodoros);
        Assert.Empty(await sessionRepository.GetByDateAsync(DateOnly.FromDateTime(DateTime.Now)));
    }

    private class RecordingPomodoroCompletionRepository : IPomodoroCompletionRepository
    {
        public PomodoroSession? Session { get; private set; }
        public TaskItem? Task { get; private set; }

        public Task CompleteAsync(PomodoroSession session, TaskItem task)
        {
            Session = session;
            Task = task;
            return System.Threading.Tasks.Task.CompletedTask;
        }
    }
}
