using PentagonLauncher.Launcher.Networking;
using PentagonLauncher.Shared.Protocol;
using PentagonLauncher.Shared.Protocol.Serializers;
using PentagonLauncher.Shared.Models.Lobby;

namespace PentagonLauncher.Launcher.Forms;
internal static class LobbySession
{
    public static async Task Enter(Form owner, string username, int? id, bool quickPlay = false, Action<string>? reportError = null)
    {
        var gameId = GameId.TicTacToe;
        if (!id.HasValue)
        {
            using var picker = new GamePickerForm();
            if (picker.ShowDialog(owner) != DialogResult.OK) return;
            gameId = picker.Selection;
        }
        var client = LauncherTcpClient.Shared;
        client.LobbyPlayers.Clear();
        var result = await client.LobbyRequestAsync(quickPlay ? LobbyPacketSerializer.CreateQuickPlayRequest(gameId) : id.HasValue
            ? LobbyPacketSerializer.CreateJoinLobbyRequestPacket(new JoinLobbyRequest { LobbyId = id.Value })
            : LobbyPacketSerializer.CreateCreateRequest(gameId));
        if (!result.Success)
        {
            if (!owner.IsDisposed)
            {
                if (reportError is not null) reportError(result.Message);
                else MessageBox.Show(owner, result.Message, "Không thể vào phòng", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return;
        }
        try
        {
            if (owner.IsDisposed) return;
            using var form = new LobbyForm(username);
            using var game = new PentagonLauncher.Launcher.Services.GameService();
            form.SetRoomId(result.LobbyId);
            form.Text = result.Game == GameId.CrossFire ? "Pentagon | CrossFire" : "Pentagon | Tic Tac Toe";
            if (result.Game == GameId.CrossFire) form.EnableCharacterSelection();
            form.SetLocalSlot(result.LocalSlot);
            bool busy = false, started = false;
            bool gameVisible = false;
            var hidden = new List<(Form Window, double Opacity, bool Taskbar)>();
            using var gameWatch = new System.Windows.Forms.Timer { Interval = 250 };
            void RestoreLauncher()
            {
                gameWatch.Stop();
                gameVisible = false;
                foreach (var item in hidden)
                    if (!item.Window.IsDisposed)
                    {
                        item.Window.Opacity = item.Opacity;
                        item.Window.ShowInTaskbar = item.Taskbar;
                    }
                hidden.Clear();
                if (!form.IsDisposed) form.Enabled = true;
            }
            void HideLauncher()
            {
                if (gameVisible) return;
                gameVisible = true;
                // Hide() ends a modal ShowDialog loop. Keep that loop alive while
                // removing launcher windows from view and the taskbar.
                foreach (Form window in Application.OpenForms.Cast<Form>().ToArray())
                    if (window.Visible)
                    {
                        hidden.Add((window, window.Opacity, window.ShowInTaskbar));
                        window.Opacity = 0;
                        window.ShowInTaskbar = false;
                    }
                form.Enabled = false;
                gameWatch.Start();
            }
            gameWatch.Tick += (_, _) =>
            {
                if (game.IsRunning) return;
                RestoreLauncher();
                form.SetBusy(busy || started);
                form.SetStatus(started
                    ? "Đang chờ máy chủ mở lại phòng..."
                    : "Đã trở về phòng. Hãy sẵn sàng để chơi tiếp.");
                form.Activate();
            };
            void State(LobbyStateUpdate u)
            {
                if (u.LobbyId != result.LobbyId) return;
                form.SetPlayer(u.PlayerSlot, u.Username, u.IsReady);
                started = false;
                form.SetBusy(busy);
                form.SetStatus("Chờ hai người chơi sẵn sàng.");
            }
            void Notification(Packet p)
            {
                if (!form.IsHandleCreated || form.IsDisposed) return;
                try { form.BeginInvoke((Action)(() => {
                    if (form.IsDisposed) return;
                    if (p.Opcode == Opcode.S2C_LobbyStateUpdate) State(LobbyPacketSerializer.ReadLobbyStateUpdate(p));
                    else if (p.Opcode == Opcode.S2C_LobbyChat) { var c = LobbyPacketSerializer.ReadLobbyChat(p); form.AppendChat(c.Username, c.Message); }
                    else if (LobbyPacketSerializer.ReadGameReady(p).LobbyId == result.LobbyId) { started = true; try { var opponent = client.LobbyPlayers.Values.FirstOrDefault(player =>
                            player.LobbyId == result.LobbyId && player.PlayerSlot != result.LocalSlot);
                        game.Launch(LobbyPacketSerializer.ReadGameReady(p), username, opponent?.Username ?? "", form.CharacterId); HideLauncher(); }
                        catch (Exception ex) { MessageBox.Show(form, ex.Message); form.Close(); } }
                })); } catch (InvalidOperationException) { }
            }
            void Disconnected(string reason)
            {
                if (!form.IsHandleCreated || form.IsDisposed) return;
                try { form.BeginInvoke((Action)(() => { if (!form.IsDisposed) { busy = false; form.Close(); } })); } catch (InvalidOperationException) { }
            }
            async Task Request(byte[] packet, bool chat)
            {
                if (busy || started) return;
                busy = true; form.SetBusy(true);
                try { var response = await client.LobbyRequestAsync(packet); if (!form.IsDisposed) { if (!response.Success) form.SetStatus(response.Message); else if (chat) form.ClearChatInput(); } }
                catch (Exception) { if (!form.IsDisposed) form.SetStatus("Không gửi được yêu cầu. Kiểm tra kết nối rồi thử lại."); }
                finally { busy = false; if (!form.IsDisposed) form.SetBusy(started); }
            }
            form.ChatSendRequested += async text => await Request(LobbyPacketSerializer.CreateLobbyChatRequestPacket(new LobbyChatRequest { Message = text }), true);
            form.ReadyChangeRequested += async ready => await Request(LobbyPacketSerializer.CreateSetReadyStateRequestPacket(new SetReadyStateRequest { IsReady = ready }), false);
            form.FormClosing += (_, e) => { if (busy && client.IsConnected) e.Cancel = true; };
            form.Shown += (_, _) => { foreach (var u in client.LobbyPlayers.Values) State(u); };
            client.LobbyNotification += Notification;
            client.OnDisconnected += Disconnected;
            try { form.ShowDialog(owner); }
            finally { client.LobbyNotification -= Notification; client.OnDisconnected -= Disconnected; RestoreLauncher(); }
        }
        finally
        {
            if (client.IsConnected) await client.LobbyRequestAsync(LobbyPacketSerializer.CreateLeaveLobbyRequestPacket());
            client.LobbyPlayers.Clear();
        }
    }
}
