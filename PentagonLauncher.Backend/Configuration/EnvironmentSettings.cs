using MySqlConnector;

namespace PentagonLauncher.Backend.Configuration;

internal static class EnvironmentSettings
{
    public static int GetPort(string key, int defaultValue)
    {
        string? value = Environment.GetEnvironmentVariable(key);
        return int.TryParse(value, out int port) && port is > 0 and <= 65535
            ? port
            : defaultValue;
    }

    public static string GetDatabaseConnectionString()
    {
        MySqlConnectionStringBuilder builder = new()
        {
            Server = GetValue("DB_HOST", "localhost"),
            Port = (uint)GetPort("DB_PORT", 3306),
            Database = GetValue("DB_NAME", "user_management"),
            UserID = GetValue("DB_USER", "root"),
            Password = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? string.Empty
        };

        return builder.ConnectionString;
    }

    private static string GetValue(string key, string defaultValue) =>
        string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(key))
            ? defaultValue
            : Environment.GetEnvironmentVariable(key)!;


    public static string GetRequiredValue(string key)
    {
        string? value = Environment.GetEnvironmentVariable(key);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Thiếu cấu hình bắt buộc :{key}.");
        }
        return value.Trim();
    }

    public static int GetRequiredPort(string key)
    {
        string value = GetRequiredValue(key);
        if (!int.TryParse(value, out int port) || port < 1 || port > 65535)
        {
            throw new InvalidOperationException($"Cấu hình {key} phải là số từ 1 đến 65535.");
        }

        return port;
    }
}
