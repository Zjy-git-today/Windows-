# Project Proposal：FocusTodo 待办任务与番茄钟管理器

## 1. 项目背景

在日常学习和编程实践中，学生经常需要同时处理多个任务，例如阅读资料、完成实验、编写代码、整理报告等。如果缺少清晰的任务管理方式，容易出现任务遗漏、专注时间难以统计、学习效率无法量化等问题。番茄工作法是一种常见的时间管理方法，它将学习或工作拆分为固定长度的专注周期，帮助用户保持专注并记录实际投入时间。

本项目开发一个 Windows 桌面应用程序 **FocusTodo**，将待办任务管理与番茄钟计时结合起来。用户可以创建任务、设置优先级和预计番茄数，在执行任务时启动番茄钟，并在完成番茄钟后自动更新任务进度和每日统计。应用使用 SQLite 保存本地数据，关闭并重新打开后仍能保留任务和番茄钟记录。

本项目同时用于实践 AI 辅助编程。开发过程中使用 Claude Code 辅助完成需求拆分、代码实现、测试编写、错误定位和代码审查，并结合 RDD 与 TDD 方法完成项目开发。

## 2. 项目目标

1. 完成一个可以运行的 Windows 桌面应用程序。
2. 实现任务创建、任务删除、任务选择、番茄钟完成、每日统计和本地持久化。
3. 使用分层架构组织代码，区分界面层、核心业务层、数据访问层和测试层。
4. 使用 SQLite 保存任务和番茄钟记录，保证数据重启后不丢失。
5. 使用 xUnit 编写自动化测试，体现 TDD 中“先测试、后实现、再重构”的开发流程。
6. 记录 Claude Code 辅助编程过程，并对 AI 生成代码进行人工审核。

## 3. 功能需求分析

### 3.1 任务管理

用户可以在主界面创建和管理待办任务。任务信息包括：

- 任务标题；
- 任务描述；
- 优先级：低、中、高；
- 状态：未开始、进行中、已完成；
- 预计番茄数；
- 已完成番茄数；
- 创建时间；
- 完成时间。

主要功能包括：

1. 输入任务标题、描述、优先级和预计番茄数；
2. 添加任务到任务列表；
3. 选择任务；
4. 删除选中任务；
5. 根据番茄钟完成情况自动更新任务状态。

### 3.2 番茄钟功能

用户选择任务后，可以设置专注分钟数并启动番茄钟。应用提供：

- 开始番茄钟；
- 暂停番茄钟；
- 手动完成本次番茄钟；
- 完成番茄钟后自动增加任务已完成番茄数；
- 当已完成番茄数达到预计番茄数时，将任务状态更新为已完成。

默认专注时间为 25 分钟。为了方便课堂演示，界面允许用户将专注时间设置为较短时间。

### 3.3 每日统计

系统根据当天任务和番茄钟记录生成统计信息，包括：

- 今日完成任务数；
- 今日完成番茄数；
- 当前未完成任务数；
- 今日任务完成率。

统计数据会显示在主界面左侧统计区域，并在添加任务、删除任务、完成番茄钟后刷新。

### 3.4 本地数据保存

应用使用 SQLite 数据库保存数据。数据库位于 Windows 用户本地应用数据目录下的 `FocusTodo/focustodo.db`。主要数据表：

- `Tasks`：保存任务信息；
- `PomodoroSessions`：保存番茄钟完成记录。

关闭程序后再次启动，应用会自动初始化数据库并加载历史任务。

### 3.5 输入校验和异常处理

应用对用户输入和业务边界进行校验：

- 任务标题不能为空；
- 预计番茄数必须大于 0；
- 已完成番茄数不能超过预计番茄数；
- 未选择任务时不能启动或完成番茄钟；
- 已完成任务不能继续增加番茄数；
- 数据库写入失败时应避免出现只保存一部分数据的情况。

## 4. 技术选型理由

| 技术 | 选择理由 |
|---|---|
| C# | 与 Windows 桌面开发结合紧密，类型系统完善，适合课程项目。 |
| .NET 8 | 当前稳定版本，支持 WPF、xUnit 和 SQLite 生态。 |
| WPF | 支持 XAML、数据绑定和命令绑定，适合 MVVM 桌面应用。 |
| SQLite | 轻量级本地数据库，不需要独立数据库服务器，适合小型桌面应用。 |
| xUnit | .NET 常用测试框架，适合单元测试和集成测试。 |
| Claude Code | 用于辅助需求拆分、代码生成、测试设计和代码审查。 |

## 5. 系统架构设计

项目采用分层架构：

```text
FocusTodo/
├── src/
│   ├── FocusTodo.App/          # WPF 界面层
│   │   ├── MainWindow.xaml
│   │   ├── App.xaml.cs
│   │   └── ViewModels/
│   ├── FocusTodo.Core/         # 核心业务层
│   │   ├── Models/
│   │   ├── Services/
│   │   ├── Validators/
│   │   └── Repositories/
│   └── FocusTodo.Data/         # SQLite 数据访问层
│       ├── Database/
│       └── Repositories/
├── tests/
│   └── FocusTodo.Tests/        # xUnit 测试项目
├── Project_Proposal.md
├── Testing_Report.md
├── AI_Practice_Report.md
└── Code_Analysis.md
```

### 5.1 界面层 FocusTodo.App

