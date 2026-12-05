using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
using PentagonLauncher.Launcher.Networking;
using PentagonLauncher.Shared.Models.Authentication;

namespace PentagonLauncher.Launcher.Forms;

public partial class ResetPasswordForm : Form
{
    private readonly LauncherTcpClient client = LauncherTcpClient.Shared;

    private readonly string _email;

    public ResetPasswordForm(string email)
    {
        InitializeComponent(); FormExperience.Apply(this);
        AcceptButton = btnReset;
        _email = email;
    }


    private async void btnReset_Click(object? sender, EventArgs e)
    {
        if (!btnReset.Enabled) return;
        string password = txtPassword.Text;
        if (password.Length < 6) { lblStatus.Text = "Mật khẩu cần tối thiểu 6 ký tự."; return; }
        if (password != txtConfirm.Text) { lblStatus.Text = "Hai mật khẩu không khớp."; return; }
        btnReset.Enabled = txtPassword.Enabled = txtConfirm.Enabled = false;
        btnReset.Text = "Đang lưu..."; lblStatus.Text = "Đang cập nhật mật khẩu.";
        try
        {
            var result = await client.ResetPasswordAsync(_email, password);
            if (IsDisposed || Disposing) return;

            if (result.Success)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else lblStatus.Text = result.Message;
        }
        catch (Exception ex)
        {
            if (IsDisposed || Disposing) return;
            lblStatus.Text = ex.Message;
        }
        finally { if (!IsDisposed) { btnReset.Enabled = txtPassword.Enabled = txtConfirm.Enabled = true; btnReset.Text = "Đặt lại mật khẩu"; } }
    }
}
