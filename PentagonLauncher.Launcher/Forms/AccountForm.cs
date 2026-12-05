namespace PentagonLauncher.Launcher.Forms;

public partial class AccountForm : Form
{
    public AccountForm() : this("demo") { }
    public AccountForm(string username)
    {
        InitializeComponent(); FormExperience.Apply(this);
        lblUsername.Text = username;
        lblUsername.AutoEllipsis = true;
        lblEmailHeader.Text = "PHIÊN";
        lblEmail.Text = "Đã đăng nhập";
        lblDateHeader.Text = "THÀNH TÍCH";
        lblCreated.Text = "Xem trong Bảng xếp hạng";
        CancelButton = btnBack;
    }
    private void btnBack_Click(object? sender, EventArgs e) => Close();
}
