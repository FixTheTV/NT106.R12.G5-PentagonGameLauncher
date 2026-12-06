using System.Text.Json;
using PentagonLauncher.Shared.Models.Lobby;

namespace PentagonLauncher.Launcher.Networking;

internal sealed record LanEndpoint(string Host, int Port);

internal sealed class LanConnectionSettings
{
    public LanEndpoint? Backend { get; init; }
    public LanEndpoint? TicTacToe { get; init; }
    public LanEndpoint? CrossFire { get; init; }

    public static LanConnectionSettings Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "lan.json");
        try
        {
            return JsonSerializer.Deserialize<LanConnectionSettings>(File.ReadAllText(path),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new JsonException();
        }
        catch (FileNotFoundException)
        {
            return new LanConnectionSettings();
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException("Không đọc được lan.json cạnh launcher.", ex);
        }
    }

    public LanEndpoint? BackendEndpoint() => Validate(Backend, "backend");

    public LanEndpoint? GameEndpoint(GameId game) => game == GameId.CrossFire
        ? Validate(CrossFire, "crossFire") : Validate(TicTacToe, "ticTacToe");

    private static LanEndpoint? Validate(LanEndpoint? endpoint, string name)
    {
        if (endpoint is null || endpoint.Host == "") return null;
        if (endpoint.Host is not { Length: > 0 } host || host != host.Trim() ||
            Uri.CheckHostName(host) == UriHostNameType.Unknown || endpoint.Port is < 1 or > 65535)
        {
            throw new InvalidOperationException($"Mục {name} trong lan.json cần host và port hợp lệ.");
        }

        return endpoint;
    }
}
