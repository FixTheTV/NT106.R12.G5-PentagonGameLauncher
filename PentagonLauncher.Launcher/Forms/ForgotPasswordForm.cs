using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Mail;
using PentagonLauncher.Launcher.Networking;
using PentagonLauncher.Shared.Models;
using PentagonLauncher.Shared.Models.Authentication;

namespace PentagonLauncher.Launcher.Forms;

public partial class ForgotPasswordForm : Form
{
    private readonly LauncherTcpClient client = LauncherTcpClient.Shared;
    public ForgotPasswordForm()
    {
        InitializeComponent(); FormExperience.Apply(this);
        AcceptButton = btnSend;
    }

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        if (!btnSend.Enabled) return;
        string email = txtEmail.Text.Trim();
        if (!MailAddress.TryCreate(email, out var addr) || addr.Address != email)
        {
            lblStatus.Text = "Vui lòng nhập Email đúng định dạng.";
            return;
        }
        btnSend.Enabled = txtEmail.Enabled = false;
        btnSend.Text = "Đang gửi mã..."; lblStatus.Text = "Vui lòng chờ trong khi gửi email.";
        try
        {

            if (!await client.ConnectAsync())
            {
                if (!IsDisposed) lblStatus.Text = "Không kết nối được máy chủ. Kiểm tra mạng và cấu hình server.";
                return;
            }
            if (IsDisposed) return;

            var result = await client.RequestPasswordResetAsync(email);
            if (IsDisposed || Disposing) return;
            if (!result.Success) { lblStatus.Text = result.Message; return; }
            using var otp = new OtpForm(email);
            if (otp.ShowDialog(this) == DialogResult.OK)
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            lblStatus.Text = "Bạn có thể nhập lại email hoặc yêu cầu mã mới.";
        }
        catch (Exception ex) { if (!IsDisposed) { Show(); lblStatus.Text = $"Không gửi được mã: {ex.Message}"; } }
        finally { if (!IsDisposed) { btnSend.Enabled = txtEmail.Enabled = true; btnSend.Text = "Gửi mã xác minh"; } }
    }

    private void btnBack_Click(object? sender, EventArgs e) => Close();
}
