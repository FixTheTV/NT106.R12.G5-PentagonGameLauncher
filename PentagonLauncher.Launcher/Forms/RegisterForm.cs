using System;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Windows.Forms;
using PentagonLauncher.Launcher.Networking;
using PentagonLauncher.Shared.Interfaces;
using PentagonLauncher.Shared.Models.Authentication;
using PentagonLauncher.Launcher.Validation;
namespace PentagonLauncher.Launcher.Forms;

/// <summary>
/// Form đăng ký: nhập và xác minh OTP trực tiếp bên dưới Email.
/// UI cập nhật trạng thái theo kết quả phản hồi từ server.
/// </summary>
public partial class RegisterForm : Form
{
    private readonly LauncherTcpClient client = LauncherTcpClient.Shared;
    private readonly TextBox[] _digits;
    private string _requestedEmail = "";
    private string _verifiedEmail = "";
    private bool _changingOtp;

    private bool _busy;
    private long _resendAt;
    private readonly System.Windows.Forms.Timer _resendClock = new() { Interval = 1000 };

    public string VerifiedUsername { get; private set; } = "";

    public RegisterForm()
    {
        InitializeComponent(); FormExperience.Apply(this);
        _digits = new[] { txtOtp1, txtOtp2, txtOtp3, txtOtp4, txtOtp5, txtOtp6 };
        foreach (TextBox digit in _digits)
        {
            digit.KeyPress += Digit_KeyPress;
            digit.KeyDown += Digit_KeyDown;
            digit.TextChanged += Digit_TextChanged;
        }
        txtEmail.TextChanged += (_, _) => ResetVerification();
        lblCountdown.Visible = true;
        _resendClock.Tick += (_, _) => UpdateControls();
        _resendClock.Start();
        FormClosed += (_, _) => _resendClock.Dispose();
        AcceptButton = btnRegister;
        UpdateControls();
    }

    private static bool IsValidEmail(string value) => EmailAddressValidator.IsValid(value);

    private void ShowError(string message)
    {
        lblStatus.ForeColor = Color.FromArgb(255, 172, 181);
        lblStatus.Text = message;
    }

    private void ResetVerification()
    {
        _verifiedEmail = "";
        _requestedEmail = "";
        foreach (TextBox digit in _digits) digit.Clear();
        lblOtpStatus.Text = "Nhấn Gửi mã để xác minh email.";
        lblStatus.Text = "";
        UpdateControls();
    }

    private void UpdateControls()
    {
        if (IsDisposed) return;
        bool verified = !string.IsNullOrEmpty(_verifiedEmail);
        bool otpRequested = !string.IsNullOrEmpty(_requestedEmail) && !verified;

        lblOtpState.Text = verified
            ? "Đã xác minh"
            : otpRequested ? "Đã gửi mã OTP" : "Chưa gửi mã OTP";
        lblOtpState.ForeColor = verified
            ? Color.FromArgb(92, 232, 180)
            : Color.FromArgb(247, 164, 179);
        btnSendOtp.Text = verified ? "Đã xác minh" : otpRequested ? "Gửi lại mã" : "Gửi mã";
        int remaining = (int)Math.Max(0, (_resendAt - Environment.TickCount64 + 999) / 1000);
        lblCountdown.Text = verified ? "" : remaining > 0 ? $"Gửi lại sau {remaining}s" : "Mã có hiệu lực 5 phút";
        btnSendOtp.Enabled = !_busy && !verified && remaining == 0;
        btnVerifyOtp.Enabled = !_busy && otpRequested &&
            _digits.All(d => d.TextLength == 1 && d.Text.All(char.IsAsciiDigit));
        foreach (TextBox digit in _digits) digit.Enabled = !_busy && otpRequested;
        txtUsername.Enabled = !_busy;
        txtEmail.Enabled = !_busy;
        txtPassword.Enabled = !_busy;
        txtConfirm.Enabled = !_busy;
        btnRegister.Enabled = !_busy;
        AcceptButton = verified ? btnRegister : otpRequested ? btnVerifyOtp : btnSendOtp;
        lnkBack.Enabled = !_busy;
    }

    private async void btnSendOtp_Click(object? sender, EventArgs e)
    {
        if (_busy || !string.IsNullOrEmpty(_verifiedEmail)) return;

        string email = txtEmail.Text.Trim();
        if (!IsValidEmail(email))
        {
            lblOtpStatus.Text = "Email không đúng định dạng.";
            txtEmail.Focus();
            return;
        }
        // Kiẻm tra tên email có nằm trong danh sách gõ nhầm ko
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
                // Chỉ sửa ô nhập, chưa gửi OTP.
                txtEmail.Text = suggestedEmail;
                txtEmail.Focus();
                lblOtpStatus.Text =
                    "Đã sửa email. Vui lòng kiểm tra và bấm Gửi mã lại.";

                return;
            }

            if (choice != DialogResult.No)
            {
                // Cancel hoặc đóng hộp thoại: dừng, không gửi request.
                txtEmail.Focus();
                return;
            }

