#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using PentagonLauncher.Launcher.Controls;

namespace PentagonLauncher.Launcher.Forms;

public partial class AccountForm
{
    private System.ComponentModel.IContainer components = null;
    private PentagonLauncher.Launcher.Controls.CaroLogo logoBrand;
    private Label brandName;
    private Label brandSub;
    private PentagonLauncher.Launcher.Controls.GlassPanel cardMain;
    private Label lblTitle;
    private PentagonLauncher.Launcher.Controls.CaroLogo logoAvatar;
    private Label lblWelcome;
    private Label lblUsername;
    private PentagonLauncher.Launcher.Controls.GlassPanel divider;
    private PentagonLauncher.Launcher.Controls.GlassPanel infoPanel;
    private Label lblEmailHeader;
    private Label lblEmail;
    private PentagonLauncher.Launcher.Controls.GlassPanel infoDivider;
    private Label lblDateHeader;
    private Label lblCreated;
    private PentagonLauncher.Launcher.Controls.NeonButton btnBack;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        logoBrand = new CaroLogo();
        brandName = new Label();
        brandSub = new Label();
        cardMain = new GlassPanel();
        lblTitle = new Label();
        logoAvatar = new CaroLogo();
        lblWelcome = new Label();
        lblUsername = new Label();
        divider = new GlassPanel();
        infoPanel = new GlassPanel();
        lblEmailHeader = new Label();
        lblEmail = new Label();
        infoDivider = new GlassPanel();
        lblDateHeader = new Label();
        lblCreated = new Label();
        btnBack = new NeonButton();
        cardMain.SuspendLayout();
        infoPanel.SuspendLayout();
        SuspendLayout();
        //
        // logoBrand
        //
        logoBrand.BackColor = Color.Transparent;
        logoBrand.GridColor = Color.FromArgb(103, 109, 206);
        logoBrand.Location = new Point(151, 22);
        logoBrand.MinimumSize = new Size(28, 28);
        logoBrand.Name = "logoBrand";
        logoBrand.OColor = Color.FromArgb(245, 128, 222);
        logoBrand.Size = new Size(68, 68);
        logoBrand.TabIndex = 0;
        logoBrand.XColor = Color.FromArgb(50, 214, 255);
        //
        // brandName
        //
        brandName.BackColor = Color.Transparent;
        brandName.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
        brandName.ForeColor = Color.FromArgb(246, 244, 255);
        brandName.Location = new Point(230, 13);
        brandName.Name = "brandName";
        brandName.Size = new Size(365, 54);
        brandName.TabIndex = 1;
        brandName.Text = "Caro Online";
        brandName.TextAlign = ContentAlignment.MiddleLeft;
        //
        // brandSub
        //
        brandSub.BackColor = Color.Transparent;
        brandSub.Font = new Font("Segoe UI", 10F);
        brandSub.ForeColor = Color.FromArgb(170, 168, 205);
        brandSub.Location = new Point(239, 67);
        brandSub.Name = "brandSub";
        brandSub.Size = new Size(420, 23);
        brandSub.TabIndex = 2;
        brandSub.Text = "Chơi Caro trực tuyến cùng bạn bè";
        brandSub.TextAlign = ContentAlignment.MiddleLeft;
        //
        // cardMain
        //
        cardMain.BackColor = Color.FromArgb(27, 27, 66);
        cardMain.BorderColor = Color.FromArgb(101, 87, 173);
        cardMain.Controls.Add(lblTitle);
        cardMain.Controls.Add(logoAvatar);
        cardMain.Controls.Add(lblWelcome);
        cardMain.Controls.Add(lblUsername);
        cardMain.Controls.Add(divider);
        cardMain.Controls.Add(infoPanel);
        cardMain.Controls.Add(btnBack);
        cardMain.CornerRadius = 20;
        cardMain.GradientColor = Color.FromArgb(26, 25, 61);
        cardMain.Location = new Point(130, 112);
        cardMain.Name = "cardMain";
        cardMain.Padding = new Padding(1);
        cardMain.Size = new Size(500, 434);
        cardMain.TabIndex = 3;
        //
        // lblTitle
        //
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI", 21.5F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(246, 244, 255);
        lblTitle.Location = new Point(35, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(430, 50);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Thông tin tài khoản";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // logoAvatar
        //
        logoAvatar.BackColor = Color.Transparent;
        logoAvatar.GridColor = Color.FromArgb(103, 109, 206);
        logoAvatar.Location = new Point(35, 87);
        logoAvatar.MinimumSize = new Size(28, 28);
        logoAvatar.Name = "logoAvatar";
        logoAvatar.OColor = Color.FromArgb(245, 128, 222);
        logoAvatar.Size = new Size(92, 92);
        logoAvatar.TabIndex = 1;
        logoAvatar.XColor = Color.FromArgb(50, 214, 255);
        //
        // lblWelcome
        //
        lblWelcome.BackColor = Color.Transparent;
        lblWelcome.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblWelcome.ForeColor = Color.FromArgb(64, 217, 255);
        lblWelcome.Location = new Point(150, 98);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Size = new Size(308, 23);
        lblWelcome.TabIndex = 2;
        lblWelcome.Text = "NGƯỜI CHƠI CARO";
        lblWelcome.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblUsername
        //
        lblUsername.BackColor = Color.Transparent;
        lblUsername.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblUsername.ForeColor = Color.FromArgb(246, 244, 255);
        lblUsername.Location = new Point(149, 125);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(306, 48);
        lblUsername.TabIndex = 3;
        lblUsername.Text = "—";
        lblUsername.TextAlign = ContentAlignment.MiddleLeft;
        //
        // divider
        //
        divider.BackColor = Color.FromArgb(76, 70, 128);
        divider.BorderColor = Color.FromArgb(76, 70, 128);
        divider.CornerRadius = 2;
        divider.GradientColor = Color.FromArgb(76, 70, 128);
        divider.Location = new Point(35, 194);
        divider.Name = "divider";
        divider.Padding = new Padding(1);
        divider.Size = new Size(430, 2);
        divider.TabIndex = 4;
        //
        // infoPanel
        //
        infoPanel.BackColor = Color.FromArgb(23, 23, 57);
        infoPanel.BorderColor = Color.FromArgb(65, 65, 117);
        infoPanel.Controls.Add(lblEmailHeader);
        infoPanel.Controls.Add(lblEmail);
        infoPanel.Controls.Add(infoDivider);
        infoPanel.Controls.Add(lblDateHeader);
        infoPanel.Controls.Add(lblCreated);
        infoPanel.CornerRadius = 13;
        infoPanel.GradientColor = Color.FromArgb(23, 23, 57);
        infoPanel.Location = new Point(35, 212);
        infoPanel.Name = "infoPanel";
        infoPanel.Padding = new Padding(1);
        infoPanel.Size = new Size(430, 122);
        infoPanel.TabIndex = 5;
        //
        // lblEmailHeader
        //
        lblEmailHeader.BackColor = Color.Transparent;
        lblEmailHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblEmailHeader.ForeColor = Color.FromArgb(170, 168, 205);
        lblEmailHeader.Location = new Point(20, 16);
        lblEmailHeader.Name = "lblEmailHeader";
        lblEmailHeader.Size = new Size(108, 27);
        lblEmailHeader.TabIndex = 0;
        lblEmailHeader.Text = "EMAIL";
        lblEmailHeader.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblEmail
        //
        lblEmail.AutoEllipsis = true;
        lblEmail.BackColor = Color.Transparent;
        lblEmail.Font = new Font("Segoe UI", 10.2F);
        lblEmail.ForeColor = Color.FromArgb(246, 244, 255);
        lblEmail.Location = new Point(129, 13);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(284, 34);
        lblEmail.TabIndex = 1;
        lblEmail.Text = "—";
        lblEmail.TextAlign = ContentAlignment.MiddleLeft;
        //
        // infoDivider
        //
        infoDivider.BackColor = Color.FromArgb(56, 56, 101);
        infoDivider.BorderColor = Color.FromArgb(56, 56, 101);
        infoDivider.CornerRadius = 2;
        infoDivider.GradientColor = Color.FromArgb(56, 56, 101);
        infoDivider.Location = new Point(20, 60);
        infoDivider.Name = "infoDivider";
        infoDivider.Padding = new Padding(1);
        infoDivider.Size = new Size(389, 2);
        infoDivider.TabIndex = 2;
        //
        // lblDateHeader
        //
        lblDateHeader.BackColor = Color.Transparent;
        lblDateHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDateHeader.ForeColor = Color.FromArgb(170, 168, 205);
        lblDateHeader.Location = new Point(20, 76);
        lblDateHeader.Name = "lblDateHeader";
        lblDateHeader.Size = new Size(108, 27);
        lblDateHeader.TabIndex = 3;
        lblDateHeader.Text = "NGÀY TẠO";
        lblDateHeader.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblCreated
        //
        lblCreated.BackColor = Color.Transparent;
        lblCreated.Font = new Font("Segoe UI", 10.2F);
        lblCreated.ForeColor = Color.FromArgb(246, 244, 255);
        lblCreated.Location = new Point(129, 73);
        lblCreated.Name = "lblCreated";
        lblCreated.Size = new Size(284, 34);
        lblCreated.TabIndex = 4;
        lblCreated.Text = "—";
        lblCreated.TextAlign = ContentAlignment.MiddleLeft;
        //
        // btnBack
        //
        btnBack.BackColor = Color.FromArgb(49, 190, 235);
        btnBack.BorderColor = Color.FromArgb(173, 141, 255);
        btnBack.CornerRadius = 12;
        btnBack.FlatStyle = FlatStyle.Flat;
        btnBack.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnBack.ForeColor = Color.FromArgb(246, 244, 255);
        btnBack.GradientColor = Color.FromArgb(146, 86, 237);
        btnBack.Location = new Point(35, 357);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(430, 51);
        btnBack.TabIndex = 0;
        btnBack.Text = "← Quay lại";
        btnBack.UseVisualStyleBackColor = false;
        btnBack.Click += btnBack_Click;
        //
        // AccountForm
        //
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(16, 16, 44);
        ClientSize = new Size(760, 594);
        Controls.Add(logoBrand);
        Controls.Add(brandName);
        Controls.Add(brandSub);
        Controls.Add(cardMain);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "AccountForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Caro Online  ·  Thông tin tài khoản";
        cardMain.ResumeLayout(false);
        infoPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
