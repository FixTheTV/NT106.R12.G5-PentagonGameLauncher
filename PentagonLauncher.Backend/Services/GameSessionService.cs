using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using MySqlConnector;
using PentagonLauncher.Shared.Models.Lobby;
using PentagonLauncher.Shared.Protocol;
using PentagonLauncher.Shared.Protocol.Serializers;

namespace PentagonLauncher.Backend.Services;

public sealed class GameSessionService(string connectionString)
{
    private readonly SemaphoreSlim gate = new(1);
    private TcpClient? server;
    private string? match;
    private int room, user1, user2;
    private TaskCompletionSource<bool>? prepared;
    public event Func<int, Task>? SessionEnded;
    public async Task RunAsync()
    {
        // Dedicated server runs on this machine; its control channel is local only.
        var listener = new TcpListener(IPAddress.Loopback, 12346);
        listener.Start();
        Console.WriteLine("[Game] Chờ TicTacToeServer tại 127.0.0.1:12346.");
        while (true)
        {
            var peer = await listener.AcceptTcpClientAsync();
            _ = Handle(peer);
        }
    }
    private async Task Send(object message)
    {
        if (server == null) throw new IOException("Game server chưa kết nối.");
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await server.GetStream().WriteAsync(GameControlSerializer.Create(message), timeout.Token);
    }
    public async Task<GameLaunchInfo[]> Prepare(int lobby, int first, int second)
    {
        Task<bool> confirmation;
        GameLaunchInfo[] infos;
        await gate.WaitAsync();
        try
        {
            if (server == null) throw new InvalidOperationException("Chưa có TicTacToeServer kết nối tới backend trên máy này (TCP 12346).");
            if (match != null) throw new InvalidOperationException("Game server đang có một phiên chơi chưa kết thúc.");
            match = Guid.NewGuid().ToString("N"); room = lobby; user1 = first; user2 = second;
            // Launcher uses the address of its existing backend connection.
            var host = "";
            var port = 7777;
            infos = [new(lobby, match, host, port, Convert.ToHexString(RandomNumberGenerator.GetBytes(32))), new(lobby, match, host, port, Convert.ToHexString(RandomNumberGenerator.GetBytes(32)))];
            prepared = new(TaskCreationOptions.RunContinuationsAsynchronously);
            confirmation = prepared.Task;
            await Send(new { type = "prepare", match, tickets = infos.Select(x => x.Ticket).ToArray(), users = new[] {first, second} });
        }
        catch (InvalidOperationException) { throw; } catch { server?.Close(); throw; }
        finally { gate.Release(); }
        try { if (!await confirmation.WaitAsync(TimeSpan.FromSeconds(8))) throw new IOException("Game server từ chối trận."); }
        catch (InvalidOperationException) { throw; } catch { server?.Close(); throw; }
        return infos;
    }
    private async Task Handle(TcpClient peer)
    {
        bool accepted = false;
        try
        {
            using var helloTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var hello = GameControlSerializer.Read(await PacketStreamReader.ReadPacketAsync(peer.GetStream(), helloTimeout.Token));
            if (hello.GetProperty("type").GetString() != "hello") return;
            int abandoned = 0;
            await gate.WaitAsync();
            try
            {
                if (server != null) return;
                if (match != null && (!hello.TryGetProperty("match", out var resume) || resume.GetString() != match))
                { abandoned = room; match = null; }
                server = peer; accepted = true;
                Console.WriteLine("[Game] Dedicated server đã kết nối.");
                await Send(new { type = "hello_ok", match = match ?? "" });
            }
            finally { gate.Release(); }
            if (abandoned != 0 && SessionEnded != null) await SessionEnded(abandoned);
            while (true)
            {
                var msg = GameControlSerializer.Read(await PacketStreamReader.ReadPacketAsync(peer.GetStream()));
                int ended = 0;
                await gate.WaitAsync();
                try
                {
                    string? type = msg.GetProperty("type").GetString();
                    if (msg.GetProperty("match").GetString() != match) continue;
                    if (type == "prepared") prepared?.TrySetResult(true);
                    else if (type == "result")
                    {
                        int round = msg.GetProperty("round").GetInt32();
                        int winner = msg.GetProperty("winner").GetInt32();
                        string kind = msg.GetProperty("result").GetString() ?? "";
                        if (round < 1 || (winner != 0 && winner != user1 && winner != user2) || kind is not ("Win" or "Draw" or "Aborted")) throw new IOException("Invalid result");
                        try
                        {
                            await Save(round, winner, kind, msg.GetProperty("reason").GetString() ?? "");
                            await Send(new { type = "result_ack", match, round });
                        }
                        catch (MySqlException) { Console.Error.WriteLine("Game result pending: database unavailable; server will retry."); }
                    }
                    else if (type == "ended") { ended = room; match = null; }
                }
                finally { gate.Release(); }
                if (ended != 0 && SessionEnded != null) await SessionEnded(ended);
            }
        }
        catch (Exception ex) { Console.WriteLine($"Game control disconnected ({ex.GetType().Name})."); }
        finally
        {
            peer.Dispose();
            int ended = 0;
            await gate.WaitAsync();
            try { if (accepted && ReferenceEquals(server, peer)) { server = null; prepared?.TrySetResult(false); } }
            finally { gate.Release(); }
            if (ended != 0 && SessionEnded != null) await SessionEnded(ended);
        }
    }
    private Task Save(int round, int winner, string kind, string reason) =>
        DatabaseService.SaveGameResultAsync(connectionString, match!, user1, user2, round, winner, kind, reason);
}
