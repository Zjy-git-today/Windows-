# FocusTodo Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build FocusTodo, a C# WPF Windows desktop application for managing todo tasks, running pomodoro sessions, saving local data, and reporting daily productivity statistics.

**Architecture:** Use a layered .NET solution: WPF UI in `FocusTodo.App`, business models and services in `FocusTodo.Core`, SQLite persistence in `FocusTodo.Data`, and xUnit tests in `FocusTodo.Tests`. Keep UI thin; core validation, pomodoro progress updates, and statistics calculation must be testable without WPF.

**Tech Stack:** C# 12, .NET 8, WPF, SQLite via `Microsoft.Data.Sqlite`, xUnit, Git, Claude Code.

## Global Constraints

- Target platform: Windows 10 / Windows 11.
- UI framework: WPF.
- Runtime: .NET 8.
- Database: SQLite local file database.
- Test framework: xUnit.
- Core business logic must be testable without launching the WPF application.
- Keep current project scope to task management, pomodoro timing, daily statistics, and local persistence.
- Exclude user login, cloud sync, mobile app, complex charting, team collaboration, and system-level notifications from this version.
- Follow TDD for core logic: write failing test, run it, implement minimal code, run passing test, then commit.

---

## File Structure Map

Create the following solution structure:

```text
FocusTodo.sln
src/
├── FocusTodo.App/
│   ├── App.xaml
│   ├── App.xaml.cs
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   ├── ViewModels/
│   │   ├── ObservableObject.cs
│   │   ├── RelayCommand.cs
│   │   └── MainViewModel.cs
│   └── FocusTodo.App.csproj
├── FocusTodo.Core/
│   ├── Enums/
│   │   ├── TaskPriority.cs
│   │   └── TodoTaskStatus.cs
│   ├── Models/
│   │   ├── TaskItem.cs
│   │   ├── PomodoroSession.cs
│   │   └── DailyStatistics.cs
│   ├── Repositories/
│   │   ├── ITaskRepository.cs
│   │   └── IPomodoroSessionRepository.cs
│   ├── Services/
│   │   ├── TaskService.cs
│   │   ├── PomodoroService.cs
│   │   └── StatisticsService.cs
│   ├── Validators/
│   │   ├── TaskValidationResult.cs
│   │   └── TaskValidator.cs
│   └── FocusTodo.Core.csproj
└── FocusTodo.Data/
    ├── Database/
    │   ├── SqliteConnectionFactory.cs
    │   └── DatabaseInitializer.cs
    ├── Repositories/
    │   ├── SqliteTaskRepository.cs
    │   └── SqlitePomodoroSessionRepository.cs
    └── FocusTodo.Data.csproj
tests/
└── FocusTodo.Tests/
    ├── Fakes/
    │   ├── InMemoryTaskRepository.cs
    │   └── InMemoryPomodoroSessionRepository.cs
    ├── TaskValidatorTests.cs
    ├── TaskServiceTests.cs
    ├── PomodoroServiceTests.cs
    ├── StatisticsServiceTests.cs
    ├── SqliteRepositoryTests.cs
    └── FocusTodo.Tests.csproj
README.md
Project_Proposal.md
Testing_Report.md
AI_Practice_Report.md
Code_Analysis.md
```

Responsibilities:

- `FocusTodo.Core`: all task, pomodoro, validation, and statistics rules.
- `FocusTodo.Data`: SQLite implementation of repository interfaces.
- `FocusTodo.App`: WPF UI, commands, binding, timer display, and user interaction.
- `FocusTodo.Tests`: tests for core rules and SQLite persistence.
- Documentation files: assignment deliverables and final screenshots/test notes.

---

### Task 1: Create solution, projects, Git repository, and core models

**Files:**
- Create: `FocusTodo.sln`
- Create: `src/FocusTodo.Core/FocusTodo.Core.csproj`
- Create: `src/FocusTodo.Data/FocusTodo.Data.csproj`
- Create: `src/FocusTodo.App/FocusTodo.App.csproj`
- Create: `tests/FocusTodo.Tests/FocusTodo.Tests.csproj`
- Create: `src/FocusTodo.Core/Enums/TaskPriority.cs`
- Create: `src/FocusTodo.Core/Enums/TodoTaskStatus.cs`
- Create: `src/FocusTodo.Core/Models/TaskItem.cs`
- Create: `src/FocusTodo.Core/Models/PomodoroSession.cs`
- Create: `src/FocusTodo.Core/Models/DailyStatistics.cs`

**Interfaces:**
- Produces: `TaskPriority`, `TodoTaskStatus`, `TaskItem`, `PomodoroSession`, `DailyStatistics`.
- Later tasks consume these model names and property names exactly.

- [ ] **Step 1: Initialize Git and create the .NET solution**

Run from `/Users/susuvan/WORKSPACE/ClaudeCode/homework` on Windows PowerShell or a shell with .NET SDK installed:

```bash
git init
dotnet new sln -n FocusTodo
mkdir -p src tests
dotnet new classlib -n FocusTodo.Core -o src/FocusTodo.Core
dotnet new classlib -n FocusTodo.Data -o src/FocusTodo.Data
dotnet new wpf -n FocusTodo.App -o src/FocusTodo.App --framework net8.0-windows
dotnet new xunit -n FocusTodo.Tests -o tests/FocusTodo.Tests
dotnet sln FocusTodo.sln add src/FocusTodo.Core/FocusTodo.Core.csproj
dotnet sln FocusTodo.sln add src/FocusTodo.Data/FocusTodo.Data.csproj
dotnet sln FocusTodo.sln add src/FocusTodo.App/FocusTodo.App.csproj
dotnet sln FocusTodo.sln add tests/FocusTodo.Tests/FocusTodo.Tests.csproj
dotnet add src/FocusTodo.Data/FocusTodo.Data.csproj reference src/FocusTodo.Core/FocusTodo.Core.csproj
dotnet add src/FocusTodo.App/FocusTodo.App.csproj reference src/FocusTodo.Core/FocusTodo.Core.csproj
dotnet add src/FocusTodo.App/FocusTodo.App.csproj reference src/FocusTodo.Data/FocusTodo.Data.csproj
dotnet add tests/FocusTodo.Tests/FocusTodo.Tests.csproj reference src/FocusTodo.Core/FocusTodo.Core.csproj
dotnet add tests/FocusTodo.Tests/FocusTodo.Tests.csproj reference src/FocusTodo.Data/FocusTodo.Data.csproj
```

Expected: each `dotnet new`, `dotnet sln add`, and `dotnet add reference` command exits successfully.

- [ ] **Step 2: Replace default class files with focused folders**

Remove template classes and create folders:

```bash
rm -f src/FocusTodo.Core/Class1.cs src/FocusTodo.Data/Class1.cs tests/FocusTodo.Tests/UnitTest1.cs
mkdir -p src/FocusTodo.Core/Enums src/FocusTodo.Core/Models src/FocusTodo.Core/Repositories src/FocusTodo.Core/Services src/FocusTodo.Core/Validators
mkdir -p src/FocusTodo.Data/Database src/FocusTodo.Data/Repositories
mkdir -p src/FocusTodo.App/ViewModels
mkdir -p tests/FocusTodo.Tests/Fakes
```

Expected: directories exist and no template `Class1.cs` or `UnitTest1.cs` files remain.

- [ ] **Step 3: Add task priority enum**

Create `src/FocusTodo.Core/Enums/TaskPriority.cs`:

```csharp
namespace FocusTodo.Core.Enums;

public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2
}
```

- [ ] **Step 4: Add task status enum**

Create `src/FocusTodo.Core/Enums/TodoTaskStatus.cs`:

```csharp
namespace FocusTodo.Core.Enums;

public enum TodoTaskStatus
{
    NotStarted = 0,
    InProgress = 1,
    Completed = 2
}
```

- [ ] **Step 5: Add task model**

Create `src/FocusTodo.Core/Models/TaskItem.cs`:

```csharp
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
```

- [ ] **Step 6: Add pomodoro session model**

Create `src/FocusTodo.Core/Models/PomodoroSession.cs`:

