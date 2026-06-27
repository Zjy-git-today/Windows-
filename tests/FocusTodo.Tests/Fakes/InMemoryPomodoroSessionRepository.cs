using FocusTodo.Core.Models;
using FocusTodo.Core.Repositories;

namespace FocusTodo.Tests.Fakes;

public class InMemoryPomodoroSessionRepository : IPomodoroSessionRepository
{
    private readonly List<PomodoroSession> _sessions = new();

    public Task AddAsync(PomodoroSession session)
    {
        _sessions.Add(Clone(session));
        return Task.CompletedTask;
    }

    public Task<List<PomodoroSession>> GetByDateAsync(DateOnly date)
    {
        var sessions = _sessions
            .Where(session => DateOnly.FromDateTime(session.EndTime) == date)
            .Select(Clone)
            .ToList();

        return Task.FromResult(sessions);
    }

    private static PomodoroSession Clone(PomodoroSession session)
    {
        return new PomodoroSession
        {
            Id = session.Id,
            TaskId = session.TaskId,
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            DurationMinutes = session.DurationMinutes,
            IsCompleted = session.IsCompleted
        };
    }
}
