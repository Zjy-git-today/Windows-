using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Core.Services;
using FocusTodo.Tests.Fakes;
using Xunit;

namespace FocusTodo.Tests;

public class StatisticsServiceTests
{
    [Fact]
    public async Task GetDailyStatisticsAsync_CountsCompletedPomodorosForDate()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        var today = DateOnly.FromDateTime(DateTime.Now);
        await sessionRepository.AddAsync(new PomodoroSession
        {
            Id = Guid.NewGuid(),
            TaskId = Guid.NewGuid(),
            StartTime = DateTime.Now.AddMinutes(-25),
            EndTime = DateTime.Now,
            DurationMinutes = 25,
            IsCompleted = true
        });
        await sessionRepository.AddAsync(new PomodoroSession
        {
            Id = Guid.NewGuid(),
            TaskId = Guid.NewGuid(),
            StartTime = DateTime.Now.AddDays(-1).AddMinutes(-25),
            EndTime = DateTime.Now.AddDays(-1),
            DurationMinutes = 25,
            IsCompleted = true
        });
        var service = new StatisticsService(taskRepository, sessionRepository);

        var statistics = await service.GetDailyStatisticsAsync(today);

        Assert.Equal(1, statistics.CompletedPomodoroCount);
    }

    [Fact]
    public async Task GetDailyStatisticsAsync_CalculatesTaskCountsAndCompletionRate()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        await taskRepository.AddAsync(new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "已完成任务",
            Status = TodoTaskStatus.Completed,
            EstimatedPomodoros = 1,
            CompletedPomodoros = 1,
            CreatedAt = DateTime.Now,
            CompletedAt = DateTime.Now
        });
        await taskRepository.AddAsync(new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "未完成任务",
            Status = TodoTaskStatus.InProgress,
            EstimatedPomodoros = 2,
            CompletedPomodoros = 1,
            CreatedAt = DateTime.Now
        });
        var service = new StatisticsService(taskRepository, sessionRepository);

        var statistics = await service.GetDailyStatisticsAsync(DateOnly.FromDateTime(DateTime.Now));

        Assert.Equal(1, statistics.CompletedTaskCount);
        Assert.Equal(1, statistics.UnfinishedTaskCount);
        Assert.Equal(0.5, statistics.CompletionRate);
    }
}
