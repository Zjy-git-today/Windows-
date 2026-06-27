using FocusTodo.Core.Enums;

namespace FocusTodo.Core.Models;

public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public TodoTaskStatus Status { get; set; } = TodoTaskStatus.NotStarted;
    public int EstimatedPomodoros { get; set; } = 1;
    public int CompletedPomodoros { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? CompletedAt { get; set; }
}
