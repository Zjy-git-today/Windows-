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
