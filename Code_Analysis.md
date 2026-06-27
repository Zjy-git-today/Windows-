# Code Analysis：FocusTodo 关键代码解析

## 1. 项目代码结构概述

FocusTodo 采用分层架构，核心代码分为三部分：

1. `FocusTodo.App`：WPF 界面层，负责界面显示、数据绑定和用户命令；
2. `FocusTodo.Core`：核心业务层，负责实体模型、校验逻辑、任务服务、番茄钟服务和统计服务；
3. `FocusTodo.Data`：数据访问层，负责 SQLite 数据库初始化和仓储实现。

该结构使界面、业务逻辑和数据库访问相互分离，便于测试和维护。

## 2. TaskValidator 输入校验

文件：`src/FocusTodo.Core/Validators/TaskValidator.cs`

`TaskValidator` 用于在保存任务前检查输入是否符合业务规则。关键代码如下：

```csharp
public static TaskValidationResult Validate(TaskItem task)
{
    var result = new TaskValidationResult();

    // 标题是任务最基本的信息，不能是空字符串或空白字符。
    if (string.IsNullOrWhiteSpace(task.Title))
    {
        result.AddError("任务标题不能为空");
    }

    // 预计番茄数必须至少为 1，否则任务没有可执行的专注目标。
    if (task.EstimatedPomodoros < 1)
    {
        result.AddError("预计番茄数必须大于 0");
    }

    // 已完成番茄数不能超过预计番茄数，避免任务进度出现不合理数据。
    if (task.CompletedPomodoros > task.EstimatedPomodoros)
    {
        result.AddError("已完成番茄数不能超过预计番茄数");
    }

    return result;
}
```

设计思路：

- 校验逻辑独立于 WPF 界面，便于单元测试；
- `TaskValidationResult` 可以收集多个错误，而不是遇到第一个错误就停止；
- 服务层在创建和更新任务时统一调用校验器，避免重复代码。

## 3. TaskService 任务创建逻辑

文件：`src/FocusTodo.Core/Services/TaskService.cs`

`TaskService` 负责创建、查询、删除和完成任务。创建任务的关键代码如下：

```csharp
public async Task<TaskItem> CreateTaskAsync(
    string title,
    string description,
    TaskPriority priority,
    int estimatedPomodoros)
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
```

设计思路：

- 创建任务时统一生成 `Guid` 作为主键；
- 使用 `Trim()` 清理用户输入前后的空格；
- 新任务初始状态为 `NotStarted`，已完成番茄数为 0；
- 通过 `ITaskRepository` 保存任务，服务层不直接依赖 SQLite。

## 4. PomodoroService 番茄钟完成逻辑

文件：`src/FocusTodo.Core/Services/PomodoroService.cs`

`PomodoroService` 是项目中最重要的业务服务之一。它负责完成一次番茄钟后更新任务进度。关键代码如下：

```csharp
if (durationMinutes < 1)
{
    throw new ArgumentException("番茄钟时长必须大于 0 分钟");
}

var task = await _taskRepository.GetByIdAsync(taskId);
if (task is null)
{
    throw new InvalidOperationException("任务不存在");
}

if (task.Status == TodoTaskStatus.Completed ||
    task.CompletedPomodoros >= task.EstimatedPomodoros)
{
    throw new InvalidOperationException("任务已完成，不能继续增加番茄数");
}
```

这部分代码处理三个边界情况：

1. 番茄钟时长必须大于 0；
2. 任务必须存在；
3. 已完成任务不能继续增加番茄数。

创建番茄钟记录和更新任务状态的逻辑如下：

```csharp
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
```

设计思路：

- 每次完成番茄钟都会生成一条 `PomodoroSession`；
- 任务进度增加 1；
- 如果已完成番茄数达到预计番茄数，则任务自动完成；
- 否则任务状态变为进行中。

## 5. 番茄钟完成事务一致性

文件：`src/FocusTodo.Data/Repositories/SqlitePomodoroCompletionRepository.cs`

代码审查发现，如果先保存番茄钟记录，再更新任务进度，第二步失败时会产生数据不一致。因此项目新增事务仓储，将两个操作放在同一个 SQLite 事务中。

关键代码如下：

```csharp
await using var connection = _connectionFactory.CreateConnection();
await connection.OpenAsync();
await using var transaction = connection.BeginTransaction();

var sessionCommand = connection.CreateCommand();
sessionCommand.Transaction = transaction;
sessionCommand.CommandText = """
INSERT INTO PomodoroSessions (Id, TaskId, StartTime, EndTime, DurationMinutes, IsCompleted)
VALUES ($id, $taskId, $startTime, $endTime, $durationMinutes, $isCompleted)
""";
await sessionCommand.ExecuteNonQueryAsync();

var taskCommand = connection.CreateCommand();
taskCommand.Transaction = transaction;
taskCommand.CommandText = """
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
await taskCommand.ExecuteNonQueryAsync();

await transaction.CommitAsync();
```

