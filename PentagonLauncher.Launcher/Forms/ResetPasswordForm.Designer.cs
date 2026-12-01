#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using PentagonLauncher.Launcher.Controls;

namespace PentagonLauncher.Launcher.Forms;

public partial class ResetPasswordForm
{
    private System.ComponentModel.IContainer components = null;
    private PentagonLauncher.Launcher.Controls.CaroLogo logoBrand;
    private Label brandName;
    private Label brandSub;
    private PentagonLauncher.Launcher.Controls.GlassPanel cardMain;
    private Label lblStep;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblPassword;
    private PentagonLauncher.Launcher.Controls.GlassPanel boxPassword;
    private Label icoPassword;
    private TextBox txtPassword;
    private Label lblConfirm;
    private PentagonLauncher.Launcher.Controls.GlassPanel boxConfirm;
    private Label icoConfirm;
    private TextBox txtConfirm;
    private PentagonLauncher.Launcher.Controls.NeonButton btnReset;
    private Label lblInfo;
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
        this.lblPassword = new Label();
        this.boxPassword = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.icoPassword = new Label();
        this.txtPassword = new TextBox();
        this.lblConfirm = new Label();
        this.boxConfirm = new PentagonLauncher.Launcher.Controls.GlassPanel();
        this.icoConfirm = new Label();
        this.txtConfirm = new TextBox();
        this.btnReset = new PentagonLauncher.Launcher.Controls.NeonButton();
        this.lblInfo = new Label();
        this.lblStatus = new Label();
        this.cardMain.SuspendLayout();
        this.boxPassword.SuspendLayout();
        this.boxConfirm.SuspendLayout();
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
        this.brandName.Size = new Size(365, 50);
        this.brandName.TabIndex = 1;
        this.brandName.Text = "Caro Online";
        this.brandName.TextAlign = ContentAlignment.MiddleLeft;
        //
        // brandSub
        //
        this.brandSub.BackColor = Color.Transparent;
        this.brandSub.Font = new Font("Segoe UI", 10F);
        this.brandSub.ForeColor = Color.FromArgb(170, 168, 205);
        this.brandSub.Location = new Point(233, 72);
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
        this.cardMain.Controls.Add(this.lblPassword);
        this.cardMain.Controls.Add(this.boxPassword);
        this.cardMain.Controls.Add(this.lblConfirm);
        this.cardMain.Controls.Add(this.boxConfirm);
        this.cardMain.Controls.Add(this.btnReset);
        this.cardMain.Controls.Add(this.lblInfo);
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
        this.lblStep.Size = new Size(430, 26);
        this.lblStep.TabIndex = 0;
        this.lblStep.Text = "03  /  03    ĐẶT LẠI MẬT KHẨU";
        this.lblStep.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblTitle
        //
        this.lblTitle.BackColor = Color.Transparent;
        this.lblTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
        this.lblTitle.ForeColor = Color.FromArgb(246, 244, 255);
        this.lblTitle.Location = new Point(35, 64);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(430, 45);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Mật khẩu mới";
        this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblSubtitle
        //
        this.lblSubtitle.BackColor = Color.Transparent;
        this.lblSubtitle.Font = new Font("Segoe UI", 10F);
        this.lblSubtitle.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblSubtitle.Location = new Point(35, 116);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new Size(430, 32);
        this.lblSubtitle.TabIndex = 2;
        this.lblSubtitle.Text = "Hãy sử dụng mật khẩu từ 6 ký tự trở lên.";
        this.lblSubtitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblPassword
        //
        this.lblPassword.BackColor = Color.Transparent;
        this.lblPassword.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
        this.lblPassword.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblPassword.Location = new Point(35, 180);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new Size(410, 26);
        this.lblPassword.TabIndex = 3;
        this.lblPassword.Text = "MẬT KHẨU MỚI";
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
        this.boxPassword.Location = new Point(35, 209);
        this.boxPassword.Name = "boxPassword";
        this.boxPassword.Padding = new Padding(1);
        this.boxPassword.Size = new Size(430, 51);
        this.boxPassword.TabIndex = 4;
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
        this.txtPassword.PlaceholderText = "Nhập mật khẩu mới";
        this.txtPassword.Size = new Size(356, 25);
        this.txtPassword.TabIndex = 0;
        this.txtPassword.UseSystemPasswordChar = true;
        //
        // lblConfirm
        //
        this.lblConfirm.BackColor = Color.Transparent;
        this.lblConfirm.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
        this.lblConfirm.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblConfirm.Location = new Point(35, 272);
        this.lblConfirm.Name = "lblConfirm";
        this.lblConfirm.Size = new Size(410, 26);
        this.lblConfirm.TabIndex = 5;
        this.lblConfirm.Text = "NHẬP LẠI MẬT KHẨU";
        this.lblConfirm.TextAlign = ContentAlignment.MiddleLeft;
        //
        // boxConfirm
        //
        this.boxConfirm.BackColor = Color.FromArgb(21, 22, 50);
        this.boxConfirm.BorderColor = Color.FromArgb(79, 86, 139);
        this.boxConfirm.Controls.Add(this.icoConfirm);
        this.boxConfirm.Controls.Add(this.txtConfirm);
        this.boxConfirm.CornerRadius = 11;
        this.boxConfirm.GradientColor = Color.FromArgb(21, 22, 50);
        this.boxConfirm.Location = new Point(35, 301);
        this.boxConfirm.Name = "boxConfirm";
        this.boxConfirm.Padding = new Padding(1);
        this.boxConfirm.Size = new Size(430, 51);
        this.boxConfirm.TabIndex = 6;
        //
        // icoConfirm
        //
        this.icoConfirm.BackColor = Color.Transparent;
        this.icoConfirm.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        this.icoConfirm.ForeColor = Color.FromArgb(64, 217, 255);
        this.icoConfirm.Location = new Point(14, 8);
        this.icoConfirm.Name = "icoConfirm";
        this.icoConfirm.Size = new Size(30, 32);
        this.icoConfirm.TabIndex = 0;
        this.icoConfirm.Text = "✓";
        this.icoConfirm.TextAlign = ContentAlignment.MiddleCenter;
        //
        // txtConfirm
        //
        this.txtConfirm.BackColor = Color.FromArgb(21, 22, 50);
        this.txtConfirm.BorderStyle = BorderStyle.None;
        this.txtConfirm.Font = new Font("Segoe UI", 11F);
        this.txtConfirm.ForeColor = Color.FromArgb(246, 244, 255);
        this.txtConfirm.Location = new Point(54, 15);
        this.txtConfirm.Name = "txtConfirm";
        this.txtConfirm.PlaceholderText = "Nhập lại mật khẩu mới";
        this.txtConfirm.Size = new Size(356, 25);
        this.txtConfirm.TabIndex = 1;
        this.txtConfirm.UseSystemPasswordChar = true;
        //
        // btnReset
        //
        this.btnReset.BackColor = Color.FromArgb(49, 190, 235);
        this.btnReset.BorderColor = Color.FromArgb(173, 141, 255);
        this.btnReset.CornerRadius = 12;
        this.btnReset.FlatStyle = FlatStyle.Flat;
        this.btnReset.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        this.btnReset.ForeColor = Color.FromArgb(246, 244, 255);
        this.btnReset.GradientColor = Color.FromArgb(146, 86, 237);
        this.btnReset.Location = new Point(35, 391);
        this.btnReset.Name = "btnReset";
        this.btnReset.Size = new Size(430, 52);
        this.btnReset.TabIndex = 2;
        this.btnReset.Text = "Đặt lại mật khẩu";
        this.btnReset.UseVisualStyleBackColor = false;
        this.btnReset.Click += btnReset_Click;
        //
        // lblInfo
        //
        this.lblInfo.BackColor = Color.Transparent;
        this.lblInfo.Font = new Font("Segoe UI", 9F);
        this.lblInfo.ForeColor = Color.FromArgb(170, 168, 205);
        this.lblInfo.Location = new Point(35, 455);
        this.lblInfo.Name = "lblInfo";
        this.lblInfo.Size = new Size(430, 26);
        this.lblInfo.TabIndex = 7;
        this.lblInfo.Text = "Bảo mật: mã OTP sẽ không thể tái sử dụng.";
        this.lblInfo.TextAlign = ContentAlignment.MiddleLeft;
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
        // ResetPasswordForm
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
        this.Name = "ResetPasswordForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Caro Online  ·  Đặt lại mật khẩu";
        this.cardMain.ResumeLayout(false);
        this.boxPassword.ResumeLayout(false);
        this.boxPassword.PerformLayout();
        this.boxConfirm.ResumeLayout(false);
        this.boxConfirm.PerformLayout();
        this.ResumeLayout(false);
    }
}
