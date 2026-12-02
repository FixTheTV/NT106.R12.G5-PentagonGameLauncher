namespace PentagonLauncher.Shared.Models.Lobby;

public sealed record GameLaunchInfo(int LobbyId, string MatchId, string Host, int Port, string Ticket);
