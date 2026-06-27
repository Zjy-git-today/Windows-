<<<<<<< HEAD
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

- Windows 10 / Windows 11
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

当前测试结果：19 个测试全部通过。

## 核心功能

1. 新建待办任务。
2. 设置任务优先级和预计番茄数。
3. 选择任务并启动番茄钟。
4. 完成番茄钟后自动更新任务进度。
5. 查看今日完成任务数、完成番茄数、未完成任务数和完成率。
6. 使用 SQLite 保存本地任务和番茄钟记录。
7. 关闭并重新打开应用后保留历史任务数据。

## 项目结构

```text
src/
├── FocusTodo.App/      # WPF 界面层
├── FocusTodo.Core/     # 核心业务逻辑
└── FocusTodo.Data/     # SQLite 数据访问层

tests/
└── FocusTodo.Tests/    # xUnit 自动化测试
```

## 作业文档

- `Project_Proposal.md`：项目方案说明，包含项目背景、功能需求、技术选型、系统架构、开发环境和 clone 地址说明。
- `Testing_Report.md`：测试说明与 TDD 实践记录，包含自动化测试、手动验证和截图清单。
- `AI_Practice_Report.md`：Claude Code Prompt 作品集与 AI 辅助编程实践分析。
- `Code_Analysis.md`：关键代码解析，包含核心代码段、设计思路和人工审核说明。
- `项目简介.md`：课程作业要求原文。

## 最终提交前检查

1. 将项目推送到课程要求的 Git 仓库。
2. 在 `Project_Proposal.md` 中把 clone 地址替换为实际仓库地址。
3. 补充应用运行截图到 `screenshots/` 目录。
4. 确认 `Testing_Report.md` 中的截图清单与实际截图文件一致。
=======
# zhangjiayidecang1


介绍： 工程实践提交路径

使用说明 每位学生在gitee新建仓库放置工程实践的作业

学生克隆项目到本地 学生需要在本地安装 Git。

安装完成后，按照以下步骤操作： 打开终端或命令提示符：在 Windows 上可以使用 Git Bash或鼠标右键启动git的命令行模式

克隆项目：在 Gitee 项目页面找到 “克隆 / 下载” 按钮，复制项目的 Git 地址。 然后在终端中运行以下命令： git clone https://gitee.com/number-zxs/zhangxinsheng.git 作用：将 Gitee 上的项目克隆到本地。

如果修改内容，可以通过如下步骤提交到服务器

进入项目目录（注意每个人目录参考自己的仓库名） cd zhangxinsheng

无论通过何种方式增删改查。 修改完成后，学生需要将修改提交到本地仓库：

查看文件状态 一般不在git内的为红色 git status

添加修改的文件到暂存区 加入后会变成绿色 git add .

提交修改到本地仓库 git commit -m "本次修改的描述信息" 示例： git commit -m "this is my first commit by zxs"有空格且要看是否成功


命令解释： git status：查看文件的修改状态，哪些文件被修改、新增或删除。

git add .：将所有修改的文件添加到暂存区。

git commit -m "描述信息"：将暂存区的文件提交到本地仓库，并添加描述信息。

学生将本地文件推送到 Gitee 可以执行： git push origin master

作用：将本地的新分支推送到 Gitee 上。
>>>>>>> d3657efdf8d1d3f5ad1ef8ffe329374c09553f32
