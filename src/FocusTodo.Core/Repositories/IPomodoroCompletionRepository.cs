using FocusTodo.Core.Models;

namespace FocusTodo.Core.Repositories;

public interface IPomodoroCompletionRepository
{
    Task CompleteAsync(PomodoroSession session, TaskItem task);
}
