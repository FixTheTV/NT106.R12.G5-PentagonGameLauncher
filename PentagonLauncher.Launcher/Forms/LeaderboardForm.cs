using PentagonLauncher.Shared.Models.Lobby;
using PentagonLauncher.Launcher.Networking;
using PentagonLauncher.Launcher.Controls;
namespace PentagonLauncher.Launcher.Forms;

public sealed class LeaderboardForm : Form
{
    private readonly DataGridView grid = new();
    private readonly Label status = new();
    private readonly NeonButton refresh = new();
    private readonly ComboBox games = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 155 };
    private bool loading;
    private readonly string username;
    public LeaderboardForm(string username = "")
    {
        this.username = username;
        Text = "Pentagon • Bảng xếp hạng";
        ClientSize = new Size(850, 650);
        MinimumSize = new Size(750, 600);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(20, 17, 39);
        ForeColor = Color.FromArgb(235, 232, 255);
        Font = new Font("Segoe UI", 11);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(28), RowCount = 5, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        layout.Controls.Add(new Label { Text = "TOP 10  /  BẢNG XẾP HẠNG", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(64,217,255), Font = new Font("Segoe UI", 21, FontStyle.Bold) }, 0, 0);
        layout.Controls.Add(new Label { Text = "Xếp theo tỷ lệ thắng. Bằng tỷ lệ: người vừa hoàn tất trận gần nhất đứng trước.\nTrận hòa và trận bị hủy không cộng thắng/thua.", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(170,168,205), Font = new Font("Segoe UI", 10) }, 0, 1);
        grid.Dock = DockStyle.Fill; grid.ReadOnly = true; grid.AllowUserToAddRows = false; grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false; grid.RowHeadersVisible = false; grid.AutoGenerateColumns = false;
        grid.BackgroundColor = Color.FromArgb(31,26,53); grid.BorderStyle = BorderStyle.None;
        grid.EnableHeadersVisualStyles = false; grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(57,42,86), ForeColor = ForeColor, Font = new Font(Font, FontStyle.Bold), SelectionBackColor = Color.FromArgb(57,42,86) };
        grid.DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(31,26,53), ForeColor = ForeColor, SelectionBackColor = Color.FromArgb(72,52,105), SelectionForeColor = Color.White, Padding = new Padding(6) };
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(38,31,64);
        grid.GridColor = Color.FromArgb(64,56,102); grid.RowTemplate.Height = 34;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; grid.MultiSelect = false;
        foreach (var (name, weight) in new[] { ("Hạng", 55f), ("Tên người chơi", 170f), ("Game", 130f), ("Thắng", 65f), ("Thua", 65f), ("Tỷ lệ", 80f) })
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = name, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable });
        grid.Columns[0].MinimumWidth = TextRenderer.MeasureText("Hạng", grid.ColumnHeadersDefaultCellStyle.Font).Width + 28;
        layout.Controls.Add(grid, 0, 2);
        status.Dock = DockStyle.Fill; status.TextAlign = ContentAlignment.MiddleLeft; status.ForeColor = Color.FromArgb(170,168,205);
        layout.Controls.Add(status, 0, 3);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var back = new NeonButton { Text = "Quay lại", Size = new Size(140, 40) }; back.Click += (_, _) => Close();
        refresh.Text = "Làm mới"; refresh.Size = new Size(140, 40); refresh.Click += async (_, _) => await Reload();
        games.Items.AddRange(["Tic Tac Toe", "CrossFire"]);
        games.SelectedIndex = 0;
        games.AccessibleName = "Chọn game để xem bảng xếp hạng";
        games.SelectedIndexChanged += async (_, _) => await Reload();
        buttons.Controls.Add(back); buttons.Controls.Add(refresh); buttons.Controls.Add(games); layout.Controls.Add(buttons, 0, 4);
        Controls.Add(layout); CancelButton = back;
        Shown += async (_, _) => await Reload();
    }
    private async Task Reload()
    {
        if (loading) return;
        grid.Rows.Clear();
        games.Enabled = false;
        loading = true; refresh.Enabled = false; refresh.Text = "Đang tải..."; status.Text = "Đang tải bảng xếp hạng...";
        try
        {
            var rows = await LauncherTcpClient.Shared.GetLeaderboardAsync(games.SelectedIndex == 1 ? GameId.CrossFire : GameId.TicTacToe);
            if (IsDisposed) return;
            grid.Rows.Clear();
            for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                grid.Rows.Add(i + 1, r.Username, r.Game, r.Wins, r.Losses, $"{100.0 * r.Wins / ((long)r.Wins + r.Losses):0.##}%");
                if (i == 0) grid.Rows[i].DefaultCellStyle.ForeColor = Color.FromArgb(255,218,120);
                if (r.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    grid.Rows[i].Cells[1].Value = r.Username + " (bạn)";
                    grid.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(52, 43, 81);
                }
            }
            grid.ClearSelection();
            status.Text = rows.Count == 0 ? "Bảng xếp hạng đang trống." : $"Đang hiển thị {rows.Count}/10 người chơi • Cập nhật lúc {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            if (!IsDisposed) { grid.Rows.Clear(); status.Text = ex is InvalidOperationException ? ex.Message : "Không tải được bảng xếp hạng. Kiểm tra kết nối rồi thử lại."; }
        }
        finally { loading = false; if (!IsDisposed) { games.Enabled = true; refresh.Enabled = true; refresh.Text = "Làm mới"; } }
    }
}
