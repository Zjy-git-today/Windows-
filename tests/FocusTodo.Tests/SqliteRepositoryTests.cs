using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Data.Database;
using FocusTodo.Data.Repositories;
using Xunit;

namespace FocusTodo.Tests;

public class SqliteRepositoryTests
{
    [Fact]
    public async Task TaskRepository_AddsAndReadsTask()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"focustodo-{Guid.NewGuid()}.db");
        var factory = new SqliteConnectionFactory(databasePath);
        var initializer = new DatabaseInitializer(factory);
        await initializer.InitializeAsync();
        var repository = new SqliteTaskRepository(factory);
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "数据库测试任务",
            Description = "验证 SQLite 保存",
            Priority = TaskPriority.High,
            Status = TodoTaskStatus.InProgress,
            EstimatedPomodoros = 3,
            CompletedPomodoros = 1,
            CreatedAt = new DateTime(2026, 6, 18, 9, 0, 0)
        };

        await repository.AddAsync(task);
        var loaded = await repository.GetByIdAsync(task.Id);

        Assert.NotNull(loaded);
        Assert.Equal(task.Title, loaded.Title);
        Assert.Equal(TaskPriority.High, loaded.Priority);
        Assert.Equal(TodoTaskStatus.InProgress, loaded.Status);
        Assert.Equal(3, loaded.EstimatedPomodoros);
        Assert.Equal(1, loaded.CompletedPomodoros);
        File.Delete(databasePath);
    }

    [Fact]
    public async Task PomodoroRepository_ReadsSessionsByDate()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"focustodo-{Guid.NewGuid()}.db");
        var factory = new SqliteConnectionFactory(databasePath);
        var initializer = new DatabaseInitializer(factory);
        await initializer.InitializeAsync();
        var repository = new SqlitePomodoroSessionRepository(factory);
        var today = new DateTime(2026, 6, 18, 10, 0, 0);
        var session = new PomodoroSession
        {
            Id = Guid.NewGuid(),
            TaskId = Guid.NewGuid(),
            StartTime = today.AddMinutes(-25),
            EndTime = today,
            DurationMinutes = 25,
            IsCompleted = true
        };

        await repository.AddAsync(session);
        var sessions = await repository.GetByDateAsync(new DateOnly(2026, 6, 18));

        Assert.Single(sessions);
        Assert.Equal(session.Id, sessions[0].Id);
        Assert.Equal(25, sessions[0].DurationMinutes);
        File.Delete(databasePath);
    }

    [Fact]
    public async Task PomodoroCompletionRepository_RollsBackSession_WhenTaskUpdateFails()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"focustodo-{Guid.NewGuid()}.db");
        var factory = new SqliteConnectionFactory(databasePath);
        var initializer = new DatabaseInitializer(factory);
        await initializer.InitializeAsync();
        var taskRepository = new SqliteTaskRepository(factory);
        var sessionRepository = new SqlitePomodoroSessionRepository(factory);
        var completionRepository = new SqlitePomodoroCompletionRepository(factory);
        var taskId = Guid.NewGuid();
        await taskRepository.AddAsync(new TaskItem
        {
            Id = taskId,
            Title = "事务测试任务",
            Description = "验证失败回滚",
            Priority = TaskPriority.Medium,
            Status = TodoTaskStatus.NotStarted,
            EstimatedPomodoros = 2,
            CompletedPomodoros = 0,
            CreatedAt = new DateTime(2026, 6, 18, 9, 0, 0)
        });
        var session = new PomodoroSession
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            StartTime = new DateTime(2026, 6, 18, 9, 0, 0),
            EndTime = new DateTime(2026, 6, 18, 9, 25, 0),
            DurationMinutes = 25,
            IsCompleted = true
        };
        var invalidTask = new TaskItem
        {
            Id = taskId,
            Title = null!,
            Description = "验证失败回滚",
            Priority = TaskPriority.Medium,
            Status = TodoTaskStatus.InProgress,
            EstimatedPomodoros = 2,
            CompletedPomodoros = 1,
            CreatedAt = new DateTime(2026, 6, 18, 9, 0, 0)
        };

        await Assert.ThrowsAnyAsync<Exception>(() => completionRepository.CompleteAsync(session, invalidTask));

        Assert.Empty(await sessionRepository.GetByDateAsync(new DateOnly(2026, 6, 18)));
        var loaded = await taskRepository.GetByIdAsync(taskId);
        Assert.NotNull(loaded);
        Assert.Equal(0, loaded.CompletedPomodoros);
        Assert.Equal(TodoTaskStatus.NotStarted, loaded.Status);
        File.Delete(databasePath);
    }
}
