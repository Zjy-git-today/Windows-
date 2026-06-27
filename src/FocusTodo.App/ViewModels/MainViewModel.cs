using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Core.Services;

namespace FocusTodo.App.ViewModels;

public class MainViewModel : ObservableObject
{
    private readonly TaskService _taskService;
    private readonly PomodoroService _pomodoroService;
    private readonly StatisticsService _statisticsService;
    private readonly DispatcherTimer _timer;
    private TaskItem? _selectedTask;
    private DailyStatistics? _todayStatistics;
    private string _newTaskTitle = string.Empty;
    private string _newTaskDescription = string.Empty;
    private TaskPriority _newTaskPriority = TaskPriority.Medium;
    private int _newTaskEstimatedPomodoros = 1;
    private int _focusMinutes = 25;
    private int _remainingSeconds;
    private bool _isTimerRunning;
    private string _statusMessage = "请选择任务并开始专注";

    public MainViewModel(TaskService taskService, PomodoroService pomodoroService, StatisticsService statisticsService)
    {
        _taskService = taskService;
        _pomodoroService = pomodoroService;
        _statisticsService = statisticsService;
        Tasks = new ObservableCollection<TaskItem>();
        _remainingSeconds = _focusMinutes * 60;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += TimerOnTick;
        AddTaskCommand = new RelayCommand(AddTaskAsync);
        DeleteTaskCommand = new RelayCommand(DeleteSelectedTaskAsync, () => SelectedTask is not null);
        StartPomodoroCommand = new RelayCommand(StartPomodoroAsync, () => SelectedTask is not null && !_isTimerRunning);
        PausePomodoroCommand = new RelayCommand(PausePomodoroAsync, () => _isTimerRunning);
        CompletePomodoroCommand = new RelayCommand(CompletePomodoroAsync, () => SelectedTask is not null);
    }

    public ObservableCollection<TaskItem> Tasks { get; }
    public Array Priorities => Enum.GetValues(typeof(TaskPriority));
    public RelayCommand AddTaskCommand { get; }
    public RelayCommand DeleteTaskCommand { get; }
    public RelayCommand StartPomodoroCommand { get; }
    public RelayCommand PausePomodoroCommand { get; }
    public RelayCommand CompletePomodoroCommand { get; }

    public TaskItem? SelectedTask
    {
        get => _selectedTask;
        set
        {
            if (SetProperty(ref _selectedTask, value))
            {
                DeleteTaskCommand.RaiseCanExecuteChanged();
                StartPomodoroCommand.RaiseCanExecuteChanged();
                CompletePomodoroCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public DailyStatistics? TodayStatistics
    {
        get => _todayStatistics;
        set => SetProperty(ref _todayStatistics, value);
    }

    public string NewTaskTitle
    {
        get => _newTaskTitle;
        set => SetProperty(ref _newTaskTitle, value);
    }

    public string NewTaskDescription
    {
        get => _newTaskDescription;
        set => SetProperty(ref _newTaskDescription, value);
    }

    public TaskPriority NewTaskPriority
    {
        get => _newTaskPriority;
        set => SetProperty(ref _newTaskPriority, value);
    }

    public int NewTaskEstimatedPomodoros
    {
        get => _newTaskEstimatedPomodoros;
        set => SetProperty(ref _newTaskEstimatedPomodoros, value);
    }

    public int FocusMinutes
    {
        get => _focusMinutes;
        set
        {
            if (SetProperty(ref _focusMinutes, Math.Max(1, value)))
            {
                RemainingSeconds = _focusMinutes * 60;
            }
        }
    }

    public int RemainingSeconds
    {
        get => _remainingSeconds;
        set
        {
            if (SetProperty(ref _remainingSeconds, value))
            {
                OnPropertyChanged(nameof(RemainingTimeText));
            }
        }
    }

    public string RemainingTimeText => TimeSpan.FromSeconds(RemainingSeconds).ToString(@"mm\:ss");

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public async Task LoadAsync()
    {
        var selectedTaskId = SelectedTask?.Id;

        Tasks.Clear();
        var tasks = await _taskService.GetAllTasksAsync();
        foreach (var task in tasks)
        {
            Tasks.Add(task);
        }

        SelectedTask = selectedTaskId.HasValue
            ? Tasks.FirstOrDefault(task => task.Id == selectedTaskId.Value)
            : null;
        await RefreshStatisticsAsync();
    }

    private async Task AddTaskAsync()
    {
        try
        {
            var task = await _taskService.CreateTaskAsync(NewTaskTitle, NewTaskDescription, NewTaskPriority, NewTaskEstimatedPomodoros);
            Tasks.Insert(0, task);
            NewTaskTitle = string.Empty;
            NewTaskDescription = string.Empty;
            NewTaskPriority = TaskPriority.Medium;
            NewTaskEstimatedPomodoros = 1;
            StatusMessage = "任务已创建";
            await RefreshStatisticsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "输入校验", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async Task DeleteSelectedTaskAsync()
    {
        if (SelectedTask is null)
        {
            return;
        }

        await _taskService.DeleteTaskAsync(SelectedTask.Id);
        Tasks.Remove(SelectedTask);
        SelectedTask = null;
        StatusMessage = "任务已删除";
        await RefreshStatisticsAsync();
    }

    private Task StartPomodoroAsync()
    {
        if (SelectedTask is null)
        {
            MessageBox.Show("请先选择任务", "番茄钟", MessageBoxButton.OK, MessageBoxImage.Information);
            return Task.CompletedTask;
        }

        RemainingSeconds = FocusMinutes * 60;
        _isTimerRunning = true;
        _timer.Start();
        StatusMessage = $"正在专注：{SelectedTask.Title}";
        StartPomodoroCommand.RaiseCanExecuteChanged();
        PausePomodoroCommand.RaiseCanExecuteChanged();
        return Task.CompletedTask;
    }

    private Task PausePomodoroAsync()
    {
        _timer.Stop();
        _isTimerRunning = false;
        StatusMessage = "番茄钟已暂停";
        StartPomodoroCommand.RaiseCanExecuteChanged();
        PausePomodoroCommand.RaiseCanExecuteChanged();
        return Task.CompletedTask;
    }

    private async Task CompletePomodoroAsync()
    {
        if (SelectedTask is null)
        {
            MessageBox.Show("请先选择任务", "番茄钟", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            _timer.Stop();
            _isTimerRunning = false;
            await _pomodoroService.CompletePomodoroAsync(SelectedTask.Id, FocusMinutes);
            await LoadAsync();
            StatusMessage = "本次番茄钟已完成";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "番茄钟", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            RemainingSeconds = FocusMinutes * 60;
            StartPomodoroCommand.RaiseCanExecuteChanged();
            PausePomodoroCommand.RaiseCanExecuteChanged();
        }
    }

    private async void TimerOnTick(object? sender, EventArgs e)
    {
        if (RemainingSeconds > 0)
        {
            RemainingSeconds -= 1;
            return;
        }

        await CompletePomodoroAsync();
    }

    private async Task RefreshStatisticsAsync()
    {
        TodayStatistics = await _statisticsService.GetDailyStatisticsAsync(DateOnly.FromDateTime(DateTime.Now));
    }
}
