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
