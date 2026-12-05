using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
namespace PentagonLauncher.Launcher.Forms;

public partial class LauncherForm : Form
{
    private readonly string _username;
    public string? DisconnectReason { get; private set; }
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
            DisconnectReason = "Mất kết nối với máy chủ. Vui lòng đăng nhập lại.";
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
        InitializeComponent(); FormExperience.Apply(this);
        _username = username;
        lblUsername.Text = _username;
        lblUsername.AutoEllipsis = true;
        lblInfoBody.Text = "Chơi nhanh để tìm đối thủ, hoặc tạo phòng\n rồi chia sẻ mã cho bạn bè. Cả hai sẵn sàng để chơi.";
        lblRankHeader.Text = "Top 10 người chơi • Xếp theo tỷ lệ thắng";
        var rankHelp = new Label { Text = "Thắng và thua được cập nhật sau mỗi trận.\nCùng tỷ lệ? Người chơi trận gần nhất đứng trước.", Location = new Point(23, 90), Size = new Size(465, 65), ForeColor = Color.FromArgb(190, 186, 218), BackColor = Color.Transparent };
        var rankOpen = new Controls.NeonButton { Text = "Xem bảng xếp hạng", Location = new Point(23, 165), Size = new Size(240, 44) };
        float scale = rankPanel.Width / 511f;
        rankHelp.Bounds = new Rectangle((int)(23 * scale), (int)(90 * scale), (int)(465 * scale), (int)(65 * scale));
        rankHelp.Font = lblInfoBody.Font;
        rankOpen.Bounds = new Rectangle((int)(23 * scale), (int)(165 * scale), (int)(260 * scale), (int)(44 * scale));
        rankOpen.Font = btnJoin1.Font;
        rankOpen.Click += btnLeaderboard_Click;
        rankPanel.Controls.Add(rankHelp); rankPanel.Controls.Add(rankOpen);
        btnJoin1.Text = "Nhập mã phòng";
        lblTopSub.Text = "Chơi nhanh tìm phòng trống hoặc tạo phòng cùng bạn bè.";
    }

    private void btnHome_Click(object? sender, EventArgs e) =>
        btnQuick.Focus();

    private async void btnQuick_Click(object? sender, EventArgs e)
    {
        Enabled = false; btnQuick.Text = "Đang tìm phòng...";
        try { await LobbySession.Enter(this, _username, null, quickPlay: true, reportError: text => lblTopSub.Text = text); }
        catch (Exception) { if (!IsDisposed) lblTopSub.Text = "Không thể vào phòng. Kiểm tra kết nối rồi thử lại."; }
        finally { if (!IsDisposed) { Enabled = true; btnQuick.Text = "▶   Chơi nhanh"; } }
    }

    private void btnRooms_Click(object? sender, EventArgs e)
    {
        using var form = new JoinRoomForm(_username);
        form.ShowDialog(this);
    }

    private async void BtnCreateRoomClick(object? sender, EventArgs e)
    {
        Enabled = false; btnJoin2.Text = "Đang tạo phòng...";
        try { await LobbySession.Enter(this, _username, null, reportError: text => lblTopSub.Text = text); }
        catch (Exception) { if (!IsDisposed) lblTopSub.Text = "Không thể tạo phòng. Kiểm tra kết nối rồi thử lại."; }
        finally { if (!IsDisposed) { Enabled = true; btnJoin2.Text = "Tạo phòng"; } }
    }

    private void lblBuild_Click(object sender, EventArgs e) { }

    private void btnLeaderboard_Click(object? sender, EventArgs e)
    {
        using var form = new LeaderboardForm(_username);
        form.ShowDialog(this);
    }

    private void btnAccount_Click(object? sender, EventArgs e)
    {
        using var account = new AccountForm(_username);
        account.ShowDialog(this);
    }

    private void btnLogout_Click(object? sender, EventArgs e) => Close();
}
