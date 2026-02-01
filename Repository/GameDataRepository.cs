using Dapper;
using Microsoft.Data.Sqlite;
using Wordle_Score_Tracker.Models;

namespace Wordle_Score_Tracker.Repository
{
    internal sealed class GameDataRepository
    {
        private readonly string _connectionString;
        public GameDataRepository(string connectionString)
        {
            this._connectionString = connectionString;
        }

        public IReadOnlyList<ScoreDTO> GetAllScoresForMonth(int year, int month)
        {
            using var connection = new SqliteConnection(_connectionString);

            connection.Open();

            const string sql = @"
            SELECT Id, Year, Month, PlayerId, Score
            FROM MonthlyScores
            WHERE Year = @Year AND Month = @Month;";

            return connection.Query<ScoreDTO>(sql, new { Year = year, Month = month }).ToList();
        }

        public IReadOnlyList<PlayerDTO> GetAllPlayers()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            const string sql = @"SELECT Id, Name FROM Players ORDER BY Name;";
            return connection.Query<PlayerDTO>(sql).ToList();
        }

        public bool AddPlayer(string playerName)
        {
            using var connection = new SqliteConnection(_connectionString);

            connection.Open();

            const string sql = @"
            INSERT INTO Players (Name)
            VALUES (@Name)
            ;";

            try
            {
                connection.Execute(sql, new { Name = playerName.Trim() });
                return true;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                {
                    return false;
                }
            }
        }

        public void UpsertMonthlyScore(int year, int month, int playerId, int score)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            const string sql = @"
            INSERT INTO MonthlyScores (Year, Month, PlayerId, Score)
            VALUES (@Year, @Month, @PlayerId, @Score)
            ON CONFLICT(Year, Month, PlayerId)
            DO UPDATE SET
            Score = MonthlyScores.Score + excluded.Score;
            ";

            connection.Execute(sql, new
            {
                Year = year,
                Month = month,
                PlayerId = playerId,
                Score = score
            });
        }
    }
}
