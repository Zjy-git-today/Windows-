using FocusTodo.App.ViewModels;
using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Core.Services;
using FocusTodo.Tests.Fakes;

namespace FocusTodo.Tests;

public class MainViewModelTests
{
    [Fact]
    public async Task LoadAsync_RestoresSelectedTaskFromReloadedCollection()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        var taskService = new TaskService(taskRepository);
        var pomodoroService = new PomodoroService(taskRepository, sessionRepository);
        var statisticsService = new StatisticsService(taskRepository, sessionRepository);
        var created = await taskService.CreateTaskAsync("选择状态测试", "", TaskPriority.Medium, 2);
        var viewModel = new MainViewModel(taskService, pomodoroService, statisticsService);
        await viewModel.LoadAsync();
        var oldSelection = Assert.Single(viewModel.Tasks);
        viewModel.SelectedTask = oldSelection;
        await taskRepository.UpdateAsync(new TaskItem
        {
            Id = created.Id,
            Title = "重新加载后的任务",
            Description = created.Description,
            Priority = created.Priority,
            Status = TodoTaskStatus.InProgress,
            EstimatedPomodoros = created.EstimatedPomodoros,
            CompletedPomodoros = 1,
            CreatedAt = created.CreatedAt
        });

        await viewModel.LoadAsync();

        Assert.NotNull(viewModel.SelectedTask);
        Assert.Equal(created.Id, viewModel.SelectedTask.Id);
        Assert.Contains(viewModel.SelectedTask, viewModel.Tasks);
        Assert.NotSame(oldSelection, viewModel.SelectedTask);
    }
}
