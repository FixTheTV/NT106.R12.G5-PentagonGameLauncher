namespace PentagonLauncher.Shared.Configuration;

public static class GameSettings
{
    public static string Executable() => Path.Combine(AppContext.BaseDirectory,
        "Games", "TicTacToe", "Client", "TicTacToe.exe");
}
