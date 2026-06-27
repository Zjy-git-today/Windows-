# Testing Report：FocusTodo 测试报告

## 1. 测试目标

本测试报告用于说明 FocusTodo 项目的自动化测试、手动验证和 TDD 实践结果。测试目标包括：

1. 验证任务输入校验是否正确；
2. 验证任务创建、删除和完成逻辑是否正确；
3. 验证番茄钟完成后任务进度和状态是否正确更新；
4. 验证每日统计计算是否正确；
5. 验证 SQLite 本地数据保存和读取是否正确；
6. 验证代码审查后修复的数据一致性问题和 ViewModel 选择状态问题。

## 2. 测试环境

| 项目 | 说明 |
|---|---|
| 操作系统 | Windows 11 |
| SDK | .NET 8 |
| 测试框架 | xUnit |
| 数据库 | SQLite |
| 测试项目 | `tests/FocusTodo.Tests/FocusTodo.Tests.csproj` |
| 测试命令 | `dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj` |

## 3. TDD 实践过程

本项目在核心业务逻辑和代码审查修复中使用 TDD 流程：

```text
先写测试 → 运行测试失败 → 编写最小实现 → 运行测试通过 → 必要时重构
```

### 3.1 任务校验 TDD

在实现 `TaskValidator` 前，先编写测试验证以下规则：

- 任务标题不能为空；
- 预计番茄数必须大于 0；
- 已完成番茄数不能超过预计番茄数；
- 合法任务可以通过校验。

测试失败后，再实现 `TaskValidator.Validate` 方法，使测试通过。

### 3.2 番茄钟业务 TDD

在实现 `PomodoroService` 时，先编写测试验证：

- 完成一次番茄钟后，任务已完成番茄数增加 1；
- 达到预计番茄数后，任务状态变为已完成；
- 已完成任务不能继续增加番茄数；
- 番茄钟时长必须大于 0；
- 不存在的任务不能完成番茄钟。

这些测试保证番茄钟逻辑不会造成任务进度越界。

### 3.3 代码审查修复中的回归测试

代码审查发现两个重要问题：

1. 完成番茄钟时，保存番茄钟记录和更新任务进度不是原子操作；
2. `MainViewModel.LoadAsync` 重新加载任务后，`SelectedTask` 可能仍指向旧对象。

修复时采用测试优先方式：

- 针对事务问题，新增测试验证任务更新失败时番茄钟记录会回滚；
- 针对选择状态问题，新增测试验证重新加载任务后 `SelectedTask` 必须恢复为当前 `Tasks` 集合中的新对象。

## 4. 自动化测试用例

| 编号 | 测试对象 | 测试内容 | 预期结果 |
|---|---|---|---|
| TC-01 | TaskValidator | 合法任务校验 | 校验通过 |
| TC-02 | TaskValidator | 标题为空 | 校验失败，返回“任务标题不能为空” |
| TC-03 | TaskValidator | 预计番茄数小于 1 | 校验失败 |
| TC-04 | TaskValidator | 已完成番茄数大于预计番茄数 | 校验失败 |
| TC-05 | TaskService | 创建合法任务 | 任务被保存，初始状态为未开始 |
| TC-06 | TaskService | 创建无标题任务 | 抛出参数异常 |
| TC-07 | TaskService | 删除任务 | 删除后无法查询到任务 |
| TC-08 | TaskService | 完成任务 | 任务状态变为已完成 |
| TC-09 | PomodoroService | 完成一次番茄钟 | 已完成番茄数增加 1 |
| TC-10 | PomodoroService | 达到预计番茄数 | 任务状态变为已完成 |
| TC-11 | PomodoroService | 已完成任务继续完成番茄钟 | 抛出异常 |
| TC-12 | PomodoroService | 使用事务完成仓储 | 调用原子完成接口，不重复写入 session |
| TC-13 | StatisticsService | 统计今日番茄数 | 只统计当天完成记录 |
| TC-14 | StatisticsService | 统计完成率 | 完成率计算正确 |
| TC-15 | SQLite Repository | 保存并读取任务 | 读取结果与保存内容一致 |
| TC-16 | SQLite Repository | 按日期读取番茄钟记录 | 只返回指定日期记录 |
| TC-17 | SQLite Completion Repository | 任务更新失败时回滚 | 不保存孤立番茄钟记录，任务保持原状态 |
| TC-18 | MainViewModel | 重新加载后恢复选中任务 | `SelectedTask` 属于新的 `Tasks` 集合 |
| TC-19 | PomodoroService | 非法番茄钟时长 | 抛出异常 |

## 5. 测试命令与结果

运行完整测试套件：

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj
```

本次验证结果：

```text
已通过! - 失败:     0，通过:    19，已跳过:     0，总计:    19，持续时间: 126 ms
```

WPF 应用构建验证：

```bash
dotnet build src/FocusTodo.App/FocusTodo.App.csproj
```

构建结果：

```text
已成功生成。
    0 个警告
    0 个错误
```

## 6. 手动功能测试

手动验证命令：

```bash
dotnet run --project src/FocusTodo.App/FocusTodo.App.csproj
```

| 编号 | 操作步骤 | 预期结果 | 验证结果 |
|---|---|---|---|
| MT-01 | 启动应用 | 显示 FocusTodo 主窗口 | 已通过 |
| MT-02 | 输入任务标题、描述、优先级和预计番茄数，点击添加任务 | 新任务出现在任务列表中 | 已通过 |
| MT-03 | 选择任务 | 右侧任务列表中任务被选中，番茄钟操作可用 | 已通过 |
| MT-04 | 点击完成本次番茄钟 | 任务已完成番茄数增加，状态和统计更新 | 已通过 |
| MT-05 | 查看今日统计 | 今日完成任务数、完成番茄数和完成率显示正确 | 已通过 |
| MT-06 | 关闭应用后重新打开 | 之前创建的任务仍然存在 | 已通过 |

实际手动验证中使用任务名 `Auto Task 20260618`，完成一次番茄钟后统计区域显示 1 个完成任务、1 个番茄钟和 100% 完成率，重启后仍能读取该任务，说明 SQLite 持久化有效。

## 7. 截图提交清单

课程要求提交项目运行完整效果截图。建议在最终提交材料中放入以下截图：

| 截图文件 | 内容 |
|---|---|
| `screenshots/main_window.png` | FocusTodo 主界面 |
| `screenshots/add_task.png` | 输入任务并添加任务 |
| `screenshots/task_selected.png` | 任务列表中选中任务 |
| `screenshots/statistics_after_pomodoro.png` | 完成番茄钟后的统计信息 |
| `screenshots/reopen_persistence.png` | 关闭重开后任务仍然存在 |

以上截图已放入提交包的 `screenshots/` 目录。

## 8. 测试结论

FocusTodo 已通过自动化测试和手动功能测试。自动化测试覆盖任务校验、任务服务、番茄钟服务、统计服务、SQLite 仓储、事务一致性和 ViewModel 选择状态。手动测试验证了窗口启动、添加任务、选择任务、完成番茄钟、统计刷新和关闭重开后数据保留。测试结果说明本项目核心功能满足课程作业要求，并体现了 TDD 对业务正确性和回归修复的作用。
