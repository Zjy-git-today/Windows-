using FocusTodo.Core.Models;
using FocusTodo.Core.Repositories;
using FocusTodo.Data.Database;

namespace FocusTodo.Data.Repositories;

public class SqlitePomodoroCompletionRepository : IPomodoroCompletionRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public SqlitePomodoroCompletionRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task CompleteAsync(PomodoroSession session, TaskItem task)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = connection.BeginTransaction();

        var sessionCommand = connection.CreateCommand();
        sessionCommand.Transaction = transaction;
        sessionCommand.CommandText = """
        INSERT INTO PomodoroSessions (Id, TaskId, StartTime, EndTime, DurationMinutes, IsCompleted)
        VALUES ($id, $taskId, $startTime, $endTime, $durationMinutes, $isCompleted)
        """;
        sessionCommand.Parameters.AddWithValue("$id", session.Id.ToString());
        sessionCommand.Parameters.AddWithValue("$taskId", session.TaskId.ToString());
        sessionCommand.Parameters.AddWithValue("$startTime", session.StartTime.ToString("O"));
        sessionCommand.Parameters.AddWithValue("$endTime", session.EndTime.ToString("O"));
        sessionCommand.Parameters.AddWithValue("$durationMinutes", session.DurationMinutes);
        sessionCommand.Parameters.AddWithValue("$isCompleted", session.IsCompleted ? 1 : 0);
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
        taskCommand.Parameters.AddWithValue("$id", task.Id.ToString());
        taskCommand.Parameters.AddWithValue("$title", task.Title);
        taskCommand.Parameters.AddWithValue("$description", task.Description);
        taskCommand.Parameters.AddWithValue("$priority", (int)task.Priority);
        taskCommand.Parameters.AddWithValue("$status", (int)task.Status);
        taskCommand.Parameters.AddWithValue("$estimatedPomodoros", task.EstimatedPomodoros);
        taskCommand.Parameters.AddWithValue("$completedPomodoros", task.CompletedPomodoros);
        taskCommand.Parameters.AddWithValue("$createdAt", task.CreatedAt.ToString("O"));
        taskCommand.Parameters.AddWithValue("$completedAt", task.CompletedAt?.ToString("O") ?? (object)DBNull.Value);
        await taskCommand.ExecuteNonQueryAsync();

        await transaction.CommitAsync();
    }
}