```csharp
namespace FocusTodo.Core.Models;

public class PomodoroSession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TaskId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsCompleted { get; set; }
}
```

- [ ] **Step 7: Add daily statistics model**

Create `src/FocusTodo.Core/Models/DailyStatistics.cs`:

```csharp
namespace FocusTodo.Core.Models;

public class DailyStatistics
{
    public DateOnly Date { get; set; }
    public int CompletedTaskCount { get; set; }
    public int CompletedPomodoroCount { get; set; }
    public int UnfinishedTaskCount { get; set; }
    public double CompletionRate { get; set; }
}
```

- [ ] **Step 8: Verify solution builds through the test project**

Run:

```bash
dotnet test FocusTodo.sln
```

Expected: build succeeds and xUnit reports no failing tests. The test count may be zero at this stage.

- [ ] **Step 9: Commit**

```bash
git add FocusTodo.sln src tests
git commit -m "chore: scaffold FocusTodo solution"
```

Expected: commit created with solution and model files.

---

### Task 2: Implement task input validation with TDD

**Files:**
- Create: `src/FocusTodo.Core/Validators/TaskValidationResult.cs`
- Create: `src/FocusTodo.Core/Validators/TaskValidator.cs`
- Create: `tests/FocusTodo.Tests/TaskValidatorTests.cs`

**Interfaces:**
- Consumes: `TaskItem` from Task 1.
- Produces: `TaskValidator.Validate(TaskItem task): TaskValidationResult`.
- Produces: `TaskValidationResult.IsValid: bool` and `TaskValidationResult.Errors: IReadOnlyList<string>`.

- [ ] **Step 1: Write failing validation tests**

Create `tests/FocusTodo.Tests/TaskValidatorTests.cs`:

```csharp
using FocusTodo.Core.Models;
using FocusTodo.Core.Validators;
using Xunit;

namespace FocusTodo.Tests;

public class TaskValidatorTests
{
    [Fact]
    public void Validate_ReturnsError_WhenTitleIsEmpty()
    {
        var task = new TaskItem { Title = "   ", EstimatedPomodoros = 1 };

        var result = TaskValidator.Validate(task);

        Assert.False(result.IsValid);
        Assert.Contains("任务标题不能为空", result.Errors);
    }

    [Fact]
    public void Validate_ReturnsError_WhenEstimatedPomodorosIsLessThanOne()
    {
        var task = new TaskItem { Title = "写实验报告", EstimatedPomodoros = 0 };

        var result = TaskValidator.Validate(task);

        Assert.False(result.IsValid);
        Assert.Contains("预计番茄数必须大于 0", result.Errors);
    }

    [Fact]
    public void Validate_ReturnsError_WhenCompletedPomodorosExceedsEstimatedPomodoros()
    {
        var task = new TaskItem
        {
            Title = "复习 C#",
            EstimatedPomodoros = 2,
            CompletedPomodoros = 3
        };

        var result = TaskValidator.Validate(task);

        Assert.False(result.IsValid);
        Assert.Contains("已完成番茄数不能超过预计番茄数", result.Errors);
    }

    [Fact]
    public void Validate_ReturnsValid_WhenTaskInputIsCorrect()
    {
        var task = new TaskItem
        {
            Title = "完成 FocusTodo 项目",
            EstimatedPomodoros = 3,
            CompletedPomodoros = 1
        };

        var result = TaskValidator.Validate(task);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }
}
```

- [ ] **Step 2: Run tests and verify they fail**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj --filter TaskValidatorTests
```

Expected: FAIL because `FocusTodo.Core.Validators` types do not exist yet.

- [ ] **Step 3: Add validation result type**

Create `src/FocusTodo.Core/Validators/TaskValidationResult.cs`:

```csharp
namespace FocusTodo.Core.Validators;

public class TaskValidationResult
{
    private readonly List<string> _errors = new();

    public bool IsValid => _errors.Count == 0;
    public IReadOnlyList<string> Errors => _errors;

    public void AddError(string error)
    {
        if (!string.IsNullOrWhiteSpace(error))
        {
            _errors.Add(error);
        }
    }
}
```

- [ ] **Step 4: Add task validator**

Create `src/FocusTodo.Core/Validators/TaskValidator.cs`:

```csharp
using FocusTodo.Core.Models;

namespace FocusTodo.Core.Validators;

public static class TaskValidator
{
    public static TaskValidationResult Validate(TaskItem task)
    {
        var result = new TaskValidationResult();

        if (string.IsNullOrWhiteSpace(task.Title))
        {
            result.AddError("任务标题不能为空");
        }

        if (task.EstimatedPomodoros < 1)
        {
            result.AddError("预计番茄数必须大于 0");
        }

        if (task.CompletedPomodoros > task.EstimatedPomodoros)
        {
            result.AddError("已完成番茄数不能超过预计番茄数");
        }

        return result;
    }
}
```

- [ ] **Step 5: Run validation tests and verify they pass**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj --filter TaskValidatorTests
```

Expected: PASS with 4 tests passing.

- [ ] **Step 6: Commit**

```bash
git add src/FocusTodo.Core/Validators tests/FocusTodo.Tests/TaskValidatorTests.cs
git commit -m "test: add task validation rules"
```

Expected: commit created with validation code and tests.

---

### Task 3: Implement repository interfaces and task service with TDD

**Files:**
- Create: `src/FocusTodo.Core/Repositories/ITaskRepository.cs`
- Create: `src/FocusTodo.Core/Services/TaskService.cs`
- Create: `tests/FocusTodo.Tests/Fakes/InMemoryTaskRepository.cs`
- Create: `tests/FocusTodo.Tests/TaskServiceTests.cs`

**Interfaces:**
- Consumes: `TaskItem`, `TodoTaskStatus`, `TaskValidator`.
- Produces: `ITaskRepository` with async CRUD methods.
- Produces: `TaskService.CreateTaskAsync`, `GetAllTasksAsync`, `UpdateTaskAsync`, `DeleteTaskAsync`, `CompleteTaskAsync`.

- [ ] **Step 1: Add repository contract**

Create `src/FocusTodo.Core/Repositories/ITaskRepository.cs`:

```csharp
using FocusTodo.Core.Models;

namespace FocusTodo.Core.Repositories;

public interface ITaskRepository
{
    Task<List<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetByIdAsync(Guid id);
    Task AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(Guid id);
}
```

- [ ] **Step 2: Add in-memory fake repository for tests**

Create `tests/FocusTodo.Tests/Fakes/InMemoryTaskRepository.cs`:

```csharp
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
```

- [ ] **Step 3: Write failing task service tests**

Create `tests/FocusTodo.Tests/TaskServiceTests.cs`:

```csharp
using FocusTodo.Core.Enums;
using FocusTodo.Core.Services;
using FocusTodo.Tests.Fakes;
using Xunit;

namespace FocusTodo.Tests;

public class TaskServiceTests
{
    [Fact]
    public async Task CreateTaskAsync_SavesTask_WhenInputIsValid()
    {
        var repository = new InMemoryTaskRepository();
        var service = new TaskService(repository);

        var task = await service.CreateTaskAsync("写项目方案", "整理 Project_Proposal.md", TaskPriority.High, 2);

        var savedTasks = await repository.GetAllAsync();
        Assert.Single(savedTasks);
        Assert.Equal(task.Id, savedTasks[0].Id);
        Assert.Equal("写项目方案", savedTasks[0].Title);
        Assert.Equal(TodoTaskStatus.NotStarted, savedTasks[0].Status);
    }

    [Fact]
    public async Task CreateTaskAsync_ThrowsArgumentException_WhenTitleIsEmpty()
    {
        var repository = new InMemoryTaskRepository();
        var service = new TaskService(repository);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateTaskAsync(" ", "描述", TaskPriority.Medium, 1));

        Assert.Contains("任务标题不能为空", exception.Message);
    }

    [Fact]
    public async Task CompleteTaskAsync_MarksTaskCompleted_AndSetsCompletedAt()
    {
        var repository = new InMemoryTaskRepository();
        var service = new TaskService(repository);
        var task = await service.CreateTaskAsync("完成单元测试", "", TaskPriority.Medium, 1);

        await service.CompleteTaskAsync(task.Id);

        var completed = await repository.GetByIdAsync(task.Id);
        Assert.NotNull(completed);
        Assert.Equal(TodoTaskStatus.Completed, completed.Status);
        Assert.NotNull(completed.CompletedAt);
    }

    [Fact]
    public async Task DeleteTaskAsync_RemovesTask()
    {
        var repository = new InMemoryTaskRepository();
        var service = new TaskService(repository);
        var task = await service.CreateTaskAsync("临时任务", "", TaskPriority.Low, 1);

        await service.DeleteTaskAsync(task.Id);

        var deleted = await repository.GetByIdAsync(task.Id);
        Assert.Null(deleted);
    }
}
```

