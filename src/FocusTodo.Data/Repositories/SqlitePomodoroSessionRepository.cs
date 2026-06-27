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
