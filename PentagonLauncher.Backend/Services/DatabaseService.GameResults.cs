using PentagonLauncher.Shared.Models.Lobby;
using MySqlConnector;
namespace PentagonLauncher.Backend.Services;
public partial class DatabaseService
{
    private const string CreateResultsTable = "CREATE TABLE IF NOT EXISTS game_results (match_id CHAR(32) NOT NULL, round_number INT NOT NULL, user1 INT NOT NULL, user2 INT NOT NULL, winner_user_id INT NULL, result_type VARCHAR(16) NOT NULL, reason VARCHAR(32) NOT NULL, created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP, PRIMARY KEY(match_id, round_number));";
    public static async Task SaveGameResultAsync(string connectionString, string match, int user1, int user2, int round, int winner, string kind, string reason, PentagonLauncher.Shared.Models.Lobby.GameId game = PentagonLauncher.Shared.Models.Lobby.GameId.TicTacToe)
    {
        await using var conn = new MySqlConnection(connectionString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        var table = game == PentagonLauncher.Shared.Models.Lobby.GameId.CrossFire ? "crossfire_results" : "game_results";
        cmd.CommandText = CreateResultsTable.Replace("game_results", table);
        await cmd.ExecuteNonQueryAsync();
        cmd.CommandText = $"INSERT INTO {table}(match_id,round_number,user1,user2,winner_user_id,result_type,reason) VALUES(@m,@r,@u1,@u2,@w,@k,@reason) ON DUPLICATE KEY UPDATE match_id=match_id;";
        cmd.Parameters.AddWithValue("@m", match); cmd.Parameters.AddWithValue("@r", round);
        cmd.Parameters.AddWithValue("@u1", user1); cmd.Parameters.AddWithValue("@u2", user2);
        cmd.Parameters.AddWithValue("@w", winner == 0 ? DBNull.Value : winner);
        cmd.Parameters.AddWithValue("@k", kind); cmd.Parameters.AddWithValue("@reason", reason);
        await cmd.ExecuteNonQueryAsync();
    }


    public async Task<List<PentagonLauncher.Shared.Models.LeaderboardEntry>> GetLeaderboardAsync(GameId game)
    {
        using var conn = GetConnection();
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        var table = game == GameId.CrossFire ? "crossfire_results" : "game_results";
        cmd.CommandText = CreateResultsTable.Replace("game_results", table);
        await cmd.ExecuteNonQueryAsync();
        cmd.CommandText = $"""
            WITH players AS (
                SELECT user1 AS user_id, winner_user_id, result_type, created_at
                FROM {table} WHERE user1<>user2 AND
                    (result_type='Draw' OR (result_type='Win' AND winner_user_id IN (user1,user2)))
                UNION ALL
                SELECT user2 AS user_id, winner_user_id, result_type, created_at
                FROM {table} WHERE user1<>user2 AND
                    (result_type='Draw' OR (result_type='Win' AND winner_user_id IN (user1,user2)))
            ), totals AS (
                SELECT user_id,
                    SUM(result_type='Win' AND winner_user_id=user_id) AS wins,
                    SUM(result_type='Win' AND winner_user_id<>user_id) AS losses,
                    MAX(created_at) AS last_played
                FROM players GROUP BY user_id
            )
            SELECT u.username, t.wins, t.losses
            FROM totals t JOIN users u ON u.id=t.user_id
            WHERE t.wins+t.losses>0
            ORDER BY CAST(t.wins AS DECIMAL(30,15)) / (t.wins+t.losses) DESC, t.last_played DESC, t.user_id ASC
            LIMIT 10;
            """;
        var rows = new List<PentagonLauncher.Shared.Models.LeaderboardEntry>();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            rows.Add(new(reader.GetString(0), game == GameId.CrossFire ? "CrossFire" : "Tic Tac Toe", reader.GetInt32(1), reader.GetInt32(2)));
        return rows;
    }
}
