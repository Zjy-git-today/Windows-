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