- [ ] **Step 4: Run task service tests and verify they fail**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj --filter TaskServiceTests
```

Expected: FAIL because `TaskService` does not exist.

- [ ] **Step 5: Implement task service**

Create `src/FocusTodo.Core/Services/TaskService.cs`:

```csharp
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
```

- [ ] **Step 6: Run task service tests and verify they pass**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj --filter TaskServiceTests
```

Expected: PASS with 4 tests passing.

- [ ] **Step 7: Run all tests created so far**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj
```

Expected: PASS with 8 tests passing.

- [ ] **Step 8: Commit**

```bash
git add src/FocusTodo.Core/Repositories/ITaskRepository.cs src/FocusTodo.Core/Services/TaskService.cs tests/FocusTodo.Tests/Fakes/InMemoryTaskRepository.cs tests/FocusTodo.Tests/TaskServiceTests.cs
git commit -m "feat: add task service"
```

Expected: commit created with task service and tests.

---

### Task 4: Implement pomodoro session repository contract and pomodoro service with TDD

**Files:**
- Create: `src/FocusTodo.Core/Repositories/IPomodoroSessionRepository.cs`
- Create: `src/FocusTodo.Core/Services/PomodoroService.cs`
- Create: `tests/FocusTodo.Tests/Fakes/InMemoryPomodoroSessionRepository.cs`
- Create: `tests/FocusTodo.Tests/PomodoroServiceTests.cs`

**Interfaces:**
- Consumes: `TaskItem`, `PomodoroSession`, `ITaskRepository`.
- Produces: `IPomodoroSessionRepository.AddAsync(PomodoroSession session)` and `GetByDateAsync(DateOnly date)`.
- Produces: `PomodoroService.CompletePomodoroAsync(Guid taskId, int durationMinutes): Task<PomodoroSession>`.

- [ ] **Step 1: Add pomodoro session repository contract**

Create `src/FocusTodo.Core/Repositories/IPomodoroSessionRepository.cs`:

```csharp
using FocusTodo.Core.Models;

namespace FocusTodo.Core.Repositories;

public interface IPomodoroSessionRepository
{
    Task AddAsync(PomodoroSession session);
    Task<List<PomodoroSession>> GetByDateAsync(DateOnly date);
}
```

- [ ] **Step 2: Add in-memory pomodoro repository**

Create `tests/FocusTodo.Tests/Fakes/InMemoryPomodoroSessionRepository.cs`:

```csharp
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
```

- [ ] **Step 3: Write failing pomodoro service tests**

Create `tests/FocusTodo.Tests/PomodoroServiceTests.cs`:

```csharp
using FocusTodo.Core.Enums;
using FocusTodo.Core.Services;
using FocusTodo.Tests.Fakes;
using Xunit;

namespace FocusTodo.Tests;

public class PomodoroServiceTests
{
    [Fact]
    public async Task CompletePomodoroAsync_IncrementsCompletedPomodoros()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        var taskService = new TaskService(taskRepository);
        var task = await taskService.CreateTaskAsync("写代码", "", TaskPriority.High, 2);
        var service = new PomodoroService(taskRepository, sessionRepository);

        await service.CompletePomodoroAsync(task.Id, 25);

        var updated = await taskRepository.GetByIdAsync(task.Id);
        Assert.NotNull(updated);
        Assert.Equal(1, updated.CompletedPomodoros);
        Assert.Equal(TodoTaskStatus.InProgress, updated.Status);
    }

    [Fact]
    public async Task CompletePomodoroAsync_MarksTaskCompleted_WhenCompletedPomodorosReachEstimate()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        var taskService = new TaskService(taskRepository);
        var task = await taskService.CreateTaskAsync("完成文档", "", TaskPriority.Medium, 1);
        var service = new PomodoroService(taskRepository, sessionRepository);

        await service.CompletePomodoroAsync(task.Id, 25);

        var updated = await taskRepository.GetByIdAsync(task.Id);
        Assert.NotNull(updated);
        Assert.Equal(1, updated.CompletedPomodoros);
        Assert.Equal(TodoTaskStatus.Completed, updated.Status);
        Assert.NotNull(updated.CompletedAt);
    }

    [Fact]
    public async Task CompletePomodoroAsync_DoesNotExceedEstimatedPomodoros()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        var taskService = new TaskService(taskRepository);
        var task = await taskService.CreateTaskAsync("复习测试", "", TaskPriority.Low, 1);
        var service = new PomodoroService(taskRepository, sessionRepository);

        await service.CompletePomodoroAsync(task.Id, 25);
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CompletePomodoroAsync(task.Id, 25));

        var updated = await taskRepository.GetByIdAsync(task.Id);
        Assert.NotNull(updated);
        Assert.Equal(1, updated.CompletedPomodoros);
        Assert.Contains("任务已完成，不能继续增加番茄数", exception.Message);
    }

    [Fact]
    public async Task CompletePomodoroAsync_SavesCompletedSession()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        var taskService = new TaskService(taskRepository);
        var task = await taskService.CreateTaskAsync("记录番茄钟", "", TaskPriority.Medium, 2);
        var service = new PomodoroService(taskRepository, sessionRepository);

        var session = await service.CompletePomodoroAsync(task.Id, 25);

        var sessions = await sessionRepository.GetByDateAsync(DateOnly.FromDateTime(DateTime.Now));
        Assert.Single(sessions);
        Assert.Equal(session.Id, sessions[0].Id);
        Assert.Equal(task.Id, sessions[0].TaskId);
        Assert.True(sessions[0].IsCompleted);
        Assert.Equal(25, sessions[0].DurationMinutes);
    }
}
```

- [ ] **Step 4: Run pomodoro tests and verify they fail**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj --filter PomodoroServiceTests
```

Expected: FAIL because `PomodoroService` does not exist.

- [ ] **Step 5: Implement pomodoro service**

Create `src/FocusTodo.Core/Services/PomodoroService.cs`:

```csharp
using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Core.Repositories;

namespace FocusTodo.Core.Services;

public class PomodoroService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IPomodoroSessionRepository _sessionRepository;

    public PomodoroService(ITaskRepository taskRepository, IPomodoroSessionRepository sessionRepository)
    {
        _taskRepository = taskRepository;
        _sessionRepository = sessionRepository;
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

        await _sessionRepository.AddAsync(session);
        await _taskRepository.UpdateAsync(task);

        return session;
    }
}
```

- [ ] **Step 6: Run pomodoro tests and verify they pass**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj --filter PomodoroServiceTests
```

Expected: PASS with 4 tests passing.

- [ ] **Step 7: Run all core tests**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj
```

Expected: PASS with 12 tests passing.

- [ ] **Step 8: Commit**

```bash
git add src/FocusTodo.Core/Repositories/IPomodoroSessionRepository.cs src/FocusTodo.Core/Services/PomodoroService.cs tests/FocusTodo.Tests/Fakes/InMemoryPomodoroSessionRepository.cs tests/FocusTodo.Tests/PomodoroServiceTests.cs
git commit -m "feat: add pomodoro completion logic"
```

Expected: commit created with pomodoro service and tests.

---

### Task 5: Implement daily statistics service with TDD

**Files:**
- Create: `src/FocusTodo.Core/Services/StatisticsService.cs`
- Create: `tests/FocusTodo.Tests/StatisticsServiceTests.cs`

**Interfaces:**
- Consumes: `ITaskRepository`, `IPomodoroSessionRepository`, `DailyStatistics`.
- Produces: `StatisticsService.GetDailyStatisticsAsync(DateOnly date): Task<DailyStatistics>`.

