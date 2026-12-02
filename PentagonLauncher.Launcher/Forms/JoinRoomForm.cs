namespace PentagonLauncher.Launcher.Forms;

public partial class JoinRoomForm : Form
{
    private string _username = "";
    private bool _busy;
    public JoinRoomForm() { InitializeComponent(); AcceptButton = join; CancelButton = back; }
    public JoinRoomForm(string username) : this() { _username = username; profileName.Text = "Xin chào, " + username; FormClosing += (_, e) => { if (_busy && PentagonLauncher.Launcher.Networking.LauncherTcpClient.Shared.IsConnected) e.Cancel = true; }; }
    public void SetStatus(string text) => error.Text = text;
    private async void JoinClick(object? sender, EventArgs e)
    {
        if (_busy) return;
        if (!int.TryParse(room.Text.Trim(), out int id) || id <= 0)
        { error.Text = "Nhập mã phòng là số nguyên dương."; return; }
        _busy = true; join.Enabled = false;
        try { await LobbySession.Enter(this, _username, id); }
        finally { _busy = false; if (!IsDisposed) join.Enabled = true; }
    }
    private void PasteClick(object? sender, EventArgs e)
    {
        try { if (Clipboard.ContainsText()) room.Text = Clipboard.GetText().Trim(); }
        catch (System.Runtime.InteropServices.ExternalException) { error.Text = "Không đọc được clipboard. Hãy nhập mã phòng."; }
    }
    private void BackClick(object? sender, EventArgs e) => Close();
    private void piece5_Click(object sender, EventArgs e) { }
    private void heading_Click(object sender, EventArgs e) { }
}
