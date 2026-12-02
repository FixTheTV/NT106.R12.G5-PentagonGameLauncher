using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
namespace PentagonLauncher.Launcher.Forms;

public partial class LauncherForm : Form
{
    private readonly string _username;
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Networking.LauncherTcpClient.Shared.OnDisconnected += ConnectionLost;
        if (!Networking.LauncherTcpClient.Shared.IsConnected) ConnectionLost("Kết nối đã đóng.");
    }
    private void ConnectionLost(string reason)
    {
        if (IsDisposed || !IsHandleCreated) return;
        try { BeginInvoke((Action)(() => {
            if (IsDisposed) return;
            foreach (var child in OwnedForms) child.Close();
            Close();
        })); } catch (InvalidOperationException) { }
    }
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        Networking.LauncherTcpClient.Shared.OnDisconnected -= ConnectionLost;
        base.OnFormClosed(e);
    }

    public LauncherForm() : this("demo") { }

    public LauncherForm(string username)
    {
        InitializeComponent();
        _username = username;
        lblUsername.Text = _username;
        lblUsername.AutoEllipsis = true;
    }

    private void btnHome_Click(object? sender, EventArgs e) =>
        MessageBox.Show(this, "Bạn đang ở trang chủ Launcher.", "Caro Online");

    private async void btnQuick_Click(object? sender, EventArgs e)
    {
        Enabled = false;
        try { await LobbySession.Enter(this, _username, null, quickPlay: true); }
        finally { if (!IsDisposed) Enabled = true; }
    }

    private void btnRooms_Click(object? sender, EventArgs e)
    {
        using var form = new JoinRoomForm(_username);
        form.ShowDialog(this);
    }

    private async void BtnCreateRoomClick(object? sender, EventArgs e)
    {
        Enabled = false;
        try { await LobbySession.Enter(this, _username, null); }
        finally { if (!IsDisposed) Enabled = true; }
    }

    private void lblBuild_Click(object sender, EventArgs e) { }

    private void btnLeaderboard_Click(object? sender, EventArgs e) =>
        MessageBox.Show(this, "Bảng xếp hạng sẽ được bổ sung khi có API gameplay.", "Xếp hạng");

    private void btnAccount_Click(object? sender, EventArgs e)
    {
        using var account = new AccountForm(_username);
        account.ShowDialog(this);
    }

    private void btnLogout_Click(object? sender, EventArgs e) => Close();
}