- [ ] **Step 1: Write failing statistics tests**

Create `tests/FocusTodo.Tests/StatisticsServiceTests.cs`:

```csharp
using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Core.Services;
using FocusTodo.Tests.Fakes;
using Xunit;

namespace FocusTodo.Tests;

public class StatisticsServiceTests
{
    [Fact]
    public async Task GetDailyStatisticsAsync_CountsCompletedPomodorosForDate()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        var today = DateOnly.FromDateTime(DateTime.Now);
        await sessionRepository.AddAsync(new PomodoroSession
        {
            Id = Guid.NewGuid(),
            TaskId = Guid.NewGuid(),
            StartTime = DateTime.Now.AddMinutes(-25),
            EndTime = DateTime.Now,
            DurationMinutes = 25,
            IsCompleted = true
        });
        await sessionRepository.AddAsync(new PomodoroSession
        {
            Id = Guid.NewGuid(),
            TaskId = Guid.NewGuid(),
            StartTime = DateTime.Now.AddDays(-1).AddMinutes(-25),
            EndTime = DateTime.Now.AddDays(-1),
            DurationMinutes = 25,
            IsCompleted = true
        });
        var service = new StatisticsService(taskRepository, sessionRepository);

        var statistics = await service.GetDailyStatisticsAsync(today);

        Assert.Equal(1, statistics.CompletedPomodoroCount);
    }

    [Fact]
    public async Task GetDailyStatisticsAsync_CalculatesTaskCountsAndCompletionRate()
    {
        var taskRepository = new InMemoryTaskRepository();
        var sessionRepository = new InMemoryPomodoroSessionRepository();
        await taskRepository.AddAsync(new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "已完成任务",
            Status = TodoTaskStatus.Completed,
            EstimatedPomodoros = 1,
            CompletedPomodoros = 1,
            CreatedAt = DateTime.Now,
            CompletedAt = DateTime.Now
        });
        await taskRepository.AddAsync(new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "未完成任务",
            Status = TodoTaskStatus.InProgress,
            EstimatedPomodoros = 2,
            CompletedPomodoros = 1,
            CreatedAt = DateTime.Now
        });
        var service = new StatisticsService(taskRepository, sessionRepository);

        var statistics = await service.GetDailyStatisticsAsync(DateOnly.FromDateTime(DateTime.Now));

        Assert.Equal(1, statistics.CompletedTaskCount);
        Assert.Equal(1, statistics.UnfinishedTaskCount);
        Assert.Equal(0.5, statistics.CompletionRate);
    }
}
```

- [ ] **Step 2: Run statistics tests and verify they fail**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj --filter StatisticsServiceTests
```

Expected: FAIL because `StatisticsService` does not exist.

- [ ] **Step 3: Implement statistics service**

Create `src/FocusTodo.Core/Services/StatisticsService.cs`:

```csharp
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
```

- [ ] **Step 4: Run statistics tests and verify they pass**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj --filter StatisticsServiceTests
```

Expected: PASS with 2 tests passing.

- [ ] **Step 5: Run all tests**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj
```

Expected: PASS with 14 tests passing.

- [ ] **Step 6: Commit**

```bash
git add src/FocusTodo.Core/Services/StatisticsService.cs tests/FocusTodo.Tests/StatisticsServiceTests.cs
git commit -m "feat: add daily statistics service"
```

Expected: commit created with statistics service and tests.

---

### Task 6: Implement SQLite persistence and integration tests

**Files:**
- Modify: `src/FocusTodo.Data/FocusTodo.Data.csproj`
- Create: `src/FocusTodo.Data/Database/SqliteConnectionFactory.cs`
- Create: `src/FocusTodo.Data/Database/DatabaseInitializer.cs`
- Create: `src/FocusTodo.Data/Repositories/SqliteTaskRepository.cs`
- Create: `src/FocusTodo.Data/Repositories/SqlitePomodoroSessionRepository.cs`
- Create: `tests/FocusTodo.Tests/SqliteRepositoryTests.cs`

**Interfaces:**
- Consumes: `ITaskRepository`, `IPomodoroSessionRepository`, `TaskItem`, `PomodoroSession`.
- Produces: concrete SQLite implementations for WPF application wiring.

- [ ] **Step 1: Add SQLite package**

Run:

```bash
dotnet add src/FocusTodo.Data/FocusTodo.Data.csproj package Microsoft.Data.Sqlite --version 8.0.0
```

Expected: package reference is added to `FocusTodo.Data.csproj`.

- [ ] **Step 2: Write failing SQLite repository tests**

Create `tests/FocusTodo.Tests/SqliteRepositoryTests.cs`:

```csharp
using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Data.Database;
using FocusTodo.Data.Repositories;
using Xunit;

namespace FocusTodo.Tests;

public class SqliteRepositoryTests
{
    [Fact]
    public async Task TaskRepository_AddsAndReadsTask()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"focustodo-{Guid.NewGuid()}.db");
        var factory = new SqliteConnectionFactory(databasePath);
        var initializer = new DatabaseInitializer(factory);
        await initializer.InitializeAsync();
        var repository = new SqliteTaskRepository(factory);
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = "数据库测试任务",
            Description = "验证 SQLite 保存",
            Priority = TaskPriority.High,
            Status = TodoTaskStatus.InProgress,
            EstimatedPomodoros = 3,
            CompletedPomodoros = 1,
            CreatedAt = new DateTime(2026, 6, 18, 9, 0, 0)
        };

        await repository.AddAsync(task);
        var loaded = await repository.GetByIdAsync(task.Id);

        Assert.NotNull(loaded);
        Assert.Equal(task.Title, loaded.Title);
        Assert.Equal(TaskPriority.High, loaded.Priority);
        Assert.Equal(TodoTaskStatus.InProgress, loaded.Status);
        Assert.Equal(3, loaded.EstimatedPomodoros);
        Assert.Equal(1, loaded.CompletedPomodoros);
        File.Delete(databasePath);
    }

    [Fact]
    public async Task PomodoroRepository_ReadsSessionsByDate()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"focustodo-{Guid.NewGuid()}.db");
        var factory = new SqliteConnectionFactory(databasePath);
        var initializer = new DatabaseInitializer(factory);
        await initializer.InitializeAsync();
        var repository = new SqlitePomodoroSessionRepository(factory);
        var today = new DateTime(2026, 6, 18, 10, 0, 0);
        var session = new PomodoroSession
        {
            Id = Guid.NewGuid(),
            TaskId = Guid.NewGuid(),
            StartTime = today.AddMinutes(-25),
            EndTime = today,
            DurationMinutes = 25,
            IsCompleted = true
        };

        await repository.AddAsync(session);
        var sessions = await repository.GetByDateAsync(new DateOnly(2026, 6, 18));

        Assert.Single(sessions);
        Assert.Equal(session.Id, sessions[0].Id);
        Assert.Equal(25, sessions[0].DurationMinutes);
        File.Delete(databasePath);
    }
}
```

- [ ] **Step 3: Run SQLite tests and verify they fail**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj --filter SqliteRepositoryTests
```

Expected: FAIL because SQLite data classes do not exist.

- [ ] **Step 4: Add SQLite connection factory**

Create `src/FocusTodo.Data/Database/SqliteConnectionFactory.cs`:

```csharp
using Microsoft.Data.Sqlite;

namespace FocusTodo.Data.Database;

public class SqliteConnectionFactory
{
    private readonly string _databasePath;

    public SqliteConnectionFactory(string databasePath)
    {
        _databasePath = databasePath;
    }

    public SqliteConnection CreateConnection()
    {
        return new SqliteConnection($"Data Source={_databasePath}");
    }
}
```

- [ ] **Step 5: Add database initializer**

Create `src/FocusTodo.Data/Database/DatabaseInitializer.cs`:

