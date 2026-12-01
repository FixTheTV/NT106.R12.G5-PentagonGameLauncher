#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using PentagonLauncher.Launcher.Controls;

namespace PentagonLauncher.Launcher.Forms;

public partial class RegisterForm
{
    private System.ComponentModel.IContainer components = null;
    private PentagonLauncher.Launcher.Controls.CaroLogo logoBrand;
    private Label brandName;
    private Label brandSub;
    private PentagonLauncher.Launcher.Controls.GlassPanel cardMain;
    private Label lblStep;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblUsername;
    private PentagonLauncher.Launcher.Controls.GlassPanel boxUsername;
    private Label icoUsername;
    private TextBox txtUsername;
    private Label lblEmail;
    private PentagonLauncher.Launcher.Controls.GlassPanel boxEmail;
    private Label icoEmail;
    private TextBox txtEmail;
    private PentagonLauncher.Launcher.Controls.GlassPanel otpPanel;
    private Label lblOtpTitle;
    private Label lblOtpState;
    private TextBox txtOtp1;
    private TextBox txtOtp2;
    private TextBox txtOtp3;
    private TextBox txtOtp4;
    private TextBox txtOtp5;
    private TextBox txtOtp6;
    private PentagonLauncher.Launcher.Controls.NeonButton btnSendOtp;
    private PentagonLauncher.Launcher.Controls.NeonButton btnVerifyOtp;
    private Label lblCountdown;
    private Label lblOtpStatus;
    private Label lblPassword;
    private PentagonLauncher.Launcher.Controls.GlassPanel boxPassword;
    private Label icoPassword;
    private TextBox txtPassword;
    private Label lblConfirm;
    private PentagonLauncher.Launcher.Controls.GlassPanel boxConfirm;
    private Label icoConfirm;
    private TextBox txtConfirm;
    private PentagonLauncher.Launcher.Controls.NeonButton btnRegister;
    private LinkLabel lnkBack;
    private Label lblStatus;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.logoBrand = new PentagonLauncher.Launcher.Controls.CaroLogo();
        this.brandName = new Label();
        this.brandSub = new Label();
        this.cardMain = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.lblStep = new Label();
        this.lblTitle = new Label();
        this.lblSubtitle = new Label();
        this.lblUsername = new Label();
        this.boxUsername = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.icoUsername = new Label();
        this.txtUsername = new TextBox();
        this.lblEmail = new Label();
        this.boxEmail = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.icoEmail = new Label();
        this.txtEmail = new TextBox();
        this.otpPanel = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.lblOtpTitle = new Label();
        this.lblOtpState = new Label();
        this.txtOtp1 = new TextBox();
        this.txtOtp2 = new TextBox();
        this.txtOtp3 = new TextBox();
        this.txtOtp4 = new TextBox();
        this.txtOtp5 = new TextBox();
        this.txtOtp6 = new TextBox();
        this.btnSendOtp = new PentagonLauncher.Launcher.Controls.NeonButton();
        this.btnVerifyOtp = new PentagonLauncher.Launcher.Controls.NeonButton();
        this.lblCountdown = new Label();
        this.lblOtpStatus = new Label();
        this.lblPassword = new Label();
        this.boxPassword = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.icoPassword = new Label();
        this.txtPassword = new TextBox();
        this.lblConfirm = new Label();
        this.boxConfirm = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.icoConfirm = new Label();
        this.txtConfirm = new TextBox();
        this.btnRegister = new PentagonLauncher.Launcher.Controls.NeonButton();
        this.lnkBack = new LinkLabel();
        this.lblStatus = new Label();
        this.cardMain.SuspendLayout();
        this.boxUsername.SuspendLayout();
        this.boxEmail.SuspendLayout();
        this.otpPanel.SuspendLayout();
        this.boxPassword.SuspendLayout();
        this.boxConfirm.SuspendLayout();
        this.SuspendLayout();
        //
        // logoBrand
        //
        this.logoBrand.BackColor = Color.Transparent;
        this.logoBrand.GridColor = Color.FromArgb(103, 109, 206);
        this.logoBrand.Location = new Point(198, 18);
        this.logoBrand.Margin = new Padding(4, 4, 4, 4);
        this.logoBrand.MinimumSize = new Size(35, 35);
        this.logoBrand.Name = "logoBrand";
        this.logoBrand.OColor = Color.FromArgb(245, 128, 222);
        this.logoBrand.Size = new Size(70, 70);
        this.logoBrand.TabIndex = 0;
        this.logoBrand.XColor = Color.FromArgb(50, 214, 255);
        //
        // brandName
        //
        this.brandName.BackColor = Color.Transparent;
        this.brandName.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        this.brandName.ForeColor = Color.FromArgb(246, 244, 255);
        this.brandName.Location = new Point(289, 20);
        this.brandName.Margin = new Padding(4, 0, 4, 0);
        this.brandName.Name = "brandName";
        this.brandName.Size = new Size(460, 40);
        this.brandName.TabIndex = 1;
        this.brandName.Text = "Caro Online";
        this.brandName.TextAlign = ContentAlignment.MiddleLeft;
        //
        // brandSub
        //
        this.brandSub.BackColor = Color.Transparent;
        this.brandSub.Font = new Font("Segoe UI", 9.5F);
        this.brandSub.ForeColor = Color.FromArgb(170, 168, 205);
        this.brandSub.Location = new Point(290, 61);
        this.brandSub.Margin = new Padding(4, 0, 4, 0);
        this.brandSub.Name = "brandSub";
        this.brandSub.Size = new Size(485, 28);
        this.brandSub.TabIndex = 2;
        this.brandSub.Text = "Chơi Caro trực tuyến cùng bạn bè";
        this.brandSub.TextAlign = ContentAlignment.MiddleLeft;
        //
        // cardMain
        //
        this.cardMain.BackColor = Color.FromArgb(27, 27, 66);
        this.cardMain.BorderColor = Color.FromArgb(103, 83, 175);
        this.cardMain.Controls.Add(this.lblStep);
        this.cardMain.Controls.Add(this.lblTitle);
        this.cardMain.Controls.Add(this.lblSubtitle);
        this.cardMain.Controls.Add(this.lblUsername);
        this.cardMain.Controls.Add(this.boxUsername);
        this.cardMain.Controls.Add(this.lblEmail);
        this.cardMain.Controls.Add(this.boxEmail);
        this.cardMain.Controls.Add(this.otpPanel);
        this.cardMain.Controls.Add(this.lblPassword);
        this.cardMain.Controls.Add(this.boxPassword);
        this.cardMain.Controls.Add(this.lblConfirm);
        this.cardMain.Controls.Add(this.boxConfirm);
        this.cardMain.Controls.Add(this.btnRegister);
        this.cardMain.Controls.Add(this.lnkBack);
        this.cardMain.Controls.Add(this.lblStatus);
        this.cardMain.CornerRadius = 20;
        this.cardMain.GradientColor = Color.FromArgb(25, 25, 59);
        this.cardMain.Location = new Point(162, 102);
        this.cardMain.Margin = new Padding(4, 4, 4, 4);
        this.cardMain.Name = "cardMain";
        this.cardMain.Padding = new Padding(1);
        this.cardMain.Size = new Size(625, 821);
        this.cardMain.TabIndex = 3;
        //
        // lblStep
        //
        this.lblStep.BackColor = Color.Transparent;
        this.lblStep.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.lblStep.ForeColor = Color.FromArgb(64, 217, 255);
        this.lblStep.Location = new Point(42, 16);
        this.lblStep.Margin = new Padding(4, 0, 4, 0);
        this.lblStep.Name = "lblStep";
        this.lblStep.Size = new Size(540, 24);
        this.lblStep.TabIndex = 0;
        this.lblStep.Text = "02 / TẠO TÀI KHOẢN";
        this.lblStep.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblTitle
        //
        this.lblTitle.BackColor = Color.Transparent;
        this.lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        this.lblTitle.ForeColor = Color.FromArgb(246, 244, 255);
        this.lblTitle.Location = new Point(42, 45);
        this.lblTitle.Margin = new Padding(4, 0, 4, 0);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(540, 49);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Đăng ký tài khoản";
        this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblSubtitle
        //
        this.lblSubtitle.BackColor = Color.Transparent;
        this.lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        this.lblSubtitle.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblSubtitle.Location = new Point(44, 95);
        this.lblSubtitle.Margin = new Padding(4, 0, 4, 0);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new Size(538, 28);
        this.lblSubtitle.TabIndex = 2;
        this.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        this.lblSubtitle.Click += lblSubtitle_Click;
        //
        // lblUsername
        //
        this.lblUsername.BackColor = Color.Transparent;
        this.lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.lblUsername.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblUsername.Location = new Point(44, 130);
        this.lblUsername.Margin = new Padding(4, 0, 4, 0);
        this.lblUsername.Name = "lblUsername";
        this.lblUsername.Size = new Size(538, 22);
        this.lblUsername.TabIndex = 3;
        this.lblUsername.Text = "USERNAME  (3–20 KÝ TỰ)";
        this.lblUsername.TextAlign = ContentAlignment.MiddleLeft;
        //
        // boxUsername
        //
        this.boxUsername.BackColor = Color.FromArgb(21, 22, 50);
        this.boxUsername.BorderColor = Color.FromArgb(79, 86, 139);
        this.boxUsername.Controls.Add(this.icoUsername);
        this.boxUsername.Controls.Add(this.txtUsername);
        this.boxUsername.CornerRadius = 9;
        this.boxUsername.GradientColor = Color.FromArgb(21, 22, 50);
        this.boxUsername.Location = new Point(44, 156);
        this.boxUsername.Margin = new Padding(4, 4, 4, 4);
        this.boxUsername.Name = "boxUsername";
        this.boxUsername.Padding = new Padding(1);
        this.boxUsername.Size = new Size(538, 49);
        this.boxUsername.TabIndex = 4;
        //
        // icoUsername
        //
        this.icoUsername.BackColor = Color.Transparent;
        this.icoUsername.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.icoUsername.ForeColor = Color.FromArgb(64, 217, 255);
        this.icoUsername.Location = new Point(12, 8);
        this.icoUsername.Margin = new Padding(4, 0, 4, 0);
        this.icoUsername.Name = "icoUsername";
        this.icoUsername.Size = new Size(34, 34);
        this.icoUsername.TabIndex = 0;
        this.icoUsername.Text = "@";
        this.icoUsername.TextAlign = ContentAlignment.MiddleCenter;
        //
        // txtUsername
        //
        this.txtUsername.BackColor = Color.FromArgb(21, 22, 50);
        this.txtUsername.BorderStyle = BorderStyle.None;
        this.txtUsername.Font = new Font("Segoe UI", 10.5F);
        this.txtUsername.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtUsername.Location = new Point(58, 11);
        this.txtUsername.Margin = new Padding(4, 4, 4, 4);
        this.txtUsername.MaxLength = 20;
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.PlaceholderText = "Ví dụ: admin123";
        this.txtUsername.Size = new Size(458, 24);
        this.txtUsername.TabIndex = 0;
        this.txtUsername.TextChanged += txtUsername_TextChanged;
        //
        // lblEmail
        //
        this.lblEmail.BackColor = Color.Transparent;
        this.lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.lblEmail.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblEmail.Location = new Point(44, 214);
        this.lblEmail.Margin = new Padding(4, 0, 4, 0);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new Size(538, 22);
        this.lblEmail.TabIndex = 5;
        this.lblEmail.Text = "EMAIL";
        this.lblEmail.TextAlign = ContentAlignment.MiddleLeft;
        //
        // boxEmail
        //
        this.boxEmail.BackColor = Color.FromArgb(21, 22, 50);
        this.boxEmail.BorderColor = Color.FromArgb(79, 86, 139);
        this.boxEmail.Controls.Add(this.icoEmail);
        this.boxEmail.Controls.Add(this.txtEmail);
        this.boxEmail.CornerRadius = 9;
        this.boxEmail.GradientColor = Color.FromArgb(21, 22, 50);
        this.boxEmail.Location = new Point(44, 240);
        this.boxEmail.Margin = new Padding(4, 4, 4, 4);
        this.boxEmail.Name = "boxEmail";
        this.boxEmail.Padding = new Padding(1);
        this.boxEmail.Size = new Size(538, 49);
        this.boxEmail.TabIndex = 6;
        //
        // icoEmail
        //
        this.icoEmail.BackColor = Color.Transparent;
        this.icoEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.icoEmail.ForeColor = Color.FromArgb(64, 217, 255);
        this.icoEmail.Location = new Point(12, 8);
        this.icoEmail.Margin = new Padding(4, 0, 4, 0);
        this.icoEmail.Name = "icoEmail";
        this.icoEmail.Size = new Size(34, 34);
        this.icoEmail.TabIndex = 0;
        this.icoEmail.Text = "@";
        this.icoEmail.TextAlign = ContentAlignment.MiddleCenter;
        //
        // txtEmail
        //
        this.txtEmail.BackColor = Color.FromArgb(21, 22, 50);
        this.txtEmail.BorderStyle = BorderStyle.None;
        this.txtEmail.Font = new Font("Segoe UI", 10.5F);
        this.txtEmail.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtEmail.Location = new Point(58, 11);
        this.txtEmail.Margin = new Padding(4, 4, 4, 4);
        this.txtEmail.MaxLength = 254;
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.PlaceholderText = "email@example.com";
        this.txtEmail.Size = new Size(458, 24);
        this.txtEmail.TabIndex = 1;
        //
        // otpPanel
        //
        this.otpPanel.BackColor = Color.FromArgb(29, 26, 69);
        this.otpPanel.BorderColor = Color.FromArgb(134, 96, 221);
        this.otpPanel.Controls.Add(this.lblOtpTitle);
        this.otpPanel.Controls.Add(this.lblOtpState);
        this.otpPanel.Controls.Add(this.txtOtp1);
        this.otpPanel.Controls.Add(this.txtOtp2);
        this.otpPanel.Controls.Add(this.txtOtp3);
        this.otpPanel.Controls.Add(this.txtOtp4);
        this.otpPanel.Controls.Add(this.txtOtp5);
        this.otpPanel.Controls.Add(this.txtOtp6);
        this.otpPanel.Controls.Add(this.btnSendOtp);
        this.otpPanel.Controls.Add(this.btnVerifyOtp);
        this.otpPanel.Controls.Add(this.lblCountdown);
        this.otpPanel.Controls.Add(this.lblOtpStatus);
        this.otpPanel.CornerRadius = 10;
        this.otpPanel.GradientColor = Color.FromArgb(31, 28, 75);
        this.otpPanel.Location = new Point(44, 302);
        this.otpPanel.Margin = new Padding(4, 4, 4, 4);
        this.otpPanel.Name = "otpPanel";
        this.otpPanel.Padding = new Padding(1);
        this.otpPanel.Size = new Size(538, 164);
        this.otpPanel.TabIndex = 7;
        //
        // lblOtpTitle
        //
        this.lblOtpTitle.BackColor = Color.Transparent;
        this.lblOtpTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.lblOtpTitle.ForeColor = Color.FromArgb(201, 199, 231);
        this.lblOtpTitle.Location = new Point(16, 9);
        this.lblOtpTitle.Margin = new Padding(4, 0, 4, 0);
        this.lblOtpTitle.Name = "lblOtpTitle";
        this.lblOtpTitle.Size = new Size(250, 26);
        this.lblOtpTitle.TabIndex = 0;
        this.lblOtpTitle.Text = "XÁC MINH EMAIL";
        this.lblOtpTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblOtpState
        //
        this.lblOtpState.BackColor = Color.Transparent;
        this.lblOtpState.Font = new Font("Segoe UI", 8.7F, FontStyle.Bold);
        this.lblOtpState.ForeColor = Color.FromArgb(247, 164, 179);
        this.lblOtpState.Location = new Point(302, 9);
        this.lblOtpState.Margin = new Padding(4, 0, 4, 0);
        this.lblOtpState.Name = "lblOtpState";
        this.lblOtpState.Size = new Size(214, 26);
        this.lblOtpState.TabIndex = 1;
        this.lblOtpState.Text = "Chưa xác minh";
        this.lblOtpState.TextAlign = ContentAlignment.MiddleRight;
        //
        // txtOtp1
        //
        this.txtOtp1.BackColor = Color.FromArgb(21, 22, 50);
        this.txtOtp1.BorderStyle = BorderStyle.FixedSingle;
        this.txtOtp1.Enabled = false;
        this.txtOtp1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        this.txtOtp1.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtOtp1.Location = new Point(16, 49);
        this.txtOtp1.Margin = new Padding(4, 4, 4, 4);
        this.txtOtp1.MaxLength = 1;
        this.txtOtp1.Name = "txtOtp1";
        this.txtOtp1.Size = new Size(42, 36);
        this.txtOtp1.TabIndex = 3;
        this.txtOtp1.TextAlign = HorizontalAlignment.Center;
        //
        // txtOtp2
        //
        this.txtOtp2.BackColor = Color.FromArgb(21, 22, 50);
        this.txtOtp2.BorderStyle = BorderStyle.FixedSingle;
        this.txtOtp2.Enabled = false;
        this.txtOtp2.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        this.txtOtp2.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtOtp2.Location = new Point(65, 49);
        this.txtOtp2.Margin = new Padding(4, 4, 4, 4);
        this.txtOtp2.MaxLength = 1;
        this.txtOtp2.Name = "txtOtp2";
        this.txtOtp2.Size = new Size(42, 36);
        this.txtOtp2.TabIndex = 4;
        this.txtOtp2.TextAlign = HorizontalAlignment.Center;
        //
        // txtOtp3
        //
        this.txtOtp3.BackColor = Color.FromArgb(21, 22, 50);
        this.txtOtp3.BorderStyle = BorderStyle.FixedSingle;
        this.txtOtp3.Enabled = false;
        this.txtOtp3.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        this.txtOtp3.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtOtp3.Location = new Point(114, 49);
        this.txtOtp3.Margin = new Padding(4, 4, 4, 4);
        this.txtOtp3.MaxLength = 1;
        this.txtOtp3.Name = "txtOtp3";
        this.txtOtp3.Size = new Size(42, 36);
        this.txtOtp3.TabIndex = 5;
        this.txtOtp3.TextAlign = HorizontalAlignment.Center;
        //
        // txtOtp4
        //
        this.txtOtp4.BackColor = Color.FromArgb(21, 22, 50);
        this.txtOtp4.BorderStyle = BorderStyle.FixedSingle;
        this.txtOtp4.Enabled = false;
        this.txtOtp4.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        this.txtOtp4.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtOtp4.Location = new Point(162, 49);
        this.txtOtp4.Margin = new Padding(4, 4, 4, 4);
        this.txtOtp4.MaxLength = 1;
        this.txtOtp4.Name = "txtOtp4";
        this.txtOtp4.Size = new Size(42, 36);
        this.txtOtp4.TabIndex = 6;
        this.txtOtp4.TextAlign = HorizontalAlignment.Center;
        //
        // txtOtp5
        //
        this.txtOtp5.BackColor = Color.FromArgb(21, 22, 50);
        this.txtOtp5.BorderStyle = BorderStyle.FixedSingle;
        this.txtOtp5.Enabled = false;
        this.txtOtp5.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        this.txtOtp5.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtOtp5.Location = new Point(211, 49);
        this.txtOtp5.Margin = new Padding(4, 4, 4, 4);
        this.txtOtp5.MaxLength = 1;
        this.txtOtp5.Name = "txtOtp5";
        this.txtOtp5.Size = new Size(42, 36);
        this.txtOtp5.TabIndex = 7;
        this.txtOtp5.TextAlign = HorizontalAlignment.Center;
        //
        // txtOtp6
        //
        this.txtOtp6.BackColor = Color.FromArgb(21, 22, 50);
        this.txtOtp6.BorderStyle = BorderStyle.FixedSingle;
        this.txtOtp6.Enabled = false;
        this.txtOtp6.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        this.txtOtp6.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtOtp6.Location = new Point(260, 49);
        this.txtOtp6.Margin = new Padding(4, 4, 4, 4);
        this.txtOtp6.MaxLength = 1;
        this.txtOtp6.Name = "txtOtp6";
        this.txtOtp6.Size = new Size(42, 36);
        this.txtOtp6.TabIndex = 8;
        this.txtOtp6.TextAlign = HorizontalAlignment.Center;
        //
        // btnSendOtp
        //
        this.btnSendOtp.BackColor = Color.FromArgb(42, 163, 230);
        this.btnSendOtp.BorderColor = Color.FromArgb(128, 139, 245);
        this.btnSendOtp.CornerRadius = 8;
        this.btnSendOtp.FlatStyle = FlatStyle.Flat;
        this.btnSendOtp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.btnSendOtp.ForeColor = Color.FromArgb(246, 244, 255);
        this.btnSendOtp.GradientColor = Color.FromArgb(96, 77, 224);
        this.btnSendOtp.Location = new Point(319, 46);
        this.btnSendOtp.Margin = new Padding(4, 4, 4, 4);
        this.btnSendOtp.Name = "btnSendOtp";
        this.btnSendOtp.Size = new Size(199, 44);
        this.btnSendOtp.TabIndex = 2;
        this.btnSendOtp.Text = "Gửi mã";
        this.btnSendOtp.UseVisualStyleBackColor = false;
        this.btnSendOtp.Click += btnSendOtp_Click;
        //
        // btnVerifyOtp
        //
        this.btnVerifyOtp.BackColor = Color.FromArgb(89, 59, 192);
        this.btnVerifyOtp.BorderColor = Color.FromArgb(140, 106, 236);
        this.btnVerifyOtp.CornerRadius = 8;
        this.btnVerifyOtp.Enabled = false;
        this.btnVerifyOtp.FlatStyle = FlatStyle.Flat;
        this.btnVerifyOtp.Font = new Font("Segoe UI", 8.7F, FontStyle.Bold);
        this.btnVerifyOtp.ForeColor = Color.FromArgb(246, 244, 255);
        this.btnVerifyOtp.GradientColor = Color.FromArgb(129, 70, 220);
        this.btnVerifyOtp.Location = new Point(319, 96);
        this.btnVerifyOtp.Margin = new Padding(4, 4, 4, 4);
        this.btnVerifyOtp.Name = "btnVerifyOtp";
        this.btnVerifyOtp.Size = new Size(199, 39);
        this.btnVerifyOtp.TabIndex = 9;
        this.btnVerifyOtp.Text = "Xác minh mã";
        this.btnVerifyOtp.UseVisualStyleBackColor = false;
        this.btnVerifyOtp.Click += btnVerifyOtp_Click;
        //
        // lblCountdown
        //
        this.lblCountdown.BackColor = Color.Transparent;
        this.lblCountdown.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.lblCountdown.ForeColor = Color.FromArgb(64, 217, 255);
        this.lblCountdown.Location = new Point(16, 102);
        this.lblCountdown.Margin = new Padding(4, 0, 4, 0);
        this.lblCountdown.Name = "lblCountdown";
        this.lblCountdown.Size = new Size(295, 29);
        this.lblCountdown.TabIndex = 10;
        this.lblCountdown.Text = "Mã có hiệu lực: 05:00";
        this.lblCountdown.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblOtpStatus
        //
        this.lblOtpStatus.BackColor = Color.Transparent;
        this.lblOtpStatus.Font = new Font("Segoe UI", 8.3F);
        this.lblOtpStatus.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblOtpStatus.Location = new Point(18, 139);
        this.lblOtpStatus.Margin = new Padding(4, 0, 4, 0);
        this.lblOtpStatus.Name = "lblOtpStatus";
        this.lblOtpStatus.Size = new Size(500, 21);
        this.lblOtpStatus.TabIndex = 11;
        this.lblOtpStatus.Text = "Nhấn Gửi mã để bắt đầu xác minh.";
        this.lblOtpStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblPassword
        //
        this.lblPassword.BackColor = Color.Transparent;
        this.lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.lblPassword.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblPassword.Location = new Point(44, 476);
        this.lblPassword.Margin = new Padding(4, 0, 4, 0);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new Size(538, 22);
        this.lblPassword.TabIndex = 8;
        this.lblPassword.Text = "MẬT KHẨU  (TỐI THIỂU 6 KÝ TỰ)";
        this.lblPassword.TextAlign = ContentAlignment.MiddleLeft;
        //
        // boxPassword
        //
        this.boxPassword.BackColor = Color.FromArgb(21, 22, 50);
        this.boxPassword.BorderColor = Color.FromArgb(79, 86, 139);
        this.boxPassword.Controls.Add(this.icoPassword);
        this.boxPassword.Controls.Add(this.txtPassword);
        this.boxPassword.CornerRadius = 9;
        this.boxPassword.GradientColor = Color.FromArgb(21, 22, 50);
        this.boxPassword.Location = new Point(44, 501);
        this.boxPassword.Margin = new Padding(4, 4, 4, 4);
        this.boxPassword.Name = "boxPassword";
        this.boxPassword.Padding = new Padding(1);
        this.boxPassword.Size = new Size(538, 49);
        this.boxPassword.TabIndex = 9;
        //
        // icoPassword
        //
        this.icoPassword.BackColor = Color.Transparent;
        this.icoPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.icoPassword.ForeColor = Color.FromArgb(64, 217, 255);
        this.icoPassword.Location = new Point(12, 8);
        this.icoPassword.Margin = new Padding(4, 0, 4, 0);
        this.icoPassword.Name = "icoPassword";
        this.icoPassword.Size = new Size(34, 34);
        this.icoPassword.TabIndex = 0;
        this.icoPassword.Text = "*";
        this.icoPassword.TextAlign = ContentAlignment.MiddleCenter;
        //
        // txtPassword
        //
        this.txtPassword.BackColor = Color.FromArgb(21, 22, 50);
        this.txtPassword.BorderStyle = BorderStyle.None;
        this.txtPassword.Font = new Font("Segoe UI", 10.5F);
        this.txtPassword.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtPassword.Location = new Point(58, 11);
        this.txtPassword.Margin = new Padding(4, 4, 4, 4);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PlaceholderText = "Nhập mật khẩu";
        this.txtPassword.Size = new Size(458, 24);
        this.txtPassword.TabIndex = 10;
        this.txtPassword.UseSystemPasswordChar = true;
        //
        // lblConfirm
        //
        this.lblConfirm.BackColor = Color.Transparent;
        this.lblConfirm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.lblConfirm.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblConfirm.Location = new Point(44, 558);
        this.lblConfirm.Margin = new Padding(4, 0, 4, 0);
        this.lblConfirm.Name = "lblConfirm";
        this.lblConfirm.Size = new Size(538, 22);
        this.lblConfirm.TabIndex = 10;
        this.lblConfirm.Text = "NHẬP LẠI MẬT KHẨU";
        this.lblConfirm.TextAlign = ContentAlignment.MiddleLeft;
        //
        // boxConfirm
        //
        this.boxConfirm.BackColor = Color.FromArgb(21, 22, 50);
        this.boxConfirm.BorderColor = Color.FromArgb(79, 86, 139);
        this.boxConfirm.Controls.Add(this.icoConfirm);
        this.boxConfirm.Controls.Add(this.txtConfirm);
        this.boxConfirm.CornerRadius = 9;
        this.boxConfirm.GradientColor = Color.FromArgb(21, 22, 50);
        this.boxConfirm.Location = new Point(44, 582);
        this.boxConfirm.Margin = new Padding(4, 4, 4, 4);
        this.boxConfirm.Name = "boxConfirm";
        this.boxConfirm.Padding = new Padding(1);
        this.boxConfirm.Size = new Size(538, 49);
        this.boxConfirm.TabIndex = 11;
        //
        // icoConfirm
        //
        this.icoConfirm.BackColor = Color.Transparent;
        this.icoConfirm.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.icoConfirm.ForeColor = Color.FromArgb(64, 217, 255);
        this.icoConfirm.Location = new Point(12, 8);
        this.icoConfirm.Margin = new Padding(4, 0, 4, 0);
        this.icoConfirm.Name = "icoConfirm";
        this.icoConfirm.Size = new Size(34, 34);
        this.icoConfirm.TabIndex = 0;
        this.icoConfirm.Text = "*";
        this.icoConfirm.TextAlign = ContentAlignment.MiddleCenter;
        //
        // txtConfirm
        //
        this.txtConfirm.BackColor = Color.FromArgb(21, 22, 50);
        this.txtConfirm.BorderStyle = BorderStyle.None;
        this.txtConfirm.Font = new Font("Segoe UI", 10.5F);
        this.txtConfirm.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtConfirm.Location = new Point(58, 11);
        this.txtConfirm.Margin = new Padding(4, 4, 4, 4);
        this.txtConfirm.Name = "txtConfirm";
        this.txtConfirm.PlaceholderText = "Xác nhận mật khẩu";
        this.txtConfirm.Size = new Size(458, 24);
        this.txtConfirm.TabIndex = 11;
        this.txtConfirm.UseSystemPasswordChar = true;
        //
        // btnRegister
        //
        this.btnRegister.BackColor = Color.FromArgb(37, 187, 232);
        this.btnRegister.BorderColor = Color.FromArgb(172, 143, 255);
        this.btnRegister.CornerRadius = 11;
        this.btnRegister.FlatStyle = FlatStyle.Flat;
        this.btnRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        this.btnRegister.ForeColor = Color.FromArgb(246, 244, 255);
        this.btnRegister.GradientColor = Color.FromArgb(146, 85, 235);
        this.btnRegister.Location = new Point(44, 651);
        this.btnRegister.Margin = new Padding(4, 4, 4, 4);
        this.btnRegister.Name = "btnRegister";
        this.btnRegister.Size = new Size(538, 58);
        this.btnRegister.TabIndex = 12;
        this.btnRegister.Text = "Đăng ký";
        this.btnRegister.UseVisualStyleBackColor = false;
        this.btnRegister.Click += btnRegister_Click;
        //
        // lnkBack
        //
        this.lnkBack.ActiveLinkColor = Color.FromArgb(246, 244, 255);
        this.lnkBack.BackColor = Color.Transparent;
        this.lnkBack.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.lnkBack.LinkBehavior = LinkBehavior.HoverUnderline;
        this.lnkBack.LinkColor = Color.FromArgb(64, 217, 255);
        this.lnkBack.Location = new Point(150, 722);
        this.lnkBack.Margin = new Padding(4, 0, 4, 0);
        this.lnkBack.Name = "lnkBack";
        this.lnkBack.Size = new Size(325, 29);
        this.lnkBack.TabIndex = 13;
        this.lnkBack.TabStop = true;
        this.lnkBack.Text = "Đã có tài khoản? Đăng nhập";
        this.lnkBack.TextAlign = ContentAlignment.MiddleCenter;
        this.lnkBack.VisitedLinkColor = Color.FromArgb(64, 217, 255);
        this.lnkBack.LinkClicked += lnkBack_Click;
        //
        // lblStatus
        //
        this.lblStatus.BackColor = Color.Transparent;
        this.lblStatus.Font = new Font("Segoe UI", 9F);
        this.lblStatus.ForeColor = Color.FromArgb(255, 180, 179);
        this.lblStatus.Location = new Point(44, 761);
        this.lblStatus.Margin = new Padding(4, 0, 4, 0);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new Size(538, 41);
        this.lblStatus.TabIndex = 14;
        this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        //
        // RegisterForm
        //
        this.AutoScaleDimensions = new SizeF(120F, 120F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        this.BackColor = Color.FromArgb(16, 16, 44);
        this.ClientSize = new Size(950, 951);
        this.Controls.Add(this.logoBrand);
        this.Controls.Add(this.brandName);
        this.Controls.Add(this.brandSub);
        this.Controls.Add(this.cardMain);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        Margin = new Padding(4, 4, 4, 4);
        this.MaximizeBox = false;
        this.Name = "RegisterForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Caro Online · Đăng ký / Xác minh email";
        this.cardMain.ResumeLayout(false);
        this.boxUsername.ResumeLayout(false);
        this.boxUsername.PerformLayout();
        this.boxEmail.ResumeLayout(false);
        this.boxEmail.PerformLayout();
        this.otpPanel.ResumeLayout(false);
        this.otpPanel.PerformLayout();
        this.boxPassword.ResumeLayout(false);
        this.boxPassword.PerformLayout();
        this.boxConfirm.ResumeLayout(false);
        this.boxConfirm.PerformLayout();
        this.ResumeLayout(false);
    }
}
