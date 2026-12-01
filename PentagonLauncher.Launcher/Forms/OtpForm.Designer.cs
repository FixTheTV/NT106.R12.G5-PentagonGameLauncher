#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using PentagonLauncher.Launcher.Controls;

namespace PentagonLauncher.Launcher.Forms;

public partial class OtpForm
{
    private System.ComponentModel.IContainer components = null;
    private PentagonLauncher.Launcher.Controls.CaroLogo logoBrand;
    private Label brandName;
    private Label brandSub;
    private PentagonLauncher.Launcher.Controls.GlassPanel cardMain;
    private Label lblStep;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblDescription;
    private Label lblEmail;
    private PentagonLauncher.Launcher.Controls.GlassPanel otpBox1;
    private TextBox txtOtp1;
    private PentagonLauncher.Launcher.Controls.GlassPanel otpBox2;
    private TextBox txtOtp2;
    private PentagonLauncher.Launcher.Controls.GlassPanel otpBox3;
    private TextBox txtOtp3;
    private PentagonLauncher.Launcher.Controls.GlassPanel otpBox4;
    private TextBox txtOtp4;
    private PentagonLauncher.Launcher.Controls.GlassPanel otpBox5;
    private TextBox txtOtp5;
    private PentagonLauncher.Launcher.Controls.GlassPanel otpBox6;
    private TextBox txtOtp6;
    private Label lblCountdown;
    private PentagonLauncher.Launcher.Controls.NeonButton btnVerify;
    private PentagonLauncher.Launcher.Controls.NeonButton btnResend;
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
        this.lblDescription = new Label();
        this.lblEmail = new Label();
        this.otpBox1 = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.txtOtp1 = new TextBox();
        this.otpBox2 = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.txtOtp2 = new TextBox();
        this.otpBox3 = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.txtOtp3 = new TextBox();
        this.otpBox4 = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.txtOtp4 = new TextBox();
        this.otpBox5 = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.txtOtp5 = new TextBox();
        this.otpBox6 = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.txtOtp6 = new TextBox();
        this.lblCountdown = new Label();
        this.btnVerify = new PentagonLauncher.Launcher.Controls.NeonButton();
        this.btnResend = new PentagonLauncher.Launcher.Controls.NeonButton();
        this.lblStatus = new Label();
        this.cardMain.SuspendLayout();
        this.otpBox1.SuspendLayout();
        this.otpBox2.SuspendLayout();
        this.otpBox3.SuspendLayout();
        this.otpBox4.SuspendLayout();
        this.otpBox5.SuspendLayout();
        this.otpBox6.SuspendLayout();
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
        this.brandName.Location = new Point(233, 22);
        this.brandName.Name = "brandName";
        this.brandName.Size = new Size(365, 46);
        this.brandName.TabIndex = 1;
        this.brandName.Text = "Caro Online";
        this.brandName.TextAlign = ContentAlignment.MiddleLeft;
        //
        // brandSub
        //
        this.brandSub.BackColor = Color.Transparent;
        this.brandSub.Font = new Font("Segoe UI", 10F);
        this.brandSub.ForeColor = Color.FromArgb(170, 168, 205);
        this.brandSub.Location = new Point(233, 68);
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
        this.cardMain.Controls.Add(this.lblDescription);
        this.cardMain.Controls.Add(this.lblEmail);
        this.cardMain.Controls.Add(this.otpBox1);
        this.cardMain.Controls.Add(this.otpBox2);
        this.cardMain.Controls.Add(this.otpBox3);
        this.cardMain.Controls.Add(this.otpBox4);
        this.cardMain.Controls.Add(this.otpBox5);
        this.cardMain.Controls.Add(this.otpBox6);
        this.cardMain.Controls.Add(this.lblCountdown);
        this.cardMain.Controls.Add(this.btnVerify);
        this.cardMain.Controls.Add(this.btnResend);
        this.cardMain.CornerRadius = 20;
        this.cardMain.GradientColor = Color.FromArgb(27, 27, 66);
        this.cardMain.Location = new Point(130, 110);
        this.cardMain.Name = "cardMain";
        this.cardMain.Padding = new Padding(1);
        this.cardMain.Size = new Size(500, 506);
        this.cardMain.TabIndex = 3;
        //
        // lblStep
        //
        this.lblStep.BackColor = Color.Transparent;
        this.lblStep.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        this.lblStep.ForeColor = Color.FromArgb(64, 217, 255);
        this.lblStep.Location = new Point(35, 22);
        this.lblStep.Name = "lblStep";
        this.lblStep.Size = new Size(430, 28);
        this.lblStep.TabIndex = 0;
        this.lblStep.Text = "02  /  03    XÁC MINH EMAIL";
        this.lblStep.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblTitle
        //
        this.lblTitle.BackColor = Color.Transparent;
        this.lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        this.lblTitle.ForeColor = Color.FromArgb(246, 244, 255);
        this.lblTitle.Location = new Point(35, 61);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(430, 44);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Nhập mã xác nhận";
        this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblSubtitle
        //
        this.lblSubtitle.BackColor = Color.Transparent;
        this.lblSubtitle.Font = new Font("Segoe UI", 10F);
        this.lblSubtitle.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblSubtitle.Location = new Point(35, 111);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new Size(430, 28);
        this.lblSubtitle.TabIndex = 2;
        this.lblSubtitle.Text = "Mã OTP gồm 6 số, có hiệu lực trong 5 phút.";
        this.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblDescription
        //
        this.lblDescription.BackColor = Color.Transparent;
        this.lblDescription.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        this.lblDescription.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblDescription.Location = new Point(35, 154);
        this.lblDescription.Name = "lblDescription";
        this.lblDescription.Size = new Size(148, 22);
        this.lblDescription.TabIndex = 3;
        this.lblDescription.Text = "ĐÃ GỬI MÃ ĐẾN";
        this.lblDescription.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblEmail
        //
        this.lblEmail.BackColor = Color.Transparent;
        this.lblEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
        this.lblEmail.ForeColor = Color.FromArgb(64, 217, 255);
        this.lblEmail.Location = new Point(186, 150);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new Size(278, 31);
        this.lblEmail.TabIndex = 4;
        this.lblEmail.Text = "email@example.com";
        this.lblEmail.TextAlign = ContentAlignment.MiddleLeft;
        //
        // otpBox1
        //
        this.otpBox1.BackColor = Color.FromArgb(21, 22, 50);
        this.otpBox1.BorderColor = Color.FromArgb(109, 101, 180);
        this.otpBox1.Controls.Add(this.txtOtp1);
        this.otpBox1.CornerRadius = 10;
        this.otpBox1.GradientColor = Color.FromArgb(21, 22, 50);
        this.otpBox1.Location = new Point(35, 200);
        this.otpBox1.Name = "otpBox1";
        this.otpBox1.Padding = new Padding(1);
        this.otpBox1.Size = new Size(63, 68);
        this.otpBox1.TabIndex = 5;
        //
        // txtOtp1
        //
        this.txtOtp1.BackColor = Color.FromArgb(21, 22, 50);
        this.txtOtp1.BorderStyle = BorderStyle.None;
        this.txtOtp1.Font = new Font("Segoe UI", 11F);
        this.txtOtp1.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtOtp1.Location = new Point(8, 20);
        this.txtOtp1.MaxLength = 1;
        this.txtOtp1.Name = "txtOtp1";
        this.txtOtp1.Size = new Size(47, 25);
        this.txtOtp1.TabIndex = 0;
        this.txtOtp1.TextAlign = HorizontalAlignment.Center;
        //
        // otpBox2
        //
        this.otpBox2.BackColor = Color.FromArgb(21, 22, 50);
        this.otpBox2.BorderColor = Color.FromArgb(109, 101, 180);
        this.otpBox2.Controls.Add(this.txtOtp2);
        this.otpBox2.CornerRadius = 10;
        this.otpBox2.GradientColor = Color.FromArgb(21, 22, 50);
        this.otpBox2.Location = new Point(107, 200);
        this.otpBox2.Name = "otpBox2";
        this.otpBox2.Padding = new Padding(1);
        this.otpBox2.Size = new Size(63, 68);
        this.otpBox2.TabIndex = 6;
        //
        // txtOtp2
        //
        this.txtOtp2.BackColor = Color.FromArgb(21, 22, 50);
        this.txtOtp2.BorderStyle = BorderStyle.None;
        this.txtOtp2.Font = new Font("Segoe UI", 11F);
        this.txtOtp2.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtOtp2.Location = new Point(8, 20);
        this.txtOtp2.MaxLength = 1;
        this.txtOtp2.Name = "txtOtp2";
        this.txtOtp2.Size = new Size(47, 25);
        this.txtOtp2.TabIndex = 1;
        this.txtOtp2.TextAlign = HorizontalAlignment.Center;
        //
        // otpBox3
        //
        this.otpBox3.BackColor = Color.FromArgb(21, 22, 50);
        this.otpBox3.BorderColor = Color.FromArgb(109, 101, 180);
        this.otpBox3.Controls.Add(this.txtOtp3);
        this.otpBox3.CornerRadius = 10;
        this.otpBox3.GradientColor = Color.FromArgb(21, 22, 50);
        this.otpBox3.Location = new Point(179, 200);
        this.otpBox3.Name = "otpBox3";
        this.otpBox3.Padding = new Padding(1);
        this.otpBox3.Size = new Size(63, 68);
        this.otpBox3.TabIndex = 7;
        //
        // txtOtp3
        //
        this.txtOtp3.BackColor = Color.FromArgb(21, 22, 50);
        this.txtOtp3.BorderStyle = BorderStyle.None;
        this.txtOtp3.Font = new Font("Segoe UI", 11F);
        this.txtOtp3.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtOtp3.Location = new Point(8, 20);
        this.txtOtp3.MaxLength = 1;
        this.txtOtp3.Name = "txtOtp3";
        this.txtOtp3.Size = new Size(47, 25);
        this.txtOtp3.TabIndex = 2;
        this.txtOtp3.TextAlign = HorizontalAlignment.Center;
        //
        // otpBox4
        //
        this.otpBox4.BackColor = Color.FromArgb(21, 22, 50);
        this.otpBox4.BorderColor = Color.FromArgb(109, 101, 180);
        this.otpBox4.Controls.Add(this.txtOtp4);
        this.otpBox4.CornerRadius = 10;
        this.otpBox4.GradientColor = Color.FromArgb(21, 22, 50);
        this.otpBox4.Location = new Point(251, 200);
        this.otpBox4.Name = "otpBox4";
        this.otpBox4.Padding = new Padding(1);
        this.otpBox4.Size = new Size(63, 68);
        this.otpBox4.TabIndex = 8;
        //
        // txtOtp4
        //
        this.txtOtp4.BackColor = Color.FromArgb(21, 22, 50);
        this.txtOtp4.BorderStyle = BorderStyle.None;
        this.txtOtp4.Font = new Font("Segoe UI", 11F);
        this.txtOtp4.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtOtp4.Location = new Point(8, 20);
        this.txtOtp4.MaxLength = 1;
        this.txtOtp4.Name = "txtOtp4";
        this.txtOtp4.Size = new Size(47, 25);
        this.txtOtp4.TabIndex = 3;
        this.txtOtp4.TextAlign = HorizontalAlignment.Center;
        //
        // otpBox5
        //
        this.otpBox5.BackColor = Color.FromArgb(21, 22, 50);
        this.otpBox5.BorderColor = Color.FromArgb(109, 101, 180);
        this.otpBox5.Controls.Add(this.txtOtp5);
        this.otpBox5.CornerRadius = 10;
        this.otpBox5.GradientColor = Color.FromArgb(21, 22, 50);
        this.otpBox5.Location = new Point(323, 200);
        this.otpBox5.Name = "otpBox5";
        this.otpBox5.Padding = new Padding(1);
        this.otpBox5.Size = new Size(63, 68);
        this.otpBox5.TabIndex = 9;
        //
        // txtOtp5
        //
        this.txtOtp5.BackColor = Color.FromArgb(21, 22, 50);
        this.txtOtp5.BorderStyle = BorderStyle.None;
        this.txtOtp5.Font = new Font("Segoe UI", 11F);
        this.txtOtp5.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtOtp5.Location = new Point(8, 20);
        this.txtOtp5.MaxLength = 1;
        this.txtOtp5.Name = "txtOtp5";
        this.txtOtp5.Size = new Size(47, 25);
        this.txtOtp5.TabIndex = 4;
        this.txtOtp5.TextAlign = HorizontalAlignment.Center;
        //
        // otpBox6
        //
        this.otpBox6.BackColor = Color.FromArgb(21, 22, 50);
        this.otpBox6.BorderColor = Color.FromArgb(109, 101, 180);
        this.otpBox6.Controls.Add(this.txtOtp6);
        this.otpBox6.CornerRadius = 10;
        this.otpBox6.GradientColor = Color.FromArgb(21, 22, 50);
        this.otpBox6.Location = new Point(395, 200);
        this.otpBox6.Name = "otpBox6";
        this.otpBox6.Padding = new Padding(1);
        this.otpBox6.Size = new Size(63, 68);
        this.otpBox6.TabIndex = 10;
        //
        // txtOtp6
        //
        this.txtOtp6.BackColor = Color.FromArgb(21, 22, 50);
        this.txtOtp6.BorderStyle = BorderStyle.None;
        this.txtOtp6.Font = new Font("Segoe UI", 11F);
        this.txtOtp6.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtOtp6.Location = new Point(8, 20);
        this.txtOtp6.MaxLength = 1;
        this.txtOtp6.Name = "txtOtp6";
        this.txtOtp6.Size = new Size(47, 25);
        this.txtOtp6.TabIndex = 5;
        this.txtOtp6.TextAlign = HorizontalAlignment.Center;
        //
        // lblCountdown
        //
        this.lblCountdown.BackColor = Color.Transparent;
        this.lblCountdown.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        this.lblCountdown.ForeColor = Color.FromArgb(64, 217, 255);
        this.lblCountdown.Location = new Point(35, 287);
        this.lblCountdown.Name = "lblCountdown";
        this.lblCountdown.Size = new Size(245, 30);
        this.lblCountdown.TabIndex = 11;
        this.lblCountdown.Text = "◷  Còn lại: 05:00";
        this.lblCountdown.TextAlign = ContentAlignment.MiddleLeft;
        //
        // btnVerify
        //
        this.btnVerify.BackColor = Color.FromArgb(49, 190, 235);
        this.btnVerify.BorderColor = Color.FromArgb(173, 141, 255);
        this.btnVerify.CornerRadius = 12;
        this.btnVerify.FlatStyle = FlatStyle.Flat;
        this.btnVerify.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        this.btnVerify.ForeColor = Color.FromArgb(246, 244, 255);
        this.btnVerify.GradientColor = Color.FromArgb(146, 86, 237);
        this.btnVerify.Location = new Point(35, 337);
        this.btnVerify.Name = "btnVerify";
        this.btnVerify.Size = new Size(430, 52);
        this.btnVerify.TabIndex = 6;
        this.btnVerify.Text = "Xác nhận OTP";
        this.btnVerify.UseVisualStyleBackColor = false;
        this.btnVerify.Click += btnVerify_Click;
        //
        // btnResend
        //
        this.btnResend.BackColor = Color.FromArgb(49, 39, 93);
        this.btnResend.BorderColor = Color.FromArgb(101, 89, 158);
        this.btnResend.CornerRadius = 12;
        this.btnResend.FlatStyle = FlatStyle.Flat;
        this.btnResend.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.btnResend.ForeColor = Color.FromArgb(246, 244, 255);
        this.btnResend.GradientColor = Color.FromArgb(33, 29, 72);
        this.btnResend.Location = new Point(35, 410);
        this.btnResend.Name = "btnResend";
        this.btnResend.Size = new Size(430, 47);
        this.btnResend.TabIndex = 7;
        this.btnResend.Text = "Gửi lại mã (sau 60s)";
        this.btnResend.UseVisualStyleBackColor = false;
        this.btnResend.Click += btnResend_Click;
        //
        // lblStatus
        //
        this.lblStatus.BackColor = Color.Transparent;
        this.lblStatus.Font = new Font("Segoe UI", 9.3F);
        this.lblStatus.ForeColor = Color.FromArgb(241, 142, 223);
        this.lblStatus.Location = new Point(133, 627);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new Size(496, 27);
        this.lblStatus.TabIndex = 4;
        this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        //
        // OtpForm
        //
        this.AutoScaleDimensions = new SizeF(120F, 120F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = Color.FromArgb(16, 16, 44);
        this.ClientSize = new Size(760, 660);
        this.Controls.Add(this.logoBrand);
        this.Controls.Add(this.brandName);
        this.Controls.Add(this.brandSub);
        this.Controls.Add(this.cardMain);
        this.Controls.Add(this.lblStatus);
        this.Font = new Font("Segoe UI", 10F);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "OtpForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Caro Online  ·  Xác minh OTP";
        this.cardMain.ResumeLayout(false);
        this.otpBox1.ResumeLayout(false);
        this.otpBox1.PerformLayout();
        this.otpBox2.ResumeLayout(false);
        this.otpBox2.PerformLayout();
        this.otpBox3.ResumeLayout(false);
        this.otpBox3.PerformLayout();
        this.otpBox4.ResumeLayout(false);
        this.otpBox4.PerformLayout();
        this.otpBox5.ResumeLayout(false);
        this.otpBox5.PerformLayout();
        this.otpBox6.ResumeLayout(false);
        this.otpBox6.PerformLayout();
        this.ResumeLayout(false);
    }
}