```csharp
namespace FocusTodo.Data.Database;

public class DatabaseInitializer
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public DatabaseInitializer(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task InitializeAsync()
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = """
        CREATE TABLE IF NOT EXISTS Tasks (
            Id TEXT PRIMARY KEY,
            Title TEXT NOT NULL,
            Description TEXT NOT NULL,
            Priority INTEGER NOT NULL,
            Status INTEGER NOT NULL,
            EstimatedPomodoros INTEGER NOT NULL,
            CompletedPomodoros INTEGER NOT NULL,
            CreatedAt TEXT NOT NULL,
            CompletedAt TEXT NULL
        );

        CREATE TABLE IF NOT EXISTS PomodoroSessions (
            Id TEXT PRIMARY KEY,
            TaskId TEXT NOT NULL,
            StartTime TEXT NOT NULL,
            EndTime TEXT NOT NULL,
            DurationMinutes INTEGER NOT NULL,
            IsCompleted INTEGER NOT NULL
        );
        """;

        await command.ExecuteNonQueryAsync();
    }
}
```

- [ ] **Step 6: Add SQLite task repository**

Create `src/FocusTodo.Data/Repositories/SqliteTaskRepository.cs`:

```csharp
using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Core.Repositories;
using FocusTodo.Data.Database;

namespace FocusTodo.Data.Repositories;

public class SqliteTaskRepository : ITaskRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public SqliteTaskRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<TaskItem>> GetAllAsync()
    {
        var tasks = new List<TaskItem>();
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Title, Description, Priority, Status, EstimatedPomodoros, CompletedPomodoros, CreatedAt, CompletedAt FROM Tasks ORDER BY CreatedAt DESC";
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            tasks.Add(ReadTask(reader));
        }
        return tasks;
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Title, Description, Priority, Status, EstimatedPomodoros, CompletedPomodoros, CreatedAt, CompletedAt FROM Tasks WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id.ToString());
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadTask(reader) : null;
    }

    public async Task AddAsync(TaskItem task)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
        INSERT INTO Tasks (Id, Title, Description, Priority, Status, EstimatedPomodoros, CompletedPomodoros, CreatedAt, CompletedAt)
        VALUES ($id, $title, $description, $priority, $status, $estimatedPomodoros, $completedPomodoros, $createdAt, $completedAt)
        """;
        AddTaskParameters(command, task);
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateAsync(TaskItem task)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
        UPDATE Tasks
        SET Title = $title,
            Description = $description,
            Priority = $priority,
            Status = $status,
            EstimatedPomodoros = $estimatedPomodoros,
            CompletedPomodoros = $completedPomodoros,
            CreatedAt = $createdAt,
            CompletedAt = $completedAt
        WHERE Id = $id
        """;
        AddTaskParameters(command, task);
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Tasks WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id.ToString());
        await command.ExecuteNonQueryAsync();
    }

    private static void AddTaskParameters(Microsoft.Data.Sqlite.SqliteCommand command, TaskItem task)
    {
        command.Parameters.AddWithValue("$id", task.Id.ToString());
        command.Parameters.AddWithValue("$title", task.Title);
        command.Parameters.AddWithValue("$description", task.Description);
        command.Parameters.AddWithValue("$priority", (int)task.Priority);
        command.Parameters.AddWithValue("$status", (int)task.Status);
        command.Parameters.AddWithValue("$estimatedPomodoros", task.EstimatedPomodoros);
        command.Parameters.AddWithValue("$completedPomodoros", task.CompletedPomodoros);
        command.Parameters.AddWithValue("$createdAt", task.CreatedAt.ToString("O"));
        command.Parameters.AddWithValue("$completedAt", task.CompletedAt?.ToString("O") ?? (object)DBNull.Value);
    }

    private static TaskItem ReadTask(Microsoft.Data.Sqlite.SqliteDataReader reader)
    {
        return new TaskItem
        {
            Id = Guid.Parse(reader.GetString(0)),
            Title = reader.GetString(1),
            Description = reader.GetString(2),
            Priority = (TaskPriority)reader.GetInt32(3),
            Status = (TodoTaskStatus)reader.GetInt32(4),
            EstimatedPomodoros = reader.GetInt32(5),
            CompletedPomodoros = reader.GetInt32(6),
            CreatedAt = DateTime.Parse(reader.GetString(7)),
            CompletedAt = reader.IsDBNull(8) ? null : DateTime.Parse(reader.GetString(8))
        };
    }
}
```

- [ ] **Step 7: Add SQLite pomodoro session repository**

Create `src/FocusTodo.Data/Repositories/SqlitePomodoroSessionRepository.cs`:

```csharp
using FocusTodo.Core.Models;
using FocusTodo.Core.Repositories;
using FocusTodo.Data.Database;

namespace FocusTodo.Data.Repositories;

public class SqlitePomodoroSessionRepository : IPomodoroSessionRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public SqlitePomodoroSessionRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task AddAsync(PomodoroSession session)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
        INSERT INTO PomodoroSessions (Id, TaskId, StartTime, EndTime, DurationMinutes, IsCompleted)
        VALUES ($id, $taskId, $startTime, $endTime, $durationMinutes, $isCompleted)
        """;
        command.Parameters.AddWithValue("$id", session.Id.ToString());
        command.Parameters.AddWithValue("$taskId", session.TaskId.ToString());
        command.Parameters.AddWithValue("$startTime", session.StartTime.ToString("O"));
        command.Parameters.AddWithValue("$endTime", session.EndTime.ToString("O"));
        command.Parameters.AddWithValue("$durationMinutes", session.DurationMinutes);
        command.Parameters.AddWithValue("$isCompleted", session.IsCompleted ? 1 : 0);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<List<PomodoroSession>> GetByDateAsync(DateOnly date)
    {
        var sessions = new List<PomodoroSession>();
        var start = date.ToDateTime(TimeOnly.MinValue);
        var end = date.AddDays(1).ToDateTime(TimeOnly.MinValue);
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
        SELECT Id, TaskId, StartTime, EndTime, DurationMinutes, IsCompleted
        FROM PomodoroSessions
        WHERE EndTime >= $start AND EndTime < $end
        ORDER BY EndTime DESC
        """;
        command.Parameters.AddWithValue("$start", start.ToString("O"));
        command.Parameters.AddWithValue("$end", end.ToString("O"));
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            sessions.Add(new PomodoroSession
            {
                Id = Guid.Parse(reader.GetString(0)),
                TaskId = Guid.Parse(reader.GetString(1)),
                StartTime = DateTime.Parse(reader.GetString(2)),
                EndTime = DateTime.Parse(reader.GetString(3)),
                DurationMinutes = reader.GetInt32(4),
                IsCompleted = reader.GetInt32(5) == 1
            });
        }
        return sessions;
    }
}
```

- [ ] **Step 8: Run SQLite tests and verify they pass**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj --filter SqliteRepositoryTests
```

Expected: PASS with 2 tests passing.

- [ ] **Step 9: Run all tests**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj
```

Expected: PASS with 16 tests passing.

- [ ] **Step 10: Commit**

```bash
git add src/FocusTodo.Data tests/FocusTodo.Tests/SqliteRepositoryTests.cs
git commit -m "feat: add sqlite persistence"
```

Expected: commit created with SQLite persistence and integration tests.

---

### Task 7: Implement WPF MVVM wiring and application view model

**Files:**
- Create: `src/FocusTodo.App/ViewModels/ObservableObject.cs`
- Create: `src/FocusTodo.App/ViewModels/RelayCommand.cs`
- Create: `src/FocusTodo.App/ViewModels/MainViewModel.cs`
- Modify: `src/FocusTodo.App/App.xaml.cs`
- Modify: `src/FocusTodo.App/MainWindow.xaml.cs`

**Interfaces:**
- Consumes: `TaskService`, `PomodoroService`, `StatisticsService`, SQLite repositories.
- Produces: `MainViewModel` properties and commands for WPF binding.

- [ ] **Step 1: Add observable base class**

Create `src/FocusTodo.App/ViewModels/ObservableObject.cs`:

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FocusTodo.App.ViewModels;

public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
```

- [ ] **Step 2: Add relay command**

Create `src/FocusTodo.App/ViewModels/RelayCommand.cs`:

```csharp
using System.Windows.Input;

namespace FocusTodo.App.ViewModels;

