namespace PentagonLauncher.Shared.Configuration;

public static class GameSettings
{
    public static string Executable(Models.Lobby.GameId game = Models.Lobby.GameId.TicTacToe) => game == Models.Lobby.GameId.CrossFire
        ? Path.Combine(AppContext.BaseDirectory, "Games", "CrossFire", "Client", "CrossFire.exe") : Path.Combine(AppContext.BaseDirectory,
        "Games", "TicTacToe", "Client", "TicTacToe.exe");
}
