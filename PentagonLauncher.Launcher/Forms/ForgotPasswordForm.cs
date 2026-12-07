using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Mail;
using PentagonLauncher.Launcher.Networking;
using PentagonLauncher.Shared.Models;
using PentagonLauncher.Shared.Models.Authentication;
using PentagonLauncher.Launcher.Validation;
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

        if (!EmailAddressValidator.IsValid(email))
        {
            lblStatus.Text = "Email không đúng định dạng. Vui lòng kiểm tra lại.";
            txtEmail.Focus();
            return;
        }

        string? suggestedEmail = EmailAddressValidator.GetSuggestedEmail(email);

        if (suggestedEmail != null)
        {
            DialogResult choice = MessageBox.Show(
                $"Bạn đã nhập: {email}\n\n" +
                $"Có phải bạn muốn nhập: {suggestedEmail} không?\n\n" +
                "Chọn Yes để sửa; No để giữ địa chỉ đã nhập; " +
                "Cancel để kiểm tra lại.",
                "Kiểm tra địa chỉ email",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (choice == DialogResult.Yes)
            {
                // Chỉ sửa địa chỉ, chưa gửi yêu cầu tới Backend.
                txtEmail.Text = suggestedEmail;
                txtEmail.Focus();
                lblStatus.Text = "Đã sửa email. Vui lòng kiểm tra và bấm Gửi mã lại.";

                return;
            }

            if (choice != DialogResult.No)
            {
                // Cancel hoặc đóng hộp thoại: không gửi yêu cầu.
                txtEmail.Focus();
                return;
            }

            // No: giữ nguyên email đã nhập và tiếp tục luồng cũ.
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
