using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Threading.Tasks;
using PentagonLauncher.Launcher.Networking;
using PentagonLauncher.Shared.Interfaces;
using PentagonLauncher.Shared.Models;
using PentagonLauncher.Shared.Models.Authentication;

namespace PentagonLauncher.Launcher.Forms;

public partial class OtpForm : Form
{
    private readonly LauncherTcpClient client = LauncherTcpClient.Shared;
    private string _email = "";
    private DateTime _expiresAt;
    private DateTime _resendAvailableAt;
    private readonly System.Windows.Forms.Timer _clock = new() { Interval = 1000 };
    private TextBox[] _otpBoxes = Array.Empty<TextBox>();
    private bool _updatingBoxes;
    private bool _busy;

    // Constructor khÃ´ng tham sá»‘ Ä‘á»ƒ Visual Studio Designer má»Ÿ form bÃ¬nh thÆ°á»ng.
    public OtpForm()
    {
        InitializeComponent();
        _otpBoxes = [txtOtp1, txtOtp2, txtOtp3, txtOtp4, txtOtp5, txtOtp6];
        foreach (var box in _otpBoxes)
        {
            box.TextAlign = HorizontalAlignment.Center;
            box.KeyPress += OtpBox_KeyPress;
            box.KeyDown += OtpBox_KeyDown;
            box.TextChanged += OtpBox_TextChanged;
        }
        _clock.Tick += Clock_Tick;
        FormClosed += (_, _) => _clock.Dispose();
        AcceptButton = btnVerify;
    }

    public OtpForm(string email) : this()
    {
        _email = email;
        lblEmail.Text = email;
        RestartCountdown();
        _otpBoxes[0].Focus();
        _clock.Start();
    }

    private void RestartCountdown()
    {
        _expiresAt = DateTime.UtcNow.AddMinutes(5);
        _resendAvailableAt = DateTime.UtcNow.AddSeconds(60);
        Clock_Tick(this, EventArgs.Empty);
    }

    private void Clock_Tick(object? sender, EventArgs e)
    {
        TimeSpan remain = _expiresAt - DateTime.UtcNow;
        if (remain < TimeSpan.Zero) remain = TimeSpan.Zero;
        lblCountdown.Text = $"â± CÃ²n láº¡i: {remain.Minutes:00}:{remain.Seconds:00}";
        btnVerify.Enabled = !_busy && remain > TimeSpan.Zero;

        int resendSeconds = Math.Max(0, (int)Math.Ceiling((_resendAvailableAt - DateTime.UtcNow).TotalSeconds));
        btnResend.Enabled = !_busy && resendSeconds == 0;
        btnResend.Text = resendSeconds > 0 ? $"Gá»­i láº¡i mÃ£ (sau {resendSeconds}s)" : "Gá»­i láº¡i mÃ£";
        if (remain == TimeSpan.Zero)
            lblStatus.Text = "MÃ£ Ä‘Ã£ háº¿t háº¡n. HÃ£y báº¥m Gá»­i láº¡i mÃ£.";
    }

    private static void OtpBox_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
    }

    private void OtpBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (sender is not TextBox box) return;
        int pos = Array.IndexOf(_otpBoxes, box);
        if (e.KeyCode == Keys.Back && box.Text.Length == 0 && pos > 0)
        {
            _otpBoxes[pos - 1].Focus();
            _otpBoxes[pos - 1].Clear();
        }
        else if (e.Control && e.KeyCode == Keys.V)
        {
            // Há»— trá»£ dÃ¡n OTP báº±ng Ctrl+V; pháº§n Clipboard chá»‰ cháº¡y trong á»©ng dá»¥ng Windows.
            try
            {
                string content = Clipboard.GetText().Trim();
                if (content.Length == 6 && content.All(char.IsDigit))
                {
                    _updatingBoxes = true;
                    for (int i = 0; i < 6; i++) _otpBoxes[i].Text = content[i].ToString();
                    _updatingBoxes = false;
                    _otpBoxes[5].Focus();
                    e.SuppressKeyPress = true;
                }
            }
            catch { _updatingBoxes = false; }
        }
    }

    private void OtpBox_TextChanged(object? sender, EventArgs e)
    {
        if (_updatingBoxes || sender is not TextBox box) return;
        int pos = Array.IndexOf(_otpBoxes, box);
        if (box.Text.Length > 0 && pos < _otpBoxes.Length - 1)
            _otpBoxes[pos + 1].Focus();
    }

    private async void btnVerify_Click(object? sender, EventArgs e)
    {
        if (_busy) return;
        string code = string.Concat(_otpBoxes.Select(x => x.Text));
        if (code.Length != 6 || !code.All(char.IsDigit))
        {
            lblStatus.Text = "Vui lÃ²ng nháº­p Ä‘á»§ 6 chá»¯ sá»‘.";
            return;
        }
        _busy = true;
        btnVerify.Enabled = false;
        try
        {
            OtpResult verify = await client.RequestResetPassOTPVerifyAsync(_email, code, OTP.OtpPurpose.PasswordReset);

            if (IsDisposed || Disposing) return;
            if (!verify.Success) { lblStatus.Text = verify.Message; return; }
            _clock.Stop();
            using var reset = new ResetPasswordForm(_email);
            Hide();
            if (reset.ShowDialog(this) == DialogResult.OK)
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            // OTP Ä‘Ã£ xÃ¡c minh chá»‰ dÃ¹ng má»™t láº§n: náº¿u Ä‘Ã³ng form Ä‘áº·t láº¡i,
            // ngÆ°á»i dÃ¹ng pháº£i khá»Ÿi táº¡o láº¡i yÃªu cáº§u Ä‘á»ƒ láº¥y OTP khÃ¡c.
            DialogResult = DialogResult.Cancel;
            Close();
        }
        catch (Exception ex) { lblStatus.Text = $"XÃ¡c thá»±c tháº¥t báº¡i: {ex.Message}"; }
        finally { _busy = false; if (!IsDisposed) Clock_Tick(this, EventArgs.Empty); }
    }

    private async void btnResend_Click(object? sender, EventArgs e)
    {
        if (_busy) return;
        _busy = true;
        btnResend.Enabled = false;
        try
        {
            var result = await client.RequestPasswordResetAsync(_email);
            if (IsDisposed || Disposing) return;
            if (!result.Success) { lblStatus.Text = result.Message; return; }
            foreach (var box in _otpBoxes) box.Clear();
            _otpBoxes[0].Focus();
            //lblStatus.Text = "ÄÃ£ gá»­i láº¡i mÃ£. Kiá»ƒm tra console backend trong báº£n demo.";
            lblStatus.Text = "Yêu cầu gửi lại mã đã được tiếp nhận. Vui lòng kiểm tra email và thư rác.";
            RestartCountdown();
        }
        catch (Exception ex) { lblStatus.Text = $"KhÃ´ng gá»­i láº¡i Ä‘Æ°á»£c mÃ£: {ex.Message}"; }
        finally { _busy = false; if (!IsDisposed) Clock_Tick(this, EventArgs.Empty); }
    }
}
