using MySqlConnector;
namespace PentagonLauncher.Backend.Services;
public partial class DatabaseService
{
    public static async Task SaveGameResultAsync(string connectionString, string match, int user1, int user2, int round, int winner, string kind, string reason)
    {
        await using var conn = new MySqlConnection(connectionString);
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "CREATE TABLE IF NOT EXISTS game_results (match_id CHAR(32) NOT NULL, round_number INT NOT NULL, user1 INT NOT NULL, user2 INT NOT NULL, winner_user_id INT NULL, result_type VARCHAR(16) NOT NULL, reason VARCHAR(32) NOT NULL, created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP, PRIMARY KEY(match_id, round_number));";
        await cmd.ExecuteNonQueryAsync();
        cmd.CommandText = "INSERT INTO game_results(match_id,round_number,user1,user2,winner_user_id,result_type,reason) VALUES(@m,@r,@u1,@u2,@w,@k,@reason) ON DUPLICATE KEY UPDATE match_id=match_id;";
        cmd.Parameters.AddWithValue("@m", match); cmd.Parameters.AddWithValue("@r", round);
        cmd.Parameters.AddWithValue("@u1", user1); cmd.Parameters.AddWithValue("@u2", user2);
        cmd.Parameters.AddWithValue("@w", winner == 0 ? DBNull.Value : winner);
        cmd.Parameters.AddWithValue("@k", kind); cmd.Parameters.AddWithValue("@reason", reason);
        await cmd.ExecuteNonQueryAsync();
    }

}
