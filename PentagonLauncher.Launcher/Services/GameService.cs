using System.Diagnostics;
using PentagonLauncher.Launcher.Networking;
using PentagonLauncher.Shared.Configuration;

namespace PentagonLauncher.Launcher.Services;

public sealed class GameService : IDisposable
{
    private Process? _game;
    public bool IsRunning => _game is { HasExited: false };
    public void Launch(PentagonLauncher.Shared.Models.Lobby.GameLaunchInfo infoData, string playerName, string opponentName, int characterId)
    {
        if (_game is { HasExited: false }) return;
        _game?.Dispose();
        var host = infoData.Host; var port = infoData.Port;
        string exe = GameSettings.Executable(infoData.Game);
        if (!File.Exists(exe)) throw new IOException("Không tìm thấy game tại " + exe + ".");
        var info = new ProcessStartInfo(exe) { UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(exe)! };
        info.ArgumentList.Add("--");
        info.ArgumentList.Add($"--server-ip={host}");
        info.ArgumentList.Add($"--server-port={port}");
        if (LanConnectionSettings.Load().GameEndpoint(infoData.Game) is { } lan)
        {
            info.ArgumentList.Add($"--lan-server-ip={lan.Host}");
            info.ArgumentList.Add($"--lan-server-port={lan.Port}");
        }
        info.ArgumentList.Add($"--match-id={infoData.MatchId}");
        info.ArgumentList.Add($"--join-ticket={infoData.Ticket}");
        info.ArgumentList.Add($"--player-name={playerName}");
        info.ArgumentList.Add($"--opponent-name={opponentName}");
        if (infoData.Game == PentagonLauncher.Shared.Models.Lobby.GameId.CrossFire)
            info.ArgumentList.Add($"--character-id={characterId}");
        _game = Process.Start(info) ?? throw new IOException("Không mở được game.");
    }
    public void Dispose()
    {
        if (_game == null) return;
        try { if (!_game.HasExited) _game.Kill(entireProcessTree: true); }
        catch (InvalidOperationException) { }
        finally { _game.Dispose(); _game = null; }
    }
}