界面层负责显示任务列表、输入表单、番茄钟倒计时和统计信息。该层使用 MVVM 思想，通过 `MainViewModel` 暴露属性和命令，XAML 通过数据绑定与 ViewModel 交互。

主要文件：

- `MainWindow.xaml`：主界面布局；
- `MainViewModel.cs`：界面状态、命令和数据刷新逻辑；
- `RelayCommand.cs`：命令绑定实现；
- `App.xaml.cs`：应用启动、数据库初始化和依赖组装。

### 5.2 核心业务层 FocusTodo.Core

核心业务层不依赖 WPF，负责业务规则和领域模型，便于单元测试。

主要类：

- `TaskItem`：任务实体；
- `PomodoroSession`：番茄钟记录实体；
- `DailyStatistics`：每日统计结果；
- `TaskValidator`：任务输入校验；
- `TaskService`：任务创建、查询、删除、完成；
- `PomodoroService`：番茄钟完成后的任务进度更新；
- `StatisticsService`：每日统计计算。

### 5.3 数据访问层 FocusTodo.Data

数据访问层封装 SQLite 操作，业务层通过接口访问数据，降低耦合。

主要类：

- `SqliteConnectionFactory`：创建 SQLite 连接；
- `DatabaseInitializer`：创建数据库表；
- `SqliteTaskRepository`：任务表读写；
- `SqlitePomodoroSessionRepository`：番茄钟记录读写；
- `SqlitePomodoroCompletionRepository`：使用事务完成“保存番茄钟记录 + 更新任务进度”。

### 5.4 测试层 FocusTodo.Tests

测试层使用 xUnit，覆盖输入校验、任务服务、番茄钟服务、统计服务、SQLite 仓储和 ViewModel 选择状态。

## 6. 核心业务流程

### 6.1 创建任务流程

```text
用户输入任务信息
        ↓
TaskValidator 校验输入
        ↓
TaskService 创建 TaskItem
        ↓
ITaskRepository 保存任务
        ↓
MainViewModel 刷新任务列表和统计信息
```

### 6.2 完成番茄钟流程

```text
用户选择任务并点击完成番茄钟
        ↓
PomodoroService 查询任务
        ↓
判断任务是否存在、是否已完成、番茄数是否达到上限
        ↓
创建 PomodoroSession
        ↓
任务 CompletedPomodoros + 1
        ↓
达到预计番茄数时标记任务为 Completed
        ↓
SqlitePomodoroCompletionRepository 在事务中保存 session 并更新 task
        ↓
MainViewModel 重新加载任务并刷新统计
```

### 6.3 每日统计流程

```text
读取全部任务
        ↓
读取指定日期的番茄钟记录
        ↓
统计今日完成任务数、完成番茄数、未完成任务数
        ↓
计算完成率
        ↓
显示到主界面统计区域
```

## 7. RDD 与 TDD 实践说明

### 7.1 RDD 实践

本项目先根据课程要求编写项目方案，明确业务范围、技术选型、系统架构和测试目标，再进行编码实现。通过需求文档约束开发范围，避免加入云同步、登录、多端协作等超出课程规模的功能。

### 7.2 TDD 实践

本项目在核心业务逻辑中采用 TDD：

```text
编写失败测试 → 编写最小实现 → 运行测试通过 → 重构和补充边界测试
```

典型实践包括：

- 先写 `TaskValidatorTests`，再实现任务标题和番茄数校验；
- 先写 `PomodoroServiceTests`，再实现番茄钟完成后的任务进度更新；
- 针对代码审查发现的问题，先写回归测试，再修复事务一致性和 ViewModel 选择状态。

## 8. 开发环境说明

| 项目 | 说明 |
|---|---|
| 操作系统 | Windows 11 |
| SDK | .NET 8 |
| 开发语言 | C# |
| UI 框架 | WPF |
| 数据库 | SQLite |
| 测试框架 | xUnit |
| AI 工具 | Claude Code |
| 版本管理 | Git |

## 9. 项目运行方式

```bash
dotnet restore FocusTodo.sln
dotnet build FocusTodo.sln
dotnet run --project src/FocusTodo.App/FocusTodo.App.csproj
```

测试命令：

```bash
dotnet test tests/FocusTodo.Tests/FocusTodo.Tests.csproj
```

## 10. 项目 Clone 地址

当前本地仓库尚未配置远程地址，`git remote -v` 无输出。正式提交作业前，需要先把项目推送到课程要求的 Git 仓库，并将下面地址替换为实际 clone 地址：

```text
git clone <提交前替换为实际仓库地址>
```

## 11. 项目运行效果说明

项目运行后，主界面包含左侧任务输入、番茄钟设置和今日统计区域，右侧为任务列表和番茄钟控制区域。经手动验证：

1. 应用窗口可以正常打开；
2. 可以添加任务；
3. 可以选择任务；
4. 完成番茄钟后任务进度和统计信息会更新；
5. 关闭并重新打开后，SQLite 中保存的任务仍然存在。

## 12. 项目总结

FocusTodo 是一个规模适中的 Windows 桌面应用项目，具有明确的输入、处理、输出和数据持久化流程。项目使用 WPF 构建界面，使用 Core 层封装业务逻辑，使用 Data 层操作 SQLite，并使用 xUnit 进行自动化测试。开发过程中结合 RDD、TDD 和 Claude Code 辅助编程，既提高了开发效率，也通过人工审核和测试保证了代码质量。
