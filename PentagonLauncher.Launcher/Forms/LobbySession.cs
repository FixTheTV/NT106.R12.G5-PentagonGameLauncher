using PentagonLauncher.Launcher.Networking;
using PentagonLauncher.Shared.Protocol;
using PentagonLauncher.Shared.Protocol.Serializers;
using PentagonLauncher.Shared.Models.Lobby;

namespace PentagonLauncher.Launcher.Forms;
internal static class LobbySession
{
    public static async Task Enter(Form owner, string username, int? id)
    {
        var client = LauncherTcpClient.Shared;
        client.LobbyPlayers.Clear();
        var result = await client.LobbyRequestAsync(id.HasValue
            ? LobbyPacketSerializer.CreateJoinLobbyRequestPacket(new JoinLobbyRequest { LobbyId = id.Value })
            : LobbyPacketSerializer.CreateCreateRequest());
        if (!result.Success) { if (!owner.IsDisposed) MessageBox.Show(owner, result.Message); return; }
        try
        {
            if (owner.IsDisposed) return;
            using var form = new LobbyForm(username);
            using var game = new PentagonLauncher.Launcher.Services.GameService();
            form.SetRoomId(result.LobbyId);
            bool busy = false, started = false;
            void State(LobbyStateUpdate u)
            {
                if (u.LobbyId != result.LobbyId) return;
                form.SetPlayer(u.PlayerSlot, u.Username, u.IsReady);
                if (u.Username == username) form.SetLocalSlot(u.PlayerSlot);
                started = false;
                form.SetStatus("Chờ hai người chơi sẵn sàng.");
            }
            void Notification(Packet p)
            {
                if (!form.IsHandleCreated || form.IsDisposed) return;
                try { form.BeginInvoke((Action)(() => {
                    if (form.IsDisposed) return;
                    if (p.Opcode == Opcode.S2C_LobbyStateUpdate) State(LobbyPacketSerializer.ReadLobbyStateUpdate(p));
                    else if (p.Opcode == Opcode.S2C_LobbyChat) { var c = LobbyPacketSerializer.ReadLobbyChat(p); form.AppendChat(c.Username, c.Message); }
                    else if (LobbyPacketSerializer.ReadGameReady(p).LobbyId == result.LobbyId) { started = true; try { game.Launch(LobbyPacketSerializer.ReadGameReady(p) with { Host = client.GameServerHost }); form.SetStatus("Game đã mở. Rời phòng để kết thúc phiên chơi."); }
                        catch (Exception ex) { MessageBox.Show(form, ex.Message); form.Close(); } }
                })); } catch (InvalidOperationException) { }
            }
            void Disconnected(string reason)
            {
                if (!form.IsHandleCreated || form.IsDisposed) return;
                try { form.BeginInvoke((Action)(() => { if (!form.IsDisposed) { MessageBox.Show(form, reason); form.Close(); } })); } catch (InvalidOperationException) { }
            }
            async Task Request(byte[] packet, bool chat)
            {
                if (busy || started) return;
                busy = true;
                try { var response = await client.LobbyRequestAsync(packet); if (!form.IsDisposed) { if (!response.Success) form.SetStatus(response.Message); else if (chat) form.ClearChatInput(); } }
                finally { busy = false; }
            }
            form.ChatSendRequested += async text => await Request(LobbyPacketSerializer.CreateLobbyChatRequestPacket(new LobbyChatRequest { Message = text }), true);
            form.ReadyChangeRequested += async ready => await Request(LobbyPacketSerializer.CreateSetReadyStateRequestPacket(new SetReadyStateRequest { IsReady = ready }), false);
            form.FormClosing += (_, e) => { if (busy) e.Cancel = true; };
            form.Shown += (_, _) => { foreach (var u in client.LobbyPlayers.Values) State(u); };
            client.LobbyNotification += Notification;
            client.OnDisconnected += Disconnected;
            try { form.ShowDialog(owner); }
            finally { client.LobbyNotification -= Notification; client.OnDisconnected -= Disconnected; }
        }
        finally
        {
            if (client.IsConnected) await client.LobbyRequestAsync(LobbyPacketSerializer.CreateLeaveLobbyRequestPacket());
            client.LobbyPlayers.Clear();
        }
    }
}