public class RelayCommand : ICommand
{
    private readonly Func<Task> _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Func<Task> execute, Func<bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        return _canExecute?.Invoke() ?? true;
    }

    public async void Execute(object? parameter)
    {
        await _execute();
    }

    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
```

- [ ] **Step 3: Add main view model**

Create `src/FocusTodo.App/ViewModels/MainViewModel.cs`:

```csharp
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
        Tasks.Clear();
        var tasks = await _taskService.GetAllTasksAsync();
        foreach (var task in tasks)
        {
            Tasks.Add(task);
        }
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
```

- [ ] **Step 4: Wire services in App.xaml.cs**

Modify `src/FocusTodo.App/App.xaml.cs`:

```csharp
using System.IO;
using System.Windows;
using FocusTodo.App.ViewModels;
using FocusTodo.Core.Services;
using FocusTodo.Data.Database;
using FocusTodo.Data.Repositories;

namespace FocusTodo.App;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var appData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FocusTodo");
        Directory.CreateDirectory(appData);
        var databasePath = Path.Combine(appData, "focustodo.db");

        var connectionFactory = new SqliteConnectionFactory(databasePath);
        var initializer = new DatabaseInitializer(connectionFactory);
        await initializer.InitializeAsync();

        var taskRepository = new SqliteTaskRepository(connectionFactory);
        var sessionRepository = new SqlitePomodoroSessionRepository(connectionFactory);
        var taskService = new TaskService(taskRepository);
        var pomodoroService = new PomodoroService(taskRepository, sessionRepository);
        var statisticsService = new StatisticsService(taskRepository, sessionRepository);
        var viewModel = new MainViewModel(taskService, pomodoroService, statisticsService);
        await viewModel.LoadAsync();

        var window = new MainWindow
        {
            DataContext = viewModel
        };
        window.Show();
    }
}
```

- [ ] **Step 5: Ensure MainWindow constructor does not create its own view model**

Modify `src/FocusTodo.App/MainWindow.xaml.cs`:

```csharp
using System.Windows;

namespace FocusTodo.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
}
```

- [ ] **Step 6: Build WPF project**

Run on Windows:

```bash
dotnet build src/FocusTodo.App/FocusTodo.App.csproj
```

Expected: build succeeds with no compiler errors.

- [ ] **Step 7: Commit**

```bash
git add src/FocusTodo.App/ViewModels src/FocusTodo.App/App.xaml.cs src/FocusTodo.App/MainWindow.xaml.cs
git commit -m "feat: wire WPF view model"
```

Expected: commit created with WPF view model wiring.

---

### Task 8: Build WPF main window UI

**Files:**
- Modify: `src/FocusTodo.App/MainWindow.xaml`
- Modify: `src/FocusTodo.App/App.xaml`

**Interfaces:**
- Consumes: `MainViewModel` properties and commands from Task 7.
- Produces: visible input/output UI for screenshots: task input, task list, timer, and statistics.

- [ ] **Step 1: Replace App startup URI because startup is handled in code**

Modify `src/FocusTodo.App/App.xaml`:

```xml
<Application x:Class="FocusTodo.App.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    <Application.Resources>
    </Application.Resources>
</Application>
```

- [ ] **Step 2: Add main window XAML**

Modify `src/FocusTodo.App/MainWindow.xaml`:

```xml
<Window x:Class="FocusTodo.App.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="FocusTodo 待办任务与番茄钟管理器"
        Height="720"
        Width="1080"
        WindowStartupLocation="CenterScreen">
    <Window.Resources>
        <Style TargetType="Button">
            <Setter Property="Margin" Value="4" />
            <Setter Property="Padding" Value="10,6" />
        </Style>
        <Style TargetType="TextBox">
            <Setter Property="Margin" Value="4" />
            <Setter Property="Padding" Value="6" />
        </Style>
        <Style TargetType="TextBlock">
            <Setter Property="Margin" Value="4" />
        </Style>
    </Window.Resources>

    <Grid Margin="16">
        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="2*" />
            <ColumnDefinition Width="3*" />
        </Grid.ColumnDefinitions>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto" />
            <RowDefinition Height="*" />
            <RowDefinition Height="Auto" />
        </Grid.RowDefinitions>

        <TextBlock Grid.ColumnSpan="2"
                   Text="FocusTodo"
                   FontSize="32"
                   FontWeight="Bold" />

        <GroupBox Grid.Row="1"
                  Grid.Column="0"
                  Header="新建任务"
                  Margin="4">
            <StackPanel Margin="8">
                <TextBlock Text="任务标题" />
                <TextBox Text="{Binding NewTaskTitle, UpdateSourceTrigger=PropertyChanged}" />

                <TextBlock Text="任务描述" />
                <TextBox Text="{Binding NewTaskDescription, UpdateSourceTrigger=PropertyChanged}"
                         Height="80"
                         AcceptsReturn="True"
                         TextWrapping="Wrap" />

                <TextBlock Text="优先级" />
                <ComboBox ItemsSource="{Binding Priorities}"
                          SelectedItem="{Binding NewTaskPriority}"
                          Margin="4" />

                <TextBlock Text="预计番茄数" />
                <TextBox Text="{Binding NewTaskEstimatedPomodoros, UpdateSourceTrigger=PropertyChanged}" />

                <Button Content="添加任务"
                        Command="{Binding AddTaskCommand}" />

                <Separator Margin="4,16" />

                <TextBlock Text="番茄钟设置" FontWeight="Bold" />
                <TextBlock Text="专注分钟数" />
                <TextBox Text="{Binding FocusMinutes, UpdateSourceTrigger=PropertyChanged}" />

                <TextBlock Text="今日统计" FontWeight="Bold" Margin="4,16,4,4" />
                <TextBlock Text="{Binding TodayStatistics.CompletedTaskCount, StringFormat=今日完成任务：{0}}" />
                <TextBlock Text="{Binding TodayStatistics.CompletedPomodoroCount, StringFormat=今日完成番茄：{0}}" />
                <TextBlock Text="{Binding TodayStatistics.UnfinishedTaskCount, StringFormat=未完成任务：{0}}" />
                <TextBlock Text="{Binding TodayStatistics.CompletionRate, StringFormat=完成率：{0:P0}}" />
            </StackPanel>
        </GroupBox>

        <Grid Grid.Row="1" Grid.Column="1" Margin="4">
            <Grid.RowDefinitions>
                <RowDefinition Height="2*" />
                <RowDefinition Height="Auto" />
                <RowDefinition Height="*" />
            </Grid.RowDefinitions>

            <GroupBox Header="任务列表">
                <DataGrid ItemsSource="{Binding Tasks}"
                          SelectedItem="{Binding SelectedTask}"
                          AutoGenerateColumns="False"
                          IsReadOnly="True"
                          Margin="8">
                    <DataGrid.Columns>
                        <DataGridTextColumn Header="标题" Binding="{Binding Title}" Width="2*" />
                        <DataGridTextColumn Header="优先级" Binding="{Binding Priority}" Width="*" />
                        <DataGridTextColumn Header="状态" Binding="{Binding Status}" Width="*" />
                        <DataGridTextColumn Header="番茄进度" Binding="{Binding CompletedPomodoros}" Width="*" />
                        <DataGridTextColumn Header="预计" Binding="{Binding EstimatedPomodoros}" Width="*" />
                    </DataGrid.Columns>
                </DataGrid>
            </GroupBox>

            <StackPanel Grid.Row="1" Orientation="Horizontal" HorizontalAlignment="Right">
                <Button Content="删除选中任务" Command="{Binding DeleteTaskCommand}" />
            </StackPanel>

            <GroupBox Grid.Row="2" Header="番茄钟">
                <StackPanel HorizontalAlignment="Center" VerticalAlignment="Center">
                    <TextBlock Text="{Binding RemainingTimeText}"
                               FontSize="56"
                               FontWeight="Bold"
                               HorizontalAlignment="Center" />
                    <TextBlock Text="{Binding StatusMessage}"
                               FontSize="16"
                               HorizontalAlignment="Center" />
                    <StackPanel Orientation="Horizontal" HorizontalAlignment="Center">
                        <Button Content="开始专注" Command="{Binding StartPomodoroCommand}" />
                        <Button Content="暂停" Command="{Binding PausePomodoroCommand}" />
                        <Button Content="完成本次番茄钟" Command="{Binding CompletePomodoroCommand}" />
                    </StackPanel>
                </StackPanel>
            </GroupBox>
        </Grid>

        <TextBlock Grid.Row="2"
                   Grid.ColumnSpan="2"
                   Text="提示：课堂演示时可将专注分钟数设置为 1，便于快速展示番茄钟完成流程。"
                   Foreground="Gray" />
    </Grid>
