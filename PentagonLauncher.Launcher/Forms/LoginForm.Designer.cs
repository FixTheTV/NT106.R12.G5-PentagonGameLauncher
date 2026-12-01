#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using PentagonLauncher.Launcher.Controls;

namespace PentagonLauncher.Launcher.Forms;

public partial class LoginForm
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
    private Label lblPassword;
    private PentagonLauncher.Launcher.Controls.GlassPanel boxPassword;
    private Label icoPassword;
    private TextBox txtPassword;
    private LinkLabel lnkForgot;
    private PentagonLauncher.Launcher.Controls.NeonButton btnLogin;
    private Label lblOr;
    private PentagonLauncher.Launcher.Controls.NeonButton btnRegister;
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
        this.lblPassword = new Label();
        this.boxPassword = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.icoPassword = new Label();
        this.txtPassword = new TextBox();
        this.lnkForgot = new LinkLabel();
        this.btnLogin = new PentagonLauncher.Launcher.Controls.NeonButton();
        this.lblOr = new Label();
        this.btnRegister = new PentagonLauncher.Launcher.Controls.NeonButton();
        this.lblStatus = new Label();
        this.cardMain.SuspendLayout();
        this.boxUsername.SuspendLayout();
        this.boxPassword.SuspendLayout();
        this.SuspendLayout();
        //
        // logoBrand
        //
        this.logoBrand.BackColor = Color.Transparent;
        this.logoBrand.GridColor = Color.FromArgb(103, 109, 206);
        this.logoBrand.Location = new Point(150, 22);
        this.logoBrand.MinimumSize = new Size(28, 28);
        this.logoBrand.Name = "logoBrand";
        this.logoBrand.OColor = Color.FromArgb(245, 128, 222);
        this.logoBrand.Size = new Size(66, 66);
        this.logoBrand.TabIndex = 0;
        this.logoBrand.XColor = Color.FromArgb(50, 214, 255);
        //
        // brandName
        //
        this.brandName.BackColor = Color.Transparent;
        this.brandName.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
        this.brandName.ForeColor = Color.FromArgb(246, 244, 255);
        this.brandName.Location = new Point(230, 10);
        this.brandName.Name = "brandName";
        this.brandName.Size = new Size(365, 52);
        this.brandName.TabIndex = 1;
        this.brandName.Text = "Caro Online";
        this.brandName.TextAlign = ContentAlignment.MiddleLeft;
        //
        // brandSub
        //
        this.brandSub.BackColor = Color.Transparent;
        this.brandSub.Font = new Font("Segoe UI", 10F);
        this.brandSub.ForeColor = Color.FromArgb(170, 168, 205);
        this.brandSub.Location = new Point(233, 62);
        this.brandSub.Name = "brandSub";
        this.brandSub.Size = new Size(420, 26);
        this.brandSub.TabIndex = 2;
        this.brandSub.Text = "Chơi Caro trực tuyến cùng bạn bè";
        this.brandSub.TextAlign = ContentAlignment.MiddleLeft;
        //
        // cardMain
        //
        this.cardMain.BackColor = Color.FromArgb(27, 27, 66);
        this.cardMain.BorderColor = Color.FromArgb(101, 87, 173);
        this.cardMain.Controls.Add(this.lblStep);
        this.cardMain.Controls.Add(this.lblTitle);
        this.cardMain.Controls.Add(this.lblSubtitle);
        this.cardMain.Controls.Add(this.lblUsername);
        this.cardMain.Controls.Add(this.boxUsername);
        this.cardMain.Controls.Add(this.lblPassword);
        this.cardMain.Controls.Add(this.boxPassword);
        this.cardMain.Controls.Add(this.lnkForgot);
        this.cardMain.Controls.Add(this.btnLogin);
        this.cardMain.Controls.Add(this.lblOr);
        this.cardMain.Controls.Add(this.btnRegister);
        this.cardMain.CornerRadius = 20;
        this.cardMain.GradientColor = Color.FromArgb(27, 27, 66);
        this.cardMain.Location = new Point(130, 110);
        this.cardMain.Name = "cardMain";
        this.cardMain.Padding = new Padding(1);
        this.cardMain.Size = new Size(500, 503);
        this.cardMain.TabIndex = 3;
        //
        // lblStep
        //
        this.lblStep.BackColor = Color.Transparent;
        this.lblStep.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.lblStep.ForeColor = Color.FromArgb(64, 217, 255);
        this.lblStep.Location = new Point(35, 20);
        this.lblStep.Name = "lblStep";
        this.lblStep.Size = new Size(420, 27);
        this.lblStep.TabIndex = 0;
        this.lblStep.Text = "01  /  ĐĂNG NHẬP";
        this.lblStep.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblTitle
        //
        this.lblTitle.BackColor = Color.Transparent;
        this.lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        this.lblTitle.ForeColor = Color.FromArgb(246, 244, 255);
        this.lblTitle.Location = new Point(35, 53);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(440, 49);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Chào mừng trở lại";
        this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblSubtitle
        //
        this.lblSubtitle.BackColor = Color.Transparent;
        this.lblSubtitle.Font = new Font("Segoe UI", 10F);
        this.lblSubtitle.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblSubtitle.Location = new Point(35, 105);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new Size(430, 28);
        this.lblSubtitle.TabIndex = 2;
        this.lblSubtitle.Text = "Sẵn sàng cho một ván cờ mới?";
        this.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblUsername
        //
        this.lblUsername.BackColor = Color.Transparent;
        this.lblUsername.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
        this.lblUsername.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblUsername.Location = new Point(35, 151);
        this.lblUsername.Name = "lblUsername";
        this.lblUsername.Size = new Size(410, 26);
        this.lblUsername.TabIndex = 3;
        this.lblUsername.Text = "TÊN ĐĂNG NHẬP";
        this.lblUsername.TextAlign = ContentAlignment.MiddleLeft;
        //
        // boxUsername
        //
        this.boxUsername.BackColor = Color.FromArgb(21, 22, 50);
        this.boxUsername.BorderColor = Color.FromArgb(79, 86, 139);
        this.boxUsername.Controls.Add(this.icoUsername);
        this.boxUsername.Controls.Add(this.txtUsername);
        this.boxUsername.CornerRadius = 11;
        this.boxUsername.GradientColor = Color.FromArgb(21, 22, 50);
        this.boxUsername.Location = new Point(35, 180);
        this.boxUsername.Name = "boxUsername";
        this.boxUsername.Padding = new Padding(1);
        this.boxUsername.Size = new Size(430, 51);
        this.boxUsername.TabIndex = 4;
        //
        // icoUsername
        //
        this.icoUsername.BackColor = Color.Transparent;
        this.icoUsername.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        this.icoUsername.ForeColor = Color.FromArgb(64, 217, 255);
        this.icoUsername.Location = new Point(14, 8);
        this.icoUsername.Name = "icoUsername";
        this.icoUsername.Size = new Size(30, 32);
        this.icoUsername.TabIndex = 0;
        this.icoUsername.Text = "@";
        this.icoUsername.TextAlign = ContentAlignment.MiddleCenter;
        //
        // txtUsername
        //
        this.txtUsername.BackColor = Color.FromArgb(21, 22, 50);
        this.txtUsername.BorderStyle = BorderStyle.None;
        this.txtUsername.Font = new Font("Segoe UI", 11F);
        this.txtUsername.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtUsername.Location = new Point(54, 15);
        this.txtUsername.MaxLength = 20;
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.PlaceholderText = "Nhập username";
        this.txtUsername.Size = new Size(356, 25);
        this.txtUsername.TabIndex = 0;
        //
        // lblPassword
        //
        this.lblPassword.BackColor = Color.Transparent;
        this.lblPassword.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
        this.lblPassword.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblPassword.Location = new Point(35, 240);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new Size(410, 26);
        this.lblPassword.TabIndex = 5;
        this.lblPassword.Text = "MẬT KHẨU";
        this.lblPassword.TextAlign = ContentAlignment.MiddleLeft;
        //
        // boxPassword
        //
        this.boxPassword.BackColor = Color.FromArgb(21, 22, 50);
        this.boxPassword.BorderColor = Color.FromArgb(79, 86, 139);
        this.boxPassword.Controls.Add(this.icoPassword);
        this.boxPassword.Controls.Add(this.txtPassword);
        this.boxPassword.CornerRadius = 11;
        this.boxPassword.GradientColor = Color.FromArgb(21, 22, 50);
        this.boxPassword.Location = new Point(35, 269);
        this.boxPassword.Name = "boxPassword";
        this.boxPassword.Padding = new Padding(1);
        this.boxPassword.Size = new Size(430, 51);
        this.boxPassword.TabIndex = 6;
        //
        // icoPassword
        //
        this.icoPassword.BackColor = Color.Transparent;
        this.icoPassword.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        this.icoPassword.ForeColor = Color.FromArgb(64, 217, 255);
        this.icoPassword.Location = new Point(14, 8);
        this.icoPassword.Name = "icoPassword";
        this.icoPassword.Size = new Size(30, 32);
        this.icoPassword.TabIndex = 0;
        this.icoPassword.Text = "●";
        this.icoPassword.TextAlign = ContentAlignment.MiddleCenter;
        //
        // txtPassword
        //
        this.txtPassword.BackColor = Color.FromArgb(21, 22, 50);
        this.txtPassword.BorderStyle = BorderStyle.None;
        this.txtPassword.Font = new Font("Segoe UI", 11F);
        this.txtPassword.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtPassword.Location = new Point(54, 15);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PlaceholderText = "Nhập mật khẩu";
        this.txtPassword.Size = new Size(356, 25);
        this.txtPassword.TabIndex = 1;
        this.txtPassword.UseSystemPasswordChar = true;
        //
        // lnkForgot
        //
        this.lnkForgot.BackColor = Color.Transparent;
        this.lnkForgot.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.lnkForgot.ForeColor = Color.FromArgb(64, 217, 255);
        this.lnkForgot.LinkBehavior = LinkBehavior.HoverUnderline;
        this.lnkForgot.LinkColor = Color.FromArgb(64, 217, 255);
        this.lnkForgot.Location = new Point(315, 328);
        this.lnkForgot.Name = "lnkForgot";
        this.lnkForgot.Size = new Size(150, 27);
        this.lnkForgot.TabIndex = 7;
        this.lnkForgot.TabStop = true;
        this.lnkForgot.Text = "Quên mật khẩu?";
        this.lnkForgot.TextAlign = ContentAlignment.MiddleCenter;
        this.lnkForgot.Click += lnkForgot_Click;
        //
        // btnLogin
        //
        this.btnLogin.BackColor = Color.FromArgb(49, 190, 235);
        this.btnLogin.BorderColor = Color.FromArgb(173, 141, 255);
        this.btnLogin.CornerRadius = 12;
        this.btnLogin.FlatStyle = FlatStyle.Flat;
        this.btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        this.btnLogin.ForeColor = Color.FromArgb(246, 244, 255);
        this.btnLogin.GradientColor = Color.FromArgb(146, 86, 237);
        this.btnLogin.Location = new Point(35, 369);
        this.btnLogin.Name = "btnLogin";
        this.btnLogin.Size = new Size(430, 52);
        this.btnLogin.TabIndex = 2;
        this.btnLogin.Text = "Đăng nhập";
        this.btnLogin.UseVisualStyleBackColor = false;
        this.btnLogin.Click += btnLogin_Click;
        //
        // lblOr
        //
        this.lblOr.BackColor = Color.Transparent;
        this.lblOr.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.lblOr.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblOr.Location = new Point(35, 445);
        this.lblOr.Name = "lblOr";
        this.lblOr.Size = new Size(225, 23);
        this.lblOr.TabIndex = 8;
        this.lblOr.Text = "CHƯA CÓ TÀI KHOẢN?";
        this.lblOr.TextAlign = ContentAlignment.MiddleLeft;
        //
        // btnRegister
        //
        this.btnRegister.BackColor = Color.FromArgb(49, 39, 93);
        this.btnRegister.BorderColor = Color.FromArgb(101, 89, 158);
        this.btnRegister.CornerRadius = 12;
        this.btnRegister.FlatStyle = FlatStyle.Flat;
        this.btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.btnRegister.ForeColor = Color.FromArgb(246, 244, 255);
        this.btnRegister.GradientColor = Color.FromArgb(33, 29, 72);
        this.btnRegister.Location = new Point(267, 438);
        this.btnRegister.Name = "btnRegister";
        this.btnRegister.Size = new Size(198, 42);
        this.btnRegister.TabIndex = 3;
        this.btnRegister.Text = "Đăng ký ngay";
        this.btnRegister.UseVisualStyleBackColor = false;
        this.btnRegister.Click += btnRegister_Click;
        //
        // lblStatus
        //
        this.lblStatus.BackColor = Color.Transparent;
        this.lblStatus.Font = new Font("Segoe UI", 9.3F);
        this.lblStatus.ForeColor = Color.FromArgb(241, 142, 223);
        this.lblStatus.Location = new Point(133, 625);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new Size(496, 27);
        this.lblStatus.TabIndex = 4;
        this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        //
        // LoginForm
        //
        this.AutoScaleDimensions = new SizeF(120F, 120F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = Color.FromArgb(16, 16, 44);
        this.ClientSize = new Size(760, 665);
        this.Controls.Add(this.logoBrand);
        this.Controls.Add(this.brandName);
        this.Controls.Add(this.brandSub);
        this.Controls.Add(this.cardMain);
        this.Controls.Add(this.lblStatus);
        this.Font = new Font("Segoe UI", 10F);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "LoginForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Caro Online  ·  Đăng nhập";
        this.cardMain.ResumeLayout(false);
        this.boxUsername.ResumeLayout(false);
        this.boxUsername.PerformLayout();
        this.boxPassword.ResumeLayout(false);
        this.boxPassword.PerformLayout();
        this.ResumeLayout(false);
    }
}