设计思路：

- `BeginTransaction()` 开启事务；
- session 插入和 task 更新使用同一个连接和同一个事务；
- 只有两个 SQL 都执行成功后才提交；
- 如果中间发生异常，事务不会提交，避免数据库出现部分写入。

这体现了对 AI 生成代码的人工审核：基础功能能运行并不代表数据一致性一定正确，涉及多步数据库写入时必须考虑事务。

## 6. StatisticsService 每日统计逻辑

文件：`src/FocusTodo.Core/Services/StatisticsService.cs`

`StatisticsService` 根据任务和番茄钟记录计算每日统计。关键代码如下：

```csharp
var tasks = await _taskRepository.GetAllAsync();
var sessions = await _sessionRepository.GetByDateAsync(date);

var completedTaskCount = tasks.Count(task =>
    task.Status == TodoTaskStatus.Completed &&
    task.CompletedAt.HasValue &&
    DateOnly.FromDateTime(task.CompletedAt.Value) == date);

var unfinishedTaskCount = tasks.Count(task => task.Status != TodoTaskStatus.Completed);
var totalTaskCount = completedTaskCount + unfinishedTaskCount;
var completionRate = totalTaskCount == 0 ? 0 : (double)completedTaskCount / totalTaskCount;
```

设计思路：

- 今日完成任务只统计 `CompletedAt` 属于指定日期的任务；
- 未完成任务统计所有状态不是 `Completed` 的任务；
- 完成率使用“今日完成任务数 / 当前相关任务总数”；
- 当任务总数为 0 时，完成率返回 0，避免除零错误。

## 7. SQLite 数据库初始化

文件：`src/FocusTodo.Data/Database/DatabaseInitializer.cs`

数据库初始化代码创建两个表：

```csharp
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
```

设计思路：

- `Tasks` 表保存任务基本信息；
- `PomodoroSessions` 表保存每次完成番茄钟的记录；
- 时间字段以字符串形式保存 ISO 时间，便于跨区域解析；
- `CREATE TABLE IF NOT EXISTS` 保证应用多次启动不会重复建表失败。

## 8. SQLite 连接池处理

文件：`src/FocusTodo.Data/Database/SqliteConnectionFactory.cs`

在 Windows 上运行 SQLite 集成测试时，如果连接池持有数据库文件句柄，测试结束后删除临时数据库文件可能失败。因此连接工厂关闭 SQLite 连接池：

```csharp
var connectionString = new SqliteConnectionStringBuilder
{
    DataSource = _databasePath,
    Pooling = false
}.ToString();

return new SqliteConnection(connectionString);
```

设计思路：

- 每次仓储操作使用独立连接；
- `Pooling = false` 避免测试临时数据库文件被连接池占用；
- 这属于根据真实测试失败进行的环境适配。

## 9. MainViewModel 任务重载后的选择恢复

文件：`src/FocusTodo.App/ViewModels/MainViewModel.cs`

代码审查发现，`LoadAsync` 清空并重新加载任务集合后，`SelectedTask` 可能仍指向旧对象。旧对象不在新的 `Tasks` 集合中，可能导致界面选择状态和命令操作对象不一致。

修复后的关键代码如下：

```csharp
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
```

设计思路：

- 重载前保存旧选中任务的 `Id`；
- 清空并重新加载任务集合；
- 在新集合中查找同一个 `Id` 的任务对象；
- 找到则恢复选择，找不到则清空选择；
- 设置 `SelectedTask` 会触发命令状态刷新，保证删除、开始番茄钟、完成番茄钟按钮状态正确。

该修复对应的回归测试验证了：重新加载后 `SelectedTask` 不再是旧对象，而是属于当前 `Tasks` 集合的新对象。

## 10. WPF MVVM 绑定设计

文件：`src/FocusTodo.App/MainWindow.xaml` 与 `src/FocusTodo.App/ViewModels/MainViewModel.cs`

界面通过绑定 ViewModel 属性和命令完成交互。例如：

```xml
<Button Content="添加任务" Command="{Binding AddTaskCommand}" />
<Button Content="完成本次番茄钟" Command="{Binding CompletePomodoroCommand}" />
<DataGrid ItemsSource="{Binding Tasks}" SelectedItem="{Binding SelectedTask}" />
```

设计思路：

- XAML 只负责界面展示；
- ViewModel 负责状态和命令；
- 服务层负责业务规则；
- 这种结构减少了窗口代码后台逻辑，使核心功能更容易测试。

## 11. 总结

FocusTodo 的关键代码围绕任务校验、任务创建、番茄钟完成、事务一致性、每日统计、SQLite 持久化和 ViewModel 状态同步展开。项目通过分层架构将界面和业务逻辑分离，并使用 TDD 和回归测试验证核心行为。人工审核发现并修复了 AI 生成代码中容易忽略的数据一致性和界面状态问题，体现了 AI 辅助编程中“生成代码 + 人工审查 + 测试验证”的完整过程。
