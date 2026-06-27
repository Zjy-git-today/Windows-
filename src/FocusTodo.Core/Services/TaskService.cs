using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Core.Repositories;
using FocusTodo.Core.Validators;

namespace FocusTodo.Core.Services;

public class TaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<TaskItem> CreateTaskAsync(string title, string description, TaskPriority priority, int estimatedPomodoros)
    {
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description.Trim(),
            Priority = priority,
            Status = TodoTaskStatus.NotStarted,
            EstimatedPomodoros = estimatedPomodoros,
            CompletedPomodoros = 0,
            CreatedAt = DateTime.Now,
            CompletedAt = null
        };

        var validation = TaskValidator.Validate(task);
        if (!validation.IsValid)
        {
            throw new ArgumentException(string.Join("; ", validation.Errors));
        }

        await _taskRepository.AddAsync(task);
        return task;
    }

    public Task<List<TaskItem>> GetAllTasksAsync()
    {
        return _taskRepository.GetAllAsync();
    }

    public async Task UpdateTaskAsync(TaskItem task)
    {
        var validation = TaskValidator.Validate(task);
        if (!validation.IsValid)
        {
            throw new ArgumentException(string.Join("; ", validation.Errors));
        }

        await _taskRepository.UpdateAsync(task);
    }

    public Task DeleteTaskAsync(Guid id)
    {
        return _taskRepository.DeleteAsync(id);
    }

    public async Task CompleteTaskAsync(Guid id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null)
        {
            throw new InvalidOperationException("任务不存在");
        }

        task.Status = TodoTaskStatus.Completed;
        task.CompletedAt = DateTime.Now;
        await _taskRepository.UpdateAsync(task);
    }
}
