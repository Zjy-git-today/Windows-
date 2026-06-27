using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Core.Repositories;

namespace FocusTodo.Core.Services;

public class PomodoroService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IPomodoroSessionRepository _sessionRepository;
    private readonly IPomodoroCompletionRepository? _completionRepository;

    public PomodoroService(ITaskRepository taskRepository, IPomodoroSessionRepository sessionRepository)
        : this(taskRepository, sessionRepository, null)
    {
    }

    public PomodoroService(
        ITaskRepository taskRepository,
        IPomodoroSessionRepository sessionRepository,
        IPomodoroCompletionRepository? completionRepository)
    {
        _taskRepository = taskRepository;
        _sessionRepository = sessionRepository;
        _completionRepository = completionRepository;
    }

    public async Task<PomodoroSession> CompletePomodoroAsync(Guid taskId, int durationMinutes)
    {
        if (durationMinutes < 1)
        {
            throw new ArgumentException("番茄钟时长必须大于 0 分钟");
        }

        var task = await _taskRepository.GetByIdAsync(taskId);
        if (task is null)
        {
            throw new InvalidOperationException("任务不存在");
        }

        if (task.Status == TodoTaskStatus.Completed || task.CompletedPomodoros >= task.EstimatedPomodoros)
        {
            throw new InvalidOperationException("任务已完成，不能继续增加番茄数");
        }

        var endTime = DateTime.Now;
        var session = new PomodoroSession
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            EndTime = endTime,
            StartTime = endTime.AddMinutes(-durationMinutes),
            DurationMinutes = durationMinutes,
            IsCompleted = true
        };

        task.CompletedPomodoros += 1;
        if (task.CompletedPomodoros >= task.EstimatedPomodoros)
        {
            task.Status = TodoTaskStatus.Completed;
            task.CompletedAt = endTime;
        }
        else
        {
            task.Status = TodoTaskStatus.InProgress;
        }

        if (_completionRepository is not null)
        {
            await _completionRepository.CompleteAsync(session, task);
        }
        else
        {
            await _sessionRepository.AddAsync(session);
            await _taskRepository.UpdateAsync(task);
        }

        return session;
    }
}
