using Microsoft.Data.Sqlite;

namespace DatabaseInitializer;

public class DatabaseInitializer(string connectionString)
{
    private readonly string _connectionString = connectionString;

    public void CriarTabelas()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var sql = @"
        CREATE TABLE IF NOT EXISTS Disciplinas (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            nome TEXT NOT NULL,
            cargaHoraria INTEGER NOT NULL);
    ";

        using var command = new SqliteCommand(sql, connection);
        command.ExecuteNonQuery();
    }
}