using PentagonLauncher.Shared.Models.Lobby;
using PentagonLauncher.Launcher.Controls;

namespace PentagonLauncher.Launcher.Forms;

internal sealed class GamePickerForm : Form
{
    public GameId Selection { get; private set; }
    public GamePickerForm()
    {
        Text = "Chọn game";
        ClientSize = new Size(420, 150);
        BackColor = Color.FromArgb(29, 24, 48);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Controls.Add(new Label { Text = "Bạn muốn chơi game nào?", ForeColor = Color.White, Location = new Point(22, 20), AutoSize = true, Font = new Font("Segoe UI", 14) });
        AddGame("Tic Tac Toe", GameId.TicTacToe, 22);
        AddGame("CrossFire", GameId.CrossFire, 218);
    }
    private void AddGame(string title, GameId id, int left)
    {
        var button = new NeonButton { Text = title, Location = new Point(left, 69), Size = new Size(180, 52) };
        button.Click += (_, _) => { Selection = id; DialogResult = DialogResult.OK; };
        Controls.Add(button);
    }
}