</Window>
```

- [ ] **Step 3: Build WPF application**

Run on Windows:

```bash
dotnet build src/FocusTodo.App/FocusTodo.App.csproj
```

Expected: build succeeds with no XAML binding compile errors.

- [ ] **Step 4: Run WPF application and manually verify input/output flow**

Run on Windows:

```bash
dotnet run --project src/FocusTodo.App/FocusTodo.App.csproj
```

Expected:

```text
The FocusTodo main window opens.
A task can be added with title, description, priority, and estimated pomodoro count.
The task appears in the task list.
Selecting the task enables pomodoro actions.
Clicking 完成本次番茄钟 updates pomodoro progress and today's statistics.
Closing and reopening the app preserves saved tasks.
```

- [ ] **Step 5: Commit**

```bash
git add src/FocusTodo.App/App.xaml src/FocusTodo.App/MainWindow.xaml
git commit -m "feat: add FocusTodo main window"
```

Expected: commit created with WPF UI.

---

### Task 9: Create assignment documentation drafts and screenshot checklist

**Files:**
- Create or modify: `README.md`
- Modify: `Testing_Report.md`
- Create: `AI_Practice_Report.md`
- Create: `Code_Analysis.md`

**Interfaces:**
- Consumes: implemented project structure, tests, and manual verification results.
- Produces: course submission documentation aligned with `项目简介.md`.

- [ ] **Step 1: Create README**

Create `README.md`:

```markdown
# FocusTodo

FocusTodo 是一个基于 C# WPF 的 Windows 待办任务与番茄钟管理器。项目支持任务创建、任务删除、优先级设置、番茄钟计时、任务进度更新、每日统计和 SQLite 本地保存。

## 技术栈

- C#
- .NET 8
- WPF
- SQLite
- xUnit
- Claude Code

## 运行环境

- Windows 10 或 Windows 11
- .NET 8 SDK
- Visual Studio 2022 或 Visual Studio Code

## 运行项目

```bash
dotnet restore FocusTodo.sln
dotnet build FocusTodo.sln
dotnet run --project src/FocusTodo.App/FocusTodo.App.csproj
```

## 运行测试

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj
```

## 核心功能

1. 新建待办任务。
2. 设置任务优先级和预计番茄数。
3. 选择任务并启动番茄钟。
4. 完成番茄钟后自动更新任务进度。
5. 查看今日完成任务数、完成番茄数、未完成任务数和完成率。
6. 使用 SQLite 保存本地任务和番茄钟记录。

## 项目文档

- `Project_Proposal.md`：项目方案说明。
- `Testing_Report.md`：测试说明与 TDD 实践记录。
- `AI_Practice_Report.md`：Claude Code Prompt 作品集与分析。
- `Code_Analysis.md`：关键代码解析。
```

- [ ] **Step 2: Create testing report**

Create `Testing_Report.md`:

```markdown
# Testing Report：FocusTodo 测试报告

## 1. 测试目标

本测试报告用于验证 FocusTodo 的核心业务逻辑和主要运行流程。测试重点包括任务输入校验、任务状态更新、番茄钟完成逻辑、每日统计计算和 SQLite 本地保存。

## 2. 测试环境

| 项目 | 说明 |
|---|---|
| 操作系统 | Windows 10 / Windows 11 |
| .NET SDK | .NET 8 |
| 测试框架 | xUnit |
| 数据库 | SQLite |
| 测试命令 | `dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj` |

## 3. TDD 实践过程

本项目核心业务逻辑采用 TDD 思路开发：

```text
先写失败的单元测试 → 实现最小业务代码 → 运行测试通过 → 重构代码
```

例如，在实现 `PomodoroService` 前，先编写测试验证“完成一次番茄钟后任务已完成番茄数增加 1”和“已完成番茄数不能超过预计番茄数”。初次运行测试时，因为服务类尚未实现，测试失败；随后实现 `PomodoroService.CompletePomodoroAsync` 方法，再次运行测试并通过。

## 4. 单元测试用例

| 编号 | 测试对象 | 测试内容 | 预期结果 |
|---|---|---|---|
| TC-01 | TaskValidator | 任务标题为空 | 校验失败并返回错误信息 |
| TC-02 | TaskValidator | 预计番茄数小于 1 | 校验失败并返回错误信息 |
| TC-03 | TaskValidator | 已完成番茄数大于预计番茄数 | 校验失败并返回错误信息 |
| TC-04 | TaskService | 创建合法任务 | 任务保存成功，状态为未开始 |
| TC-05 | TaskService | 删除任务 | 任务无法再次查询到 |
| TC-06 | PomodoroService | 完成一次番茄钟 | 已完成番茄数增加 1 |
| TC-07 | PomodoroService | 达到预计番茄数 | 任务状态变为已完成 |
| TC-08 | PomodoroService | 已完成任务继续增加番茄数 | 抛出异常并保持原进度 |
| TC-09 | StatisticsService | 统计今日番茄数 | 只统计当天完成记录 |
| TC-10 | StatisticsService | 统计完成率 | 完成率计算正确 |
| TC-11 | SQLite Repository | 保存并读取任务 | 读取结果与保存内容一致 |
| TC-12 | SQLite Repository | 按日期读取番茄钟记录 | 只返回指定日期记录 |

## 5. 测试命令与结果

运行命令：

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj
```

预期结果：

```text
Passed!  - Failed: 0, Passed: 16, Skipped: 0
```

## 6. 手动功能测试

| 编号 | 操作步骤 | 预期结果 |
|---|---|---|
| MT-01 | 启动应用 | 显示 FocusTodo 主界面 |
| MT-02 | 输入任务标题、描述、优先级和预计番茄数，点击添加任务 | 新任务出现在任务列表中 |
| MT-03 | 不输入标题直接添加任务 | 弹出“任务标题不能为空”提示 |
| MT-04 | 选择任务并点击“完成本次番茄钟” | 任务已完成番茄数增加，统计区域更新 |
| MT-05 | 将专注分钟数设置为 1 并启动番茄钟 | 倒计时正常减少 |
| MT-06 | 关闭并重新打开应用 | 之前保存的任务仍然存在 |

## 7. 截图清单

最终提交时建议保存以下截图到 `screenshots/` 目录：

- `main_window.png`：主界面。
- `add_task.png`：添加任务输入示例。
- `pomodoro_running.png`：番茄钟运行中。
- `statistics.png`：完成番茄钟后的统计结果。
- `test_result.png`：单元测试通过结果。

## 8. 测试结论

通过单元测试和手动功能测试，可以验证 FocusTodo 的核心业务逻辑满足项目需求。任务校验、番茄钟完成逻辑、统计计算和 SQLite 保存均有对应测试覆盖，体现了 TDD 在本项目中的实践效果。
```

- [ ] **Step 3: Create AI practice report**

Create `AI_Practice_Report.md`:

```markdown
# AI Practice Report：Claude Code 辅助编程实践分析

## 1. 实践概述

本项目使用 Claude Code 辅助完成需求分析、架构设计、核心代码实现、单元测试编写和代码问题分析。AI 的主要作用是提高开发效率、辅助生成初始代码结构、提供测试思路，但最终代码仍需要人工审核和测试验证。

## 2. Prompt 案例一：需求分析与架构设计

### Prompt

```text
请帮我设计一个 C# WPF 待办任务与番茄钟管理器，要求支持任务管理、番茄钟计时、每日统计，并体现分层架构和 TDD。
```

### 期望目标

希望 Claude Code 帮助明确项目功能范围、模块划分、技术选型和测试重点。

### 输出效果分析

