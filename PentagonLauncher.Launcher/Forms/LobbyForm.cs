using System.Text;
using PentagonLauncher.Shared.Protocol;

namespace PentagonLauncher.Launcher.Forms;

// Presentation only. Network code subscribes to requests and supplies confirmed state.
public partial class LobbyForm : Form
{
    private readonly string?[] _names = new string?[2];
    private readonly bool[] _ready = new bool[2];
    private int _localSlot;
    private bool _busy;
    private int? _roomId;
    public event Action<string>? ChatSendRequested;
    public event Action<bool>? ReadyChangeRequested;
    public event Action? LeaveRequested;

    public LobbyForm() { InitializeComponent(); FormExperience.Apply(this); hostName.AutoEllipsis = guestName.AutoEllipsis = profileName.AutoEllipsis = true; copy.Text = "Sao chép"; message.TextChanged += (_, _) => send.Enabled = !_busy && !string.IsNullOrWhiteSpace(message.Text); send.Enabled = false; RenderPlayers(); }
    public LobbyForm(string username) : this()
    {
        profileName.Text = "Xin chào, " + username;
        roomId.Text = "Phòng chờ";
        copy.Enabled = false;
        SetPlayer(0, username, false);
        hint.Text = "Giao diện xem trước · chưa kết nối phòng";
    }

    private readonly ComboBox characterPicker = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    public int CharacterId => characterPicker.SelectedIndex + 1;

    public void EnableCharacterSelection()
    {
        var caption = new Label { Text = "Nhân vật", AutoSize = true, ForeColor = ForeColor };
        caption.Location = new Point(wait.Left, players.ClientSize.Height - 38);
        characterPicker.Items.AddRange(["Nhân vật 1", "Nhân vật 2", "Nhân vật 3"]);
        characterPicker.SelectedIndex = 1;
        characterPicker.AccessibleName = caption.Text;
        characterPicker.SetBounds(caption.Left + TextRenderer.MeasureText(caption.Text, caption.Font).Width + 16,
            caption.Top - 4, players.ClientSize.Width / 2, characterPicker.PreferredHeight);
        players.Controls.Add(caption);
        players.Controls.Add(characterPicker);
        caption.BringToFront();
        characterPicker.BringToFront();
    }

    public void SetLocalSlot(int slot)
    {
        if (slot is < 0 or > 1) throw new ArgumentOutOfRangeException(nameof(slot));
        _localSlot = slot;
        RenderPlayers();
    }

    // Call on the WinForms UI thread; null/empty username clears the slot.
    public void SetPlayer(int slot, string? username, bool ready)
    {
        if (slot is < 0 or > 1) throw new ArgumentOutOfRangeException(nameof(slot));
        _names[slot] = string.IsNullOrWhiteSpace(username) ? null : username;
        _ready[slot] = _names[slot] is not null && ready;
        RenderPlayers();
    }

    public void SetStatus(string text) => hint.Text = text;
    public void ClearChatInput() => message.Clear();
    public void SetBusy(bool busy)
    {
        _busy = busy;
        message.ReadOnly = busy;
        send.Enabled = !busy && !string.IsNullOrWhiteSpace(message.Text);
        send.Text = busy ? "Chờ..." : "Gửi";
        RenderPlayers();
    }
    public void AppendChat(string username, string text)
    {
        chat.SelectionStart = chat.TextLength;
        chat.SelectionColor = Color.FromArgb(64, 217, 255);
        chat.AppendText(username + ": ");
        chat.SelectionColor = ForeColor;
        chat.AppendText(text + Environment.NewLine);
        chat.ScrollToCaret();
    }

    private void RenderPlayers()
    {
        count.Text = count2.Text = $"{_names.Count(n => n is not null)}/2";
        hostName.Text = _names[0] ?? "Vị trí trống";
        guestName.Text = _names[1] ?? "Vị trí trống";
        Label[] labels = [hostStatus, guestStatus];
        for (int i = 0; i < 2; i++)
        {
            labels[i].Text = _names[i] is null ? "Đang chờ" : _ready[i] ? "Sẵn sàng" : "Chưa sẵn sàng";
            labels[i].ForeColor = _ready[i] ? Color.FromArgb(116, 236, 182) : Color.FromArgb(170, 168, 205);
        }
        action.Text = _ready[_localSlot] ? "Hủy sẵn sàng" : "Sẵn sàng";
        characterPicker.Enabled = !_busy && !_ready[_localSlot];
        action.Enabled = !_busy && _names[_localSlot] is not null;
        wait.Text = _names.Any(n => n is null) ? "Đang chờ người chơi khác tham gia..." : _ready.All(r => r) ? "Cả hai đã sẵn sàng. Đang chuẩn bị trận đấu..." : _ready[_localSlot] ? "Bạn đã sẵn sàng. Đang chờ đối thủ." : "Đã đủ 2 người. Hãy chọn Sẵn sàng để chơi.";
    }

    private void ActionClick(object? sender, EventArgs e)
    {
        if (ReadyChangeRequested is null) { hint.Text = "Chưa kết nối phòng."; return; }
        ReadyChangeRequested.Invoke(!_ready[_localSlot]);
    }
    private void SendClick(object? sender, EventArgs e)
    {
        if (_busy) return;
        string text = message.Text.Trim();
        if (text.Length == 0) return;
        if (Encoding.UTF8.GetByteCount(text) > PacketConstants.MaximumChatByteLength)
        { hint.Text = $"Tin nhắn tối đa {PacketConstants.MaximumChatByteLength} byte UTF-8."; return; }
        if (ChatSendRequested is null) { hint.Text = "Chưa kết nối chat."; return; }
        ChatSendRequested.Invoke(text);
    }
    private void MessageKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        SendClick(sender, EventArgs.Empty);
    }
    public void SetRoomId(int id)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        _roomId = id;
        roomId.Text = $"ID: {id}";
        copy.Enabled = true;
    }
    private void CopyClick(object? sender, EventArgs e)
    {
        if (_roomId is null) return;
        try { Clipboard.SetText(_roomId.Value.ToString()); hint.Text = "Đã sao chép mã phòng. Gửi mã này cho bạn bè."; }
        catch (System.Runtime.InteropServices.ExternalException) { hint.Text = "Không sao chép được mã phòng."; }
    }
    private void LeaveClick(object? sender, EventArgs e) => Close();
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        LeaveRequested?.Invoke();
    }
}
