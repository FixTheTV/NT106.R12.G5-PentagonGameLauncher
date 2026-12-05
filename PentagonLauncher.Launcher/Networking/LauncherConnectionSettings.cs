using System.Text.Json;

namespace PentagonLauncher.Launcher.Networking;

internal sealed class LauncherConnectionSettings
{
    public string? ServerHost { get; set; }
    public int ServerPort { get; set; }

    public static LauncherConnectionSettings Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "launcher.json");
        if (!File.Exists(path))
            throw new InvalidOperationException("Thiếu launcher.json cạnh PentagonLauncher.Launcher.exe. Hãy đặt file cấu hình vào thư mục phát hành.");

        LauncherConnectionSettings? settings;
        try
        {
            settings = JsonSerializer.Deserialize<LauncherConnectionSettings>(File.ReadAllText(path),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException("Không đọc được launcher.json. Hãy kiểm tra định dạng và quyền đọc file.", ex);
        }

        if (settings is null || string.IsNullOrWhiteSpace(settings.ServerHost) ||
            settings.ServerHost != settings.ServerHost.Trim() ||
            settings.ServerHost.Contains("://", StringComparison.Ordinal) ||
            settings.ServerHost.Contains('/') || settings.ServerHost.Contains(' ') ||
            settings.ServerPort is < 1 or > 65535)
            throw new InvalidOperationException("launcher.json cần serverHost (chỉ tên miền/IP, không kèm cổng) và serverPort (1–65535).");

        return settings;
    }
}
