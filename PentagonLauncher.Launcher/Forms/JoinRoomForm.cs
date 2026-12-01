namespace PentagonLauncher.Launcher.Forms;

public partial class JoinRoomForm : Form
{
    public event Action<int>? JoinRequested;
    public JoinRoomForm() { InitializeComponent(); AcceptButton = join; CancelButton = back; }
    public JoinRoomForm(string username) : this() => profileName.Text = "Xin chào, " + username;
    public void SetStatus(string text) => error.Text = text;
    private void JoinClick(object? sender, EventArgs e)
    {
        if (!int.TryParse(room.Text.Trim(), out int id) || id <= 0)
        { error.Text = "Nhập mã phòng là số nguyên dương."; return; }
        if (JoinRequested is null) { error.Text = "Chưa kết nối chức năng vào phòng."; return; }
        JoinRequested.Invoke(id);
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