            // Chọn No: giữ nguyên địa chỉ đã nhập và tiếp tục gửi.
        }
        _busy = true;
        UpdateControls();
        lblOtpStatus.Text = "Đang gửi mã đến email...";
        try
        {
            if (!await client.ConnectAsync()) { lblOtpStatus.Text = "Không kết nối được máy chủ. Vui lòng thử lại."; return; }
            if (IsDisposed) return;

            OtpResult result = await client.RequestRegisterOTPAsync(
                email, OTP.OtpPurpose.Registration);
            if (IsDisposed) return;

            if (!result.Success)
            {
                lblOtpStatus.Text = result.Message;
                return;
            }

            _requestedEmail = email;
            _resendAt = Environment.TickCount64 + 60000;
            foreach (TextBox digit in _digits) digit.Clear();
            // lblOtpStatus.Text = "Đã tạo OTP. Kiểm tra console backend (demo), mã có hạn 5 phút.";
            lblOtpStatus.Text = "Yêu cầu gửi mã đã được tiếp nhận. Vui lòng kiểm tra email và thư rác.";
            _digits[0].Focus();
        }
        catch (Exception ex)
        {
            lblOtpStatus.Text = $"Không gửi được OTP: {ex.Message}";
        }
        finally
        {
            _busy = false;
            if (!IsDisposed) { UpdateControls(); if (_requestedEmail == email) _digits[0].Focus(); }
        }
    }

    private static void Digit_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !(e.KeyChar >= '0' && e.KeyChar <= '9'))
            e.Handled = true;
        if (e.KeyChar == '\r' || e.KeyChar == '\n') e.Handled = true;
    }

    private void Digit_KeyDown(object? sender, KeyEventArgs e)
    {
        if (sender is not TextBox box) return;
        int index = Array.IndexOf(_digits, box);
        if (e.Control && e.KeyCode == Keys.V)
        {
            try
            {
                string pasted = Clipboard.GetText().Trim();
                if (pasted.Length == 6 && pasted.All(char.IsAsciiDigit))
                {
                    _changingOtp = true;
                    for (int i = 0; i < 6; i++)
                        _digits[i].Text = pasted[i].ToString();
                    _changingOtp = false;
                    _digits[5].Focus();
                    UpdateControls();
                    e.SuppressKeyPress = true;
                }
            }
            catch
            {
                _changingOtp = false;
            }
        }
        else if (e.KeyCode == Keys.Back && box.TextLength == 0 && index > 0)
        {
            _digits[index - 1].Focus();
            _digits[index - 1].Clear();
        }
        else if (e.KeyCode == Keys.Enter)
        {
            btnVerifyOtp.PerformClick();
            e.SuppressKeyPress = true;
        }
    }

    private void Digit_TextChanged(object? sender, EventArgs e)
    {
        if (_changingOtp || sender is not TextBox box) return;
        int index = Array.IndexOf(_digits, box);
        if (box.TextLength == 1 && index < 5) _digits[index + 1].Focus();
        UpdateControls();
    }

    private async void btnVerifyOtp_Click(object? sender, EventArgs e)
    {
        if (_busy || string.IsNullOrEmpty(_requestedEmail) ||
            !string.IsNullOrEmpty(_verifiedEmail)) return;
        string otp = string.Concat(_digits.Select(x => x.Text));
        if (otp.Length != 6 || !otp.All(ch => ch >= '0' && ch <= '9'))
        {
            lblOtpStatus.Text = "Vui lòng nhập đủ 6 chữ số.";
            return;
        }
        _busy = true;
        UpdateControls();
        try
        {
            OtpResult result =
                await client.RequestRegisterOTPVerificationAsync(
                    _requestedEmail, otp, OTP.OtpPurpose.Registration);
            if (IsDisposed) return;
            if (!result.Success)
            {
                lblOtpStatus.Text = result.Message;
                return;
            }
            _verifiedEmail = _requestedEmail;
            lblOtpStatus.Text = "Email đã xác minh. Nhập mật khẩu và Đăng ký.";
            lblStatus.Text = "";
        }
        catch (Exception ex)
        {
            lblOtpStatus.Text = $"Không xác minh được: {ex.Message}";
        }
        finally
        {
            _busy = false;
            if (!IsDisposed) UpdateControls();
        }
    }

    private async void btnRegister_Click(object? sender, EventArgs e)
    {
        if (_busy) return;
        string username = txtUsername.Text.Trim();
        string email = txtEmail.Text.Trim();
        string password = txtPassword.Text;
        if (!System.Text.RegularExpressions.Regex.IsMatch(username, "^[a-zA-Z0-9_]{3,20}$")) { ShowError("Tên đăng nhập cần 3–20 chữ cái không dấu, số hoặc dấu _."); txtUsername.Focus(); return; }
        if (!IsValidEmail(email)) { ShowError("Email không hợp lệ."); txtEmail.Focus(); return; }
        if (string.IsNullOrEmpty(_verifiedEmail) ||
            !email.Equals(_verifiedEmail, StringComparison.OrdinalIgnoreCase))
        { ShowError("Vui lòng xác minh Email trước khi đăng ký."); return; }
        if (password.Length < 6) { ShowError("Mật khẩu phải có tối thiểu 6 ký tự."); txtPassword.Focus(); return; }
        if (password != txtConfirm.Text) { ShowError("Hai mật khẩu chưa trùng khớp."); txtConfirm.Focus(); return; }
        _busy = true;
        UpdateControls();
        try
        {
            var result = await client.RegisterAsync(username, email, password);
            if (IsDisposed) return;
            if (!result.Success)
            {
                ResetVerification();
                ShowError(result.Message);
                return;
            }
            VerifiedUsername = username;
            using var success = new ResultForm(true, "Tài khoản của bạn đã được tạo. Hãy đăng nhập để bắt đầu!", "Đăng ký thành công!");
            success.ShowDialog(this);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { ShowError($"Đăng ký thất bại: {ex.Message}"); }
        finally { _busy = false; if (!IsDisposed) UpdateControls(); }
    }

    private void lnkBack_Click(object? sender, LinkLabelLinkClickedEventArgs e) => Close();

    private void lblSubtitle_Click(object sender, EventArgs e)
    {

    }

    private void txtUsername_TextChanged(object sender, EventArgs e)
    {

    }
}
