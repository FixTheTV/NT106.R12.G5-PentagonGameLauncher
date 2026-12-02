using System.Diagnostics;
using PentagonLauncher.Shared.Configuration;

namespace PentagonLauncher.Launcher.Services;

public sealed class GameService : IDisposable
{
    private Process? _game;
    public bool IsRunning => _game is { HasExited: false };
    public void Launch(PentagonLauncher.Shared.Models.Lobby.GameLaunchInfo infoData)
    {
        if (_game is { HasExited: false }) return;
        _game?.Dispose();
        var host = infoData.Host; var port = infoData.Port;
        string exe = GameSettings.Executable();
        if (!File.Exists(exe)) throw new IOException("Không tìm thấy game trong Games/TicTacToe/Client.");
        var info = new ProcessStartInfo(exe) { UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(exe)! };
        info.ArgumentList.Add("--");
        info.ArgumentList.Add($"--server-ip={host}");
        info.ArgumentList.Add($"--server-port={port}");
        info.ArgumentList.Add($"--match-id={infoData.MatchId}");
        info.ArgumentList.Add($"--join-ticket={infoData.Ticket}");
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
