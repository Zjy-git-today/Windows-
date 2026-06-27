using FocusTodo.Core.Models;

namespace FocusTodo.Core.Repositories;

public interface IPomodoroSessionRepository
{
    Task AddAsync(PomodoroSession session);
    Task<List<PomodoroSession>> GetByDateAsync(DateOnly date);
}
