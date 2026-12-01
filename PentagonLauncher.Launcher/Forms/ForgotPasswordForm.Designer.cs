#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using PentagonLauncher.Launcher.Controls;

namespace PentagonLauncher.Launcher.Forms;

public partial class ForgotPasswordForm
{
    private System.ComponentModel.IContainer components = null;
    private PentagonLauncher.Launcher.Controls.CaroLogo logoBrand;
    private Label brandName;
    private Label brandSub;
    private PentagonLauncher.Launcher.Controls.GlassPanel cardMain;
    private Label lblStep;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblEmail;
    private PentagonLauncher.Launcher.Controls.GlassPanel boxEmail;
    private Label icoEmail;
    private TextBox txtEmail;
    private PentagonLauncher.Launcher.Controls.NeonButton btnSend;
    private PentagonLauncher.Launcher.Controls.NeonButton btnBack;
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
        this.lblEmail = new Label();
        this.boxEmail = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.icoEmail = new Label();
        this.txtEmail = new TextBox();
        this.btnSend = new PentagonLauncher.Launcher.Controls.NeonButton();
        this.btnBack = new PentagonLauncher.Launcher.Controls.NeonButton();
        this.lblStatus = new Label();
        this.cardMain.SuspendLayout();
        this.boxEmail.SuspendLayout();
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
        this.brandName.Location = new Point(232, 9);
        this.brandName.Name = "brandName";
        this.brandName.Size = new Size(365, 54);
        this.brandName.TabIndex = 1;
        this.brandName.Text = "Caro Online";
        this.brandName.TextAlign = ContentAlignment.MiddleLeft;
        //
        // brandSub
        //
        this.brandSub.BackColor = Color.Transparent;
        this.brandSub.Font = new Font("Segoe UI", 10F);
        this.brandSub.ForeColor = Color.FromArgb(170, 168, 205);
        this.brandSub.Location = new Point(233, 65);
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
        this.cardMain.Controls.Add(this.lblEmail);
        this.cardMain.Controls.Add(this.boxEmail);
        this.cardMain.Controls.Add(this.btnSend);
        this.cardMain.Controls.Add(this.btnBack);
        this.cardMain.CornerRadius = 20;
        this.cardMain.GradientColor = Color.FromArgb(27, 27, 66);
        this.cardMain.Location = new Point(130, 110);
        this.cardMain.Name = "cardMain";
        this.cardMain.Padding = new Padding(1);
        this.cardMain.Size = new Size(500, 465);
        this.cardMain.TabIndex = 3;
        //
        // lblStep
        //
        this.lblStep.BackColor = Color.Transparent;
        this.lblStep.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.lblStep.ForeColor = Color.FromArgb(64, 217, 255);
        this.lblStep.Location = new Point(35, 28);
        this.lblStep.Name = "lblStep";
        this.lblStep.Size = new Size(430, 26);
        this.lblStep.TabIndex = 0;
        this.lblStep.Text = "01  /  03    KHÔI PHỤC TÀI KHOẢN";
        this.lblStep.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblTitle
        //
        this.lblTitle.BackColor = Color.Transparent;
        this.lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
        this.lblTitle.ForeColor = Color.FromArgb(246, 244, 255);
        this.lblTitle.Location = new Point(35, 74);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(430, 50);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Quên mật khẩu?";
        this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblSubtitle
        //
        this.lblSubtitle.BackColor = Color.Transparent;
        this.lblSubtitle.Font = new Font("Segoe UI", 10.5F);
        this.lblSubtitle.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblSubtitle.Location = new Point(35, 136);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new Size(430, 53);
        this.lblSubtitle.TabIndex = 2;
        this.lblSubtitle.Text = "Nhập email đã đăng ký để nhận mã xác nhận.";
        this.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblEmail
        //
        this.lblEmail.BackColor = Color.Transparent;
        this.lblEmail.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
        this.lblEmail.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblEmail.Location = new Point(35, 224);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new Size(410, 26);
        this.lblEmail.TabIndex = 3;
        this.lblEmail.Text = "ĐỊA CHỈ EMAIL";
        this.lblEmail.TextAlign = ContentAlignment.MiddleLeft;
        //
        // boxEmail
        //
        this.boxEmail.BackColor = Color.FromArgb(21, 22, 50);
        this.boxEmail.BorderColor = Color.FromArgb(79, 86, 139);
        this.boxEmail.Controls.Add(this.icoEmail);
        this.boxEmail.Controls.Add(this.txtEmail);
        this.boxEmail.CornerRadius = 11;
        this.boxEmail.GradientColor = Color.FromArgb(21, 22, 50);
        this.boxEmail.Location = new Point(35, 253);
        this.boxEmail.Name = "boxEmail";
        this.boxEmail.Padding = new Padding(1);
        this.boxEmail.Size = new Size(430, 51);
        this.boxEmail.TabIndex = 4;
        //
        // icoEmail
        //
        this.icoEmail.BackColor = Color.Transparent;
        this.icoEmail.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        this.icoEmail.ForeColor = Color.FromArgb(64, 217, 255);
        this.icoEmail.Location = new Point(14, 8);
        this.icoEmail.Name = "icoEmail";
        this.icoEmail.Size = new Size(30, 32);
        this.icoEmail.TabIndex = 0;
        this.icoEmail.Text = "✉";
        this.icoEmail.TextAlign = ContentAlignment.MiddleCenter;
        //
        // txtEmail
        //
        this.txtEmail.BackColor = Color.FromArgb(21, 22, 50);
        this.txtEmail.BorderStyle = BorderStyle.None;
        this.txtEmail.Font = new Font("Segoe UI", 11F);
        this.txtEmail.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtEmail.Location = new Point(54, 15);
        this.txtEmail.MaxLength = 254;
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.PlaceholderText = "email@example.com";
        this.txtEmail.Size = new Size(356, 25);
        this.txtEmail.TabIndex = 0;
        //
        // btnSend
        //
        this.btnSend.BackColor = Color.FromArgb(49, 190, 235);
        this.btnSend.BorderColor = Color.FromArgb(173, 141, 255);
        this.btnSend.CornerRadius = 12;
        this.btnSend.FlatStyle = FlatStyle.Flat;
        this.btnSend.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        this.btnSend.ForeColor = Color.FromArgb(246, 244, 255);
        this.btnSend.GradientColor = Color.FromArgb(146, 86, 237);
        this.btnSend.Location = new Point(35, 335);
        this.btnSend.Name = "btnSend";
        this.btnSend.Size = new Size(430, 53);
        this.btnSend.TabIndex = 1;
        this.btnSend.Text = "Gửi mã xác nhận";
        this.btnSend.UseVisualStyleBackColor = false;
        this.btnSend.Click += btnSend_Click;
        //
        // btnBack
        //
        this.btnBack.BackColor = Color.FromArgb(49, 39, 93);
        this.btnBack.BorderColor = Color.FromArgb(101, 89, 158);
        this.btnBack.CornerRadius = 12;
        this.btnBack.FlatStyle = FlatStyle.Flat;
        this.btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.btnBack.ForeColor = Color.FromArgb(246, 244, 255);
        this.btnBack.GradientColor = Color.FromArgb(33, 29, 72);
        this.btnBack.Location = new Point(130, 402);
        this.btnBack.Name = "btnBack";
        this.btnBack.Size = new Size(240, 40);
        this.btnBack.TabIndex = 2;
        this.btnBack.Text = "← Quay lại đăng nhập";
        this.btnBack.UseVisualStyleBackColor = false;
        this.btnBack.Click += btnBack_Click;
        //
        // lblStatus
        //
        this.lblStatus.BackColor = Color.Transparent;
        this.lblStatus.Font = new Font("Segoe UI", 9.3F);
        this.lblStatus.ForeColor = Color.FromArgb(241, 142, 223);
        this.lblStatus.Location = new Point(133, 583);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new Size(496, 27);
        this.lblStatus.TabIndex = 4;
        this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        //
        // ForgotPasswordForm
        //
        this.AutoScaleDimensions = new SizeF(120F, 120F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = Color.FromArgb(16, 16, 44);
        this.ClientSize = new Size(760, 615);
        this.Controls.Add(this.logoBrand);
        this.Controls.Add(this.brandName);
        this.Controls.Add(this.brandSub);
        this.Controls.Add(this.cardMain);
        this.Controls.Add(this.lblStatus);
        this.Font = new Font("Segoe UI", 10F);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "ForgotPasswordForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Caro Online  ·  Quên mật khẩu";
        this.cardMain.ResumeLayout(false);
        this.boxEmail.ResumeLayout(false);
        this.boxEmail.PerformLayout();
        this.ResumeLayout(false);
    }
}
