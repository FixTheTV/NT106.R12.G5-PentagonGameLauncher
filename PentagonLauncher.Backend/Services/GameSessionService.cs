using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using MySqlConnector;
using PentagonLauncher.Shared.Models.Lobby;
using PentagonLauncher.Shared.Protocol;
using PentagonLauncher.Shared.Protocol.Serializers;

namespace PentagonLauncher.Backend.Services;

public sealed class GameSessionService(string connectionString, string publicHost = "127.0.0.1", int publicPort = 7777, GameId game = GameId.TicTacToe)
{
    private int ControlPort => game == GameId.CrossFire ? 12347 : 12346;
    private readonly string gamePublicHost = !string.IsNullOrWhiteSpace(publicHost) &&
        !publicHost.Contains("://", StringComparison.Ordinal) &&
        !publicHost.Contains(':') && publicHost.Length <= 255
            ? publicHost : throw new ArgumentException("Địa chỉ game public không hợp lệ.", nameof(publicHost));
    private readonly int gamePublicPort = publicPort is > 0 and <= 65535
        ? publicPort : throw new ArgumentOutOfRangeException(nameof(publicPort));
    private readonly SemaphoreSlim gate = new(1);
    private TcpClient? server;
    private sealed record Match(int Room, int User1, int User2)
    {
        public TaskCompletionSource<bool> Prepared { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }
    private readonly Dictionary<string, Match> matches = new();
    public event Func<int, Task>? SessionEnded;
    private void NotifyEnded(int lobby)
    {
        // Lobby may be waiting for a prepare ACK while holding its own gate.
        // Never block the control receive loop on that gate.
        _ = Task.Run(async () =>
        {
            try { if (SessionEnded != null) await SessionEnded(lobby); }
            catch (Exception ex) { Console.Error.WriteLine($"[Game] Reset lobby {lobby}: {ex.GetType().Name}"); }
        });
    }
    public async Task RunAsync()
    {
        // Dedicated server runs on this machine; its control channel is local only.
        var listener = new TcpListener(IPAddress.Loopback, ControlPort);
        listener.Start();
        Console.WriteLine($"[Game] {game} control: 127.0.0.1:{ControlPort}");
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
        string match = Guid.NewGuid().ToString("N");
        Task<bool> confirmation;
        GameLaunchInfo[] infos;
        await gate.WaitAsync();
        try
        {
            if (server == null) throw new InvalidOperationException($"{game} server offline (TCP {ControlPort}).");
            if (matches.Values.Any(m => m.Room == lobby)) throw new InvalidOperationException("Phòng đang có phiên chơi.");
            if (matches.Count >= 32) throw new InvalidOperationException("Game server đã đủ 32 trận.");
            var session = new Match(lobby, first, second);
            matches.Add(match, session);
            // Clients connect through the public UDP tunnel; the control channel stays local.
            var host = gamePublicHost;
            var port = gamePublicPort;
            infos = [new(lobby, match, host, port, Convert.ToHexString(RandomNumberGenerator.GetBytes(32)), game), new(lobby, match, host, port, Convert.ToHexString(RandomNumberGenerator.GetBytes(32)), game)];
            confirmation = session.Prepared.Task;
            await Send(new { type = "prepare", match, tickets = infos.Select(x => x.Ticket).ToArray(), users = new[] {first, second} });
        }
        catch (InvalidOperationException) { throw; } catch { server?.Close(); throw; }
        finally { gate.Release(); }
        try { if (!await confirmation.WaitAsync(TimeSpan.FromSeconds(8))) throw new IOException("Game server từ chối trận."); }
        catch
        {
            await gate.WaitAsync();
            try { matches.Remove(match); if (server != null) await Send(new { type = "cancel", match }); }
            finally { gate.Release(); }
            throw;
        }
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
            var abandoned = new List<int>();
            await gate.WaitAsync();
            try
            {
                if (server != null) return;
                if (!hello.TryGetProperty("version", out var version) || version.GetInt32() != 2)
                    throw new IOException("Game server protocol mismatch: expected version 2.");
                var resumed = hello.GetProperty("matches").EnumerateArray().Select(x => x.GetString()!).ToHashSet();
                foreach (var id in matches.Keys.Where(id => !resumed.Contains(id)).ToArray())
                { abandoned.Add(matches[id].Room); matches[id].Prepared.TrySetResult(false); matches.Remove(id); }
                server = peer; accepted = true;
                Console.WriteLine("[Game] Dedicated server đã kết nối.");
                await Send(new { type = "hello_ok", matches = matches.Keys.ToArray() });
            }
            finally { gate.Release(); }
            foreach (var lobby in abandoned) NotifyEnded(lobby);
            while (true)
            {
                var msg = GameControlSerializer.Read(await PacketStreamReader.ReadPacketAsync(peer.GetStream()));
                int ended = 0;
                await gate.WaitAsync();
                try
                {
                    string? type = msg.GetProperty("type").GetString();
                    var match = msg.GetProperty("match").GetString()!;
                    if (!matches.TryGetValue(match, out var session)) continue;
                    if (type == "prepared") session.Prepared.TrySetResult(true);
                    else if (type == "rejected") session.Prepared.TrySetResult(false);
                    else if (type == "result")
                    {
                        int round = msg.GetProperty("round").GetInt32();
                        int winner = msg.GetProperty("winner").GetInt32();
                        string kind = msg.GetProperty("result").GetString() ?? "";
                        if (round < 1 || (winner != 0 && winner != session.User1 && winner != session.User2) || kind is not ("Win" or "Draw" or "Aborted")) throw new IOException("Invalid result");
                        try
                        {
                            await DatabaseService.SaveGameResultAsync(connectionString, match, session.User1, session.User2, round, winner, kind, msg.GetProperty("reason").GetString() ?? "", game);
                            await Send(new { type = "result_ack", match, round });
                        }
                        catch (MySqlException) { Console.Error.WriteLine("Game result pending: database unavailable; server will retry."); }
                    }
                    else if (type == "ended") { ended = session.Room; matches.Remove(match); }
                }
                finally { gate.Release(); }
                if (ended != 0) NotifyEnded(ended);
            }
        }
        catch (Exception ex) { Console.WriteLine($"Game control disconnected ({ex.GetType().Name})."); }
        finally
        {
            peer.Dispose();
            await gate.WaitAsync();
            try { if (accepted && ReferenceEquals(server, peer)) { server = null; foreach (var session in matches.Values) session.Prepared.TrySetResult(false); } }
            finally { gate.Release(); }
        }
    }
}
