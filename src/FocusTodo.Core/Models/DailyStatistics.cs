namespace FocusTodo.Core.Models;

public class DailyStatistics
{
    public DateOnly Date { get; set; }
    public int CompletedTaskCount { get; set; }
    public int CompletedPomodoroCount { get; set; }
    public int UnfinishedTaskCount { get; set; }
    public double CompletionRate { get; set; }
}
