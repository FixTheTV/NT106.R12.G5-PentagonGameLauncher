using System;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Windows.Forms;
using PentagonLauncher.Launcher.Networking;
using PentagonLauncher.Shared.Interfaces;
using PentagonLauncher.Shared.Models.Authentication;

namespace PentagonLauncher.Launcher.Forms;

/// <summary>
/// Form Ä‘Äƒng kÃ½: nháº­p vÃ  xÃ¡c minh OTP trá»±c tiáº¿p bÃªn dÆ°á»›i Email.
/// UI cáº­p nháº­t tráº¡ng thÃ¡i theo káº¿t quáº£ pháº£n há»“i tá»« server.
/// </summary>
public partial class RegisterForm : Form
{
    private readonly LauncherTcpClient client = LauncherTcpClient.Shared;
    private readonly TextBox[] _digits;
    private string _requestedEmail = "";
    private string _verifiedEmail = "";
    private bool _changingOtp;

    private bool _busy;

    public string VerifiedUsername { get; private set; } = "";

    public RegisterForm()
    {
        InitializeComponent();
        _digits = new[] { txtOtp1, txtOtp2, txtOtp3, txtOtp4, txtOtp5, txtOtp6 };
        foreach (TextBox digit in _digits)
        {
            digit.KeyPress += Digit_KeyPress;
            digit.KeyDown += Digit_KeyDown;
            digit.TextChanged += Digit_TextChanged;
        }
        txtEmail.TextChanged += (_, _) => ResetVerification();
        lblCountdown.Visible = false; // Countdown UI is no longer used.
        AcceptButton = btnRegister;
        UpdateControls();
    }

    private static bool IsValidEmail(string value) =>
        MailAddress.TryCreate(value, out var parsed) && parsed.Address == value;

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
        lblOtpStatus.Text = "Nháº¥n Gá»­i mÃ£ Ä‘á»ƒ xÃ¡c minh email.";
        lblStatus.Text = "";
        UpdateControls();
    }

    private void UpdateControls()
    {
        if (IsDisposed) return;
        bool verified = !string.IsNullOrEmpty(_verifiedEmail);
        bool otpRequested = !string.IsNullOrEmpty(_requestedEmail) && !verified;

        lblOtpState.Text = verified
            ? "ÄÃ£ xÃ¡c minh"
            : otpRequested ? "ÄÃ£ gá»­i mÃ£ OTP" : "ChÆ°a gá»­i mÃ£ OTP";
        lblOtpState.ForeColor = verified
            ? Color.FromArgb(92, 232, 180)
            : Color.FromArgb(247, 164, 179);
        btnSendOtp.Text = verified ? "ÄÃ£ xÃ¡c minh" : otpRequested ? "Gá»­i láº¡i mÃ£" : "Gá»­i mÃ£";
        btnSendOtp.Enabled = !_busy && !verified;
        btnVerifyOtp.Enabled = !_busy && otpRequested &&
            _digits.All(d => d.TextLength == 1 && d.Text.All(char.IsAsciiDigit));
        foreach (TextBox digit in _digits) digit.Enabled = !_busy && otpRequested;
        txtUsername.Enabled = !_busy;
        txtEmail.Enabled = !_busy;
        txtPassword.Enabled = !_busy;
        txtConfirm.Enabled = !_busy;
        btnRegister.Enabled = !_busy;
        lnkBack.Enabled = !_busy;
    }

    private async void btnSendOtp_Click(object? sender, EventArgs e)
    {
        if (_busy || !string.IsNullOrEmpty(_verifiedEmail)) return;

        string email = txtEmail.Text.Trim();
        if (!IsValidEmail(email))
        {
            lblOtpStatus.Text = "Email khÃ´ng Ä‘Ãºng Ä‘á»‹nh dáº¡ng.";
            txtEmail.Focus();
            return;
        }

        _busy = true;
        UpdateControls();
        try
        {
            await client.ConnectAsync();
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
            foreach (TextBox digit in _digits) digit.Clear();
            // lblOtpStatus.Text = "ÄÃ£ táº¡o OTP. Kiá»ƒm tra console backend (demo), mÃ£ cÃ³ háº¡n 5 phÃºt.";
            lblOtpStatus.Text = "Yêu cầu gửi mã đã được tiếp nhận. Vui lòng kiểm tra email và thư rác.";
            _digits[0].Focus();
        }
        catch (Exception ex)
        {
            lblOtpStatus.Text = $"KhÃ´ng gá»­i Ä‘Æ°á»£c OTP: {ex.Message}";
        }
        finally
        {
            _busy = false;
            if (!IsDisposed) UpdateControls();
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
            lblOtpStatus.Text = "Vui lÃ²ng nháº­p Ä‘á»§ 6 chá»¯ sá»‘.";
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
            lblOtpStatus.Text = "Email Ä‘Ã£ xÃ¡c minh. Nháº­p máº­t kháº©u vÃ  ÄÄƒng kÃ½.";
            lblStatus.Text = "";
        }
        catch (Exception ex)
        {
            lblOtpStatus.Text = $"KhÃ´ng xÃ¡c minh Ä‘Æ°á»£c: {ex.Message}";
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
        if (username.Length is < 3 or > 20) { ShowError("Username pháº£i cÃ³ 3â€“20 kÃ½ tá»±."); txtUsername.Focus(); return; }
        if (!IsValidEmail(email)) { ShowError("Email khÃ´ng há»£p lá»‡."); txtEmail.Focus(); return; }
        if (string.IsNullOrEmpty(_verifiedEmail) ||
            !email.Equals(_verifiedEmail, StringComparison.OrdinalIgnoreCase))
        { ShowError("Vui lÃ²ng xÃ¡c minh Email trÆ°á»›c khi Ä‘Äƒng kÃ½."); return; }
        if (password.Length < 6) { ShowError("Máº­t kháº©u pháº£i cÃ³ tá»‘i thiá»ƒu 6 kÃ½ tá»±."); txtPassword.Focus(); return; }
        if (password != txtConfirm.Text) { ShowError("Hai máº­t kháº©u chÆ°a trÃ¹ng khá»›p."); txtConfirm.Focus(); return; }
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
            using var success = new ResultForm(true, "TÃ i khoáº£n cá»§a báº¡n Ä‘Ã£ Ä‘Æ°á»£c táº¡o. HÃ£y Ä‘Äƒng nháº­p Ä‘á»ƒ báº¯t Ä‘áº§u!", "ÄÄƒng kÃ½ thÃ nh cÃ´ng!");
            success.ShowDialog(this);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { ShowError($"ÄÄƒng kÃ½ tháº¥t báº¡i: {ex.Message}"); }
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
