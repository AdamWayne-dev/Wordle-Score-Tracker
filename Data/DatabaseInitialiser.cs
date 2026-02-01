using Microsoft.Data.Sqlite;

namespace Wordle_Score_Tracker.Data;

internal sealed class DatabaseInitialiser
{
    private readonly string _connectionString;

    public DatabaseInitialiser(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void InitialiseDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var tableCmd = connection.CreateCommand();
        tableCmd.CommandText = @"
        PRAGMA foreign_keys = ON;

        CREATE TABLE IF NOT EXISTS Players (
          Id   INTEGER PRIMARY KEY AUTOINCREMENT,
          Name TEXT NOT NULL UNIQUE
        );

        CREATE TABLE IF NOT EXISTS MonthlyScores (
          Id        INTEGER PRIMARY KEY AUTOINCREMENT,
          Year      INTEGER NOT NULL,
          Month     INTEGER NOT NULL CHECK (Month BETWEEN 1 AND 12),
          PlayerId  INTEGER NOT NULL,
          Score     INTEGER NOT NULL DEFAULT 0 CHECK (Score >= 0),
          FOREIGN KEY (PlayerId) REFERENCES Players(Id) ON DELETE CASCADE,
          UNIQUE (Year, Month, PlayerId)
        );

        CREATE INDEX IF NOT EXISTS IX_MonthlyScores_Player
          ON MonthlyScores(PlayerId);

        CREATE INDEX IF NOT EXISTS IX_MonthlyScores_YearMonth
          ON MonthlyScores(Year, Month);
        ";
        tableCmd.ExecuteNonQuery();
    }
}
