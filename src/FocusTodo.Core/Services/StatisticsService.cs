using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Core.Repositories;

namespace FocusTodo.Core.Services;

public class StatisticsService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IPomodoroSessionRepository _sessionRepository;

    public StatisticsService(ITaskRepository taskRepository, IPomodoroSessionRepository sessionRepository)
    {
        _taskRepository = taskRepository;
        _sessionRepository = sessionRepository;
    }

    public async Task<DailyStatistics> GetDailyStatisticsAsync(DateOnly date)
    {
        var tasks = await _taskRepository.GetAllAsync();
        var sessions = await _sessionRepository.GetByDateAsync(date);

        var completedTaskCount = tasks.Count(task =>
            task.Status == TodoTaskStatus.Completed &&
            task.CompletedAt.HasValue &&
            DateOnly.FromDateTime(task.CompletedAt.Value) == date);

        var unfinishedTaskCount = tasks.Count(task => task.Status != TodoTaskStatus.Completed);
        var totalTaskCount = completedTaskCount + unfinishedTaskCount;
        var completionRate = totalTaskCount == 0 ? 0 : (double)completedTaskCount / totalTaskCount;

        return new DailyStatistics
        {
            Date = date,
            CompletedTaskCount = completedTaskCount,
            CompletedPomodoroCount = sessions.Count(session => session.IsCompleted),
            UnfinishedTaskCount = unfinishedTaskCount,
            CompletionRate = completionRate
        };
    }
}
