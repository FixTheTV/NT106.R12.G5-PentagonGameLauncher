using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
using PentagonLauncher.Launcher.Networking;

namespace PentagonLauncher.Launcher.Forms {

    public partial class LoginForm : Form
    {
        private readonly LauncherTcpClient client = LauncherTcpClient.Shared;
        public LoginForm()
        {
            InitializeComponent(); FormExperience.Apply(this);
            AcceptButton = btnLogin;
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            if (!btnLogin.Enabled) return;
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                lblStatus.Text = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                return;
            }

            SetBusy(true);
            lblStatus.Text = "Đang kết nối...";

            try
            {
                var result = await client.ConnectAsync();
                if (IsDisposed || Disposing) return;
                if (!result)
                {
                    lblStatus.Text = "Không kết nối được máy chủ. Kiểm tra mạng và cấu hình server.";
                    SetBusy(false);
                    return;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex is InvalidOperationException ? ex.Message : "Không kết nối được máy chủ. Vui lòng thử lại.";
                SetBusy(false);
                return;
            }

            try
            {
                var result = await client.LoginAsync(username, password);
                if (IsDisposed || Disposing) { await client.LogoutAsync(); return; }
                if (!result.Success)
                {
                    lblStatus.Text = result.Message;
                    return;
                }

                lblStatus.Text = "Đăng nhập thành công.";
                txtPassword.Clear();
                // Username dùng giá trị Backend trả về, không dùng trực tiếp ô input.
                using var launcher = new LauncherForm(result.Username);
                Hide();
                try { launcher.ShowDialog(this); }
                finally { try { await client.LogoutAsync(); } finally { if (!IsDisposed) Show(); } }
                Show();
                txtPassword.Clear();
                txtUsername.Focus();
                lblStatus.Text = launcher.DisconnectReason ?? "Bạn đã đăng xuất.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Không thể đăng nhập: {ex.Message}";
            }
            finally { if (!IsDisposed) { SetBusy(false); txtPassword.Focus(); } }
        }

        private void SetBusy(bool busy)
        {
            btnLogin.Enabled = btnRegister.Enabled = lnkForgot.Enabled = !busy;
            txtUsername.Enabled = txtPassword.Enabled = !busy;
            btnLogin.Text = busy ? "Đang đăng nhập..." : "Đăng nhập";
        }

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            using var form = new RegisterForm();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                txtUsername.Text = form.VerifiedUsername;
                lblStatus.Text = "Email đã xác minh. Đăng nhập để bắt đầu!";
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void lnkForgot_Click(object? sender, EventArgs e)
        {
            using var form = new ForgotPasswordForm();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                lblStatus.Text = "Đã đổi mật khẩu. Đăng nhập bằng mật khẩu mới.";
                txtPassword.Clear(); txtPassword.Focus();
            }
        }
    }
}


