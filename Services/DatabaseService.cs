using AsyncAwaitBestPractices;
using Microsoft.Data.Sqlite;

namespace Transactions.Services;

public class DatabaseService
{
    private readonly string _dbPath;
    private readonly string _connectionString;

    public DatabaseService(string dbPath)
    {
        _dbPath = dbPath;

        if (!File.Exists(_dbPath))
            using (File.Create(_dbPath)) { }

        _connectionString = $"Data Source={_dbPath};Mode=ReadWriteCreate;Cache=Shared";

        InitializeDatabase().SafeFireAndForget();
    }

    private async Task InitializeDatabase()
    {
        using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS Transactions (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Title TEXT NOT NULL,
            Amount REAL NOT NULL,
            Bank TEXT NOT NULL,
            IsIncome INTEGER NOT NULL,
            Date TEXT NOT NULL,
            Description TEXT
        );            
    ";
        await cmd.ExecuteNonQueryAsync();
    }

    public SqliteConnection GetConnection() => new SqliteConnection(_connectionString);
}