using FocusTodo.Core.Models;
using FocusTodo.Core.Repositories;

namespace FocusTodo.Tests.Fakes;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks = new();

    public Task<List<TaskItem>> GetAllAsync()
    {
        return Task.FromResult(_tasks.Select(Clone).ToList());
    }

    public Task<TaskItem?> GetByIdAsync(Guid id)
    {
        var task = _tasks.FirstOrDefault(item => item.Id == id);
        return Task.FromResult(task is null ? null : Clone(task));
    }

    public Task AddAsync(TaskItem task)
    {
        _tasks.Add(Clone(task));
        return Task.CompletedTask;
    }

    public Task UpdateAsync(TaskItem task)
    {
        var index = _tasks.FindIndex(item => item.Id == task.Id);
        if (index >= 0)
        {
            _tasks[index] = Clone(task);
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        _tasks.RemoveAll(item => item.Id == id);
        return Task.CompletedTask;
    }

    private static TaskItem Clone(TaskItem task)
    {
        return new TaskItem
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            Status = task.Status,
            EstimatedPomodoros = task.EstimatedPomodoros,
            CompletedPomodoros = task.CompletedPomodoros,
            CreatedAt = task.CreatedAt,
            CompletedAt = task.CompletedAt
        };
    }
}
