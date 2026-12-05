using PentagonLauncher.Backend.Networking;
using PentagonLauncher.Shared.Protocol;
using PentagonLauncher.Shared.Protocol.Serializers;
using PentagonLauncher.Shared.Models.Lobby;

namespace PentagonLauncher.Backend.Services;

public sealed class LobbyService(GameSessionService games, GameSessionService crossFire)
{
    public async Task EndGame(int id)
    {
        await _gate.WaitAsync();
        try { if (_rooms.TryGetValue(id, out var r)) { r.Started = false; Array.Clear(r.Ready); await Broadcast(r); } }
        finally { _gate.Release(); }
    }
    private sealed class Room(int id, GameId game)
    {
        public int Id = id;
        public GameId Game = game;
        public ClientPeer?[] Players = new ClientPeer?[2];
        public bool[] Ready = new bool[2];
        public bool Started;
    }
    private readonly SemaphoreSlim _gate = new(1);
    private readonly Dictionary<int, Room> _rooms = new();
    private int _nextId;
    private Room? Find(ClientPeer p) => _rooms.Values.FirstOrDefault(r => r.Players.Contains(p));
    private static async Task Send(ClientPeer p, byte[] bytes)
    {
        try { await p.SendPacketAsync(bytes); }
        catch (Exception e) when (e is IOException or System.Net.Sockets.SocketException or OperationCanceledException or ObjectDisposedException) { p.Disconnect(); }
    }
    private static Task Reply(ClientPeer p, bool ok, string message, Room? r = null) => Send(p,
        LobbyPacketSerializer.CreateJoinLobbyResponsePacket(new JoinLobbyResponse { Game = r?.Game ?? GameId.TicTacToe, Success = ok, Message = message, LobbyId = r?.Id ?? 0, PlayerCount = r?.Players.Count(x => x != null) ?? 0, LocalSlot = r == null ? (byte)255 : (byte)Array.IndexOf(r.Players, p) }));
    private static async Task Broadcast(Room r)
    {
        foreach (var p in r.Players.OfType<ClientPeer>())
            for (byte i = 0; i < 2; i++)
                await Send(p, LobbyPacketSerializer.CreateLobbyStateUpdatePacket(new LobbyStateUpdate {
                    LobbyId = r.Id, PlayerCount = r.Players.Count(x => x != null), PlayerSlot = i,
                    Username = r.Players[i]?.Username ?? "", IsReady = r.Ready[i] }));
    }
    private async Task Remove(ClientPeer p)
    {
        var r = Find(p);
        if (r == null) return;
        r.Players[Array.IndexOf(r.Players, p)] = null;
        Array.Clear(r.Ready);
        if (r.Game != GameId.CrossFire) r.Started = false;
        if (r.Players.All(x => x == null)) _rooms.Remove(r.Id);
        else await Broadcast(r);
    }
    public async Task DisconnectAsync(ClientPeer p)
    {
        await _gate.WaitAsync();
        try { await Remove(p); } finally { _gate.Release(); }
    }
    public async Task HandleAsync(ClientPeer p, Packet packet)
    {
        await _gate.WaitAsync();
        try
        {
            if (p.State != ClientState.Authenticated || p.UserId == null) { await Reply(p, false, "Hãy đăng nhập trước."); return; }
            var r = Find(p);
            if (packet.Opcode is Opcode.C2S_CreateLobbyRequest or Opcode.C2S_JoinLobbyRequest or Opcode.C2S_QuickPlayRequest)
            {
                int id = packet.Opcode == Opcode.C2S_JoinLobbyRequest ? LobbyPacketSerializer.ReadJoinLobbyRequest(packet).LobbyId : 0;
                var game = packet.Opcode == Opcode.C2S_JoinLobbyRequest ? GameId.TicTacToe : LobbyPacketSerializer.ReadGameRequest(packet, packet.Opcode);
                if (r != null) { await Reply(p, false, "Bạn đang ở trong một phòng."); return; }
                if (packet.Opcode == Opcode.C2S_QuickPlayRequest)
                {
                    // Selection and insertion both run under _gate: no race for the last slot.
                    r = _rooms.Values.Where(room => room.Game == game && !room.Started &&
                        room.Players.Count(member => member == null) == 1 &&
                        room.Players.Count(member => member is { State: ClientState.Authenticated }) == 1)
                        .OrderBy(room => room.Id).FirstOrDefault();
                    if (r == null) { r = new Room(++_nextId, game); _rooms.Add(r.Id, r); }
                }
                else if (packet.Opcode == Opcode.C2S_CreateLobbyRequest) { r = new Room(++_nextId, game); _rooms.Add(r.Id, r); }
                else if (!_rooms.TryGetValue(id, out r)) { await Reply(p, false, "Phòng không tồn tại."); return; }
                int slot = Array.IndexOf(r.Players, null);
                if (slot < 0 || r.Started) { await Reply(p, false, "Phòng đã đầy hoặc đã bắt đầu."); return; }
                r.Players[slot] = p;
                Array.Clear(r.Ready);
                await Broadcast(r);
                await Reply(p, true, "Đã vào phòng.", r);
                return;
            }
            if (packet.Opcode == Opcode.C2S_LeaveLobbyRequest)
            {
                LobbyPacketSerializer.ReadLeaveLobbyRequest(packet);
                await Remove(p); await Reply(p, true, "Đã rời phòng."); return;
            }
            if (r == null) { await Reply(p, false, "Bạn chưa vào phòng."); return; }
            if (r.Started) { await Reply(p, false, "Phòng đã chuyển sang bước bắt đầu game."); return; }
            if (packet.Opcode == Opcode.C2S_LobbyChat)
            {
                var text = LobbyPacketSerializer.ReadLobbyChatRequest(packet).Message.Trim();
                if (string.IsNullOrWhiteSpace(text)) { await Reply(p, false, "Tin nhắn không được trống."); return; }
                var bytes = LobbyPacketSerializer.CreateLobbyChatPacket(new LobbyChatMessage { Username = p.Username!, Message = text });
                foreach (var member in r.Players.OfType<ClientPeer>()) await Send(member, bytes);
            }
            else
            {
                r.Ready[Array.IndexOf(r.Players, p)] = LobbyPacketSerializer.ReadSetReadyStateRequest(packet).IsReady;
                await Broadcast(r);
                if (r.Players.All(x => x is { State: ClientState.Authenticated }) && r.Ready.All(x => x))
                {
                    try
                    {
                        var service = r.Game == GameId.CrossFire ? crossFire : games;
                        var infos = await service.Prepare(r.Id, r.Players[0]!.UserId!.Value, r.Players[1]!.UserId!.Value);
                        r.Started = true;
                        for (int i = 0; i < 2; i++) await Send(r.Players[i]!, LobbyPacketSerializer.CreateGameReady(infos[i]));
                    }
                    catch (Exception e) when (e is InvalidOperationException or IOException or TimeoutException
                        or OperationCanceledException or System.Net.Sockets.SocketException)
                    {
                        Array.Clear(r.Ready);
                        string gameName = r.Game == GameId.CrossFire ? "CrossFire" : "Tic Tac Toe";
                        string message = $"Máy chủ {gameName} chưa sẵn sàng. Khi máy chủ hoạt động, cả hai hãy bấm Sẵn sàng lại.";
                        Console.Error.WriteLine($"[Lobby {r.Id}] {gameName}: {e.Message}");
                        var notice = LobbyPacketSerializer.CreateLobbyChatPacket(new LobbyChatMessage { Username = "Hệ thống", Message = message });
                        foreach (var member in r.Players.OfType<ClientPeer>()) await Send(member, notice);
                        await Broadcast(r);
                        await Reply(p, false, message);
                        return;
                    }
                }
            }
            await Reply(p, true, "OK", r);
        }
        finally { _gate.Release(); }
    }
}
