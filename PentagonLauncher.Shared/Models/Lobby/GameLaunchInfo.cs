namespace PentagonLauncher.Shared.Models.Lobby;

public sealed record GameLaunchInfo(int LobbyId, string MatchId, string Host, int Port, string Ticket, GameId Game = GameId.TicTacToe);

public enum GameId : byte { TicTacToe = 0, CrossFire = 1 }
