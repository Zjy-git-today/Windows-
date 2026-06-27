using FocusTodo.Core.Enums;
using FocusTodo.Core.Models;
using FocusTodo.Core.Repositories;
using FocusTodo.Data.Database;

namespace FocusTodo.Data.Repositories;

public class SqliteTaskRepository : ITaskRepository
{
    private readonly SqliteConnectionFactory _connectionFactory;

    public SqliteTaskRepository(SqliteConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<TaskItem>> GetAllAsync()
    {
        var tasks = new List<TaskItem>();
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Title, Description, Priority, Status, EstimatedPomodoros, CompletedPomodoros, CreatedAt, CompletedAt FROM Tasks ORDER BY CreatedAt DESC";
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            tasks.Add(ReadTask(reader));
        }
        return tasks;
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Title, Description, Priority, Status, EstimatedPomodoros, CompletedPomodoros, CreatedAt, CompletedAt FROM Tasks WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id.ToString());
        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadTask(reader) : null;
    }

    public async Task AddAsync(TaskItem task)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
        INSERT INTO Tasks (Id, Title, Description, Priority, Status, EstimatedPomodoros, CompletedPomodoros, CreatedAt, CompletedAt)
        VALUES ($id, $title, $description, $priority, $status, $estimatedPomodoros, $completedPomodoros, $createdAt, $completedAt)
        """;
        AddTaskParameters(command, task);
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateAsync(TaskItem task)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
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
        AddTaskParameters(command, task);
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Tasks WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id.ToString());
        await command.ExecuteNonQueryAsync();
    }

    private static void AddTaskParameters(Microsoft.Data.Sqlite.SqliteCommand command, TaskItem task)
    {
        command.Parameters.AddWithValue("$id", task.Id.ToString());
        command.Parameters.AddWithValue("$title", task.Title);
        command.Parameters.AddWithValue("$description", task.Description);
        command.Parameters.AddWithValue("$priority", (int)task.Priority);
        command.Parameters.AddWithValue("$status", (int)task.Status);
        command.Parameters.AddWithValue("$estimatedPomodoros", task.EstimatedPomodoros);
        command.Parameters.AddWithValue("$completedPomodoros", task.CompletedPomodoros);
        command.Parameters.AddWithValue("$createdAt", task.CreatedAt.ToString("O"));
        command.Parameters.AddWithValue("$completedAt", task.CompletedAt?.ToString("O") ?? (object)DBNull.Value);
    }

    private static TaskItem ReadTask(Microsoft.Data.Sqlite.SqliteDataReader reader)
    {
        return new TaskItem
        {
            Id = Guid.Parse(reader.GetString(0)),
            Title = reader.GetString(1),
            Description = reader.GetString(2),
            Priority = (TaskPriority)reader.GetInt32(3),
            Status = (TodoTaskStatus)reader.GetInt32(4),
            EstimatedPomodoros = reader.GetInt32(5),
            CompletedPomodoros = reader.GetInt32(6),
            CreatedAt = DateTime.Parse(reader.GetString(7)),
            CompletedAt = reader.IsDBNull(8) ? null : DateTime.Parse(reader.GetString(8))
        };
    }
}