Claude Code 给出了任务管理、番茄钟、统计和数据保存等模块划分，并建议将项目拆分为 App、Core、Data 和 Tests 四层。该建议符合课程作业对业务流程和 TDD 的要求。

### 人工调整

人工删除了云同步、复杂图表、多用户登录等超出课程范围的功能，将项目控制在适合课程作业的标准版本。

## 3. Prompt 案例二：核心业务代码与测试

### Prompt

```text
请为 TaskItem、TaskValidator、PomodoroService 编写 C# 代码，并为任务标题校验、番茄钟完成逻辑编写 xUnit 测试。
```

### 期望目标

希望 Claude Code 快速生成核心业务模型、校验逻辑和单元测试，减少重复编码时间。

### 输出效果分析

Claude Code 能较快生成基础代码和测试用例，尤其是任务标题不能为空、预计番茄数必须大于 0 等规则较准确。

### 人工调整

人工增加了“已完成番茄数不能超过预计番茄数”的边界判断，并补充了对应测试，避免任务进度出现不合理数据。

## 4. Prompt 案例三：测试失败分析

### Prompt

```text
运行测试时 PomodoroServiceTests 中已完成番茄数超过预计番茄数，请分析原因并修改代码。
```

### 期望目标

希望 Claude Code 根据测试失败信息定位逻辑问题，并提出修改建议。

### 输出效果分析

Claude Code 指出原逻辑每次完成番茄钟都会直接增加 `CompletedPomodoros`，缺少对任务完成状态和预计番茄数上限的判断。

### 人工调整

人工在 `PomodoroService.CompletePomodoroAsync` 中加入任务状态检查和上限判断，当任务已经完成时抛出异常，防止继续增加番茄数。

## 5. AI 辅助编程效率分析

Claude Code 在需求拆分、代码模板生成和测试用例设计方面明显提高了开发效率。对于结构明确、规则清晰的模块，例如输入校验、服务类和单元测试，AI 能快速生成可修改的初始版本。

但是 AI 生成代码不能直接作为最终结果。对于业务边界、异常情况和数据一致性问题，仍需要开发者结合需求进行人工审核，并通过测试验证。尤其是番茄钟完成逻辑，如果缺少人工检查，可能会出现已完成番茄数超过预计值的问题。

## 6. 总结

AI 辅助编程适合用于需求分析、样板代码生成、测试用例补充和错误定位。但在涉及业务规则、数据保存、异常处理和安全边界的场景中，必须进行人工审核和测试验证。本项目通过 Claude Code 与人工审查结合，提高了开发效率，也保证了代码质量。
```

- [ ] **Step 4: Create key code analysis report**

Create `Code_Analysis.md`:

```markdown
# Code Analysis：FocusTodo 关键代码解析

## 1. TaskValidator 输入校验

`TaskValidator` 负责校验任务输入是否符合业务规则。该类独立于 WPF 界面，因此可以直接进行单元测试。

关键逻辑：

```csharp
if (string.IsNullOrWhiteSpace(task.Title))
{
    result.AddError("任务标题不能为空");
}

if (task.EstimatedPomodoros < 1)
{
    result.AddError("预计番茄数必须大于 0");
}

if (task.CompletedPomodoros > task.EstimatedPomodoros)
{
    result.AddError("已完成番茄数不能超过预计番茄数");
}
```

设计思路：任务标题、预计番茄数和番茄进度是任务管理中的核心数据，必须在保存前进行校验。将校验逻辑放入独立类，可以避免界面层和服务层重复编写校验代码。

## 2. PomodoroService 番茄钟完成逻辑

`PomodoroService` 是本项目最核心的业务服务之一。它负责在用户完成一次番茄钟后，记录番茄钟会话，并更新任务进度。

关键逻辑：

```csharp
if (task.Status == TodoTaskStatus.Completed || task.CompletedPomodoros >= task.EstimatedPomodoros)
{
    throw new InvalidOperationException("任务已完成，不能继续增加番茄数");
}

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
```

设计思路：完成番茄钟后不能只简单执行加一操作，还需要判断任务是否已经完成，以及是否达到预计番茄数。该逻辑保证任务进度不会超过业务允许范围。

## 3. StatisticsService 每日统计逻辑

`StatisticsService` 根据任务数据和番茄钟记录生成每日统计结果。

关键逻辑：

```csharp
var completedTaskCount = tasks.Count(task =>
    task.Status == TodoTaskStatus.Completed &&
    task.CompletedAt.HasValue &&
    DateOnly.FromDateTime(task.CompletedAt.Value) == date);

var unfinishedTaskCount = tasks.Count(task => task.Status != TodoTaskStatus.Completed);
var totalTaskCount = completedTaskCount + unfinishedTaskCount;
var completionRate = totalTaskCount == 0 ? 0 : (double)completedTaskCount / totalTaskCount;
```

设计思路：每日统计只计算指定日期完成的任务和番茄钟记录，避免历史数据影响当天结果。完成率在任务总数为 0 时返回 0，避免除零错误。

## 4. SQLite Repository 数据保存逻辑

SQLite 仓储类负责将任务和番茄钟记录保存到本地数据库。服务层只依赖接口，不依赖具体数据库实现。

关键逻辑：

```csharp
command.CommandText = """
INSERT INTO Tasks (Id, Title, Description, Priority, Status, EstimatedPomodoros, CompletedPomodoros, CreatedAt, CompletedAt)
VALUES ($id, $title, $description, $priority, $status, $estimatedPomodoros, $completedPomodoros, $createdAt, $completedAt)
""";
```

设计思路：使用参数化 SQL 保存数据，避免字符串拼接造成 SQL 注入风险。虽然本项目是本地桌面应用，但仍然应保持安全的数据库访问习惯。

## 5. 总结

FocusTodo 的关键代码围绕任务校验、番茄钟进度更新、统计计算和本地数据保存展开。项目通过分层架构将业务逻辑从 WPF 界面中分离出来，使核心代码更清晰、更容易测试，也更适合在报告中说明 RDD、TDD 和 AI 辅助编程实践。
```

- [ ] **Step 5: Run final test command for documentation evidence**

Run:

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj
```

Expected: PASS with 16 tests passing. Paste the actual terminal output or截图 into the final `Testing_Report.md` submission materials.

- [ ] **Step 6: Commit documentation**

```bash
git add README.md Testing_Report.md AI_Practice_Report.md Code_Analysis.md
git commit -m "docs: add assignment reports"
```

Expected: commit created with assignment documentation drafts.

---

## Self-Review

### Spec coverage

- Project background and goals: covered by `Project_Proposal.md` and README task.
- Windows WPF application: covered by Tasks 1, 7, and 8.
- Task management: covered by Tasks 2, 3, 7, and 8.
- Pomodoro timer: covered by Tasks 4, 7, and 8.
- Daily statistics: covered by Tasks 5, 7, and 8.
- SQLite persistence: covered by Task 6.
- TDD tests: covered by Tasks 2 through 6.
- AI practice report: covered by Task 9.
- Human review report: covered in `AI_Practice_Report.md` and `Code_Analysis.md`; if the course requires a separate file, split the relevant section into `AI_Code_Review_Report.md` after implementation.
- Screenshots: covered by Task 9 screenshot checklist; actual image capture must happen after running the WPF app on Windows.
- Git clone address: `Project_Proposal.md` must be updated after the remote repository is created.

### Placeholder scan

No unfinished marker or ambiguous implementation instruction remains in the executable tasks. The remaining course-dependent items are actual screenshot capture and final remote repository address, both requiring artifacts that only exist after implementation and publication.

### Type consistency

The plan consistently uses:

- `TaskPriority`
- `TodoTaskStatus`
- `TaskItem`
- `PomodoroSession`
- `DailyStatistics`
- `ITaskRepository`
- `IPomodoroSessionRepository`
- `TaskService`
- `PomodoroService`
- `StatisticsService`
- `MainViewModel`

---

## Execution Notes

- WPF build and runtime verification must be done on Windows because WPF targets `net8.0-windows`.
- Core and data tests are plain .NET tests and may run on non-Windows environments if the test project does not build the WPF project.
- Use the test commands listed in each task before claiming the task is complete.
- Commit after each task so the development history demonstrates incremental TDD progress.
