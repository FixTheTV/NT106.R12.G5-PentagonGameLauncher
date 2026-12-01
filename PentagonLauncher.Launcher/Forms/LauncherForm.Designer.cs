#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using PentagonLauncher.Launcher.Controls;

namespace PentagonLauncher.Launcher.Forms
{


    public partial class LauncherForm
    {
        private System.ComponentModel.IContainer components = null;
        private PentagonLauncher.Launcher.Controls.CaroLogo logoBrand;
        private Label lblBrand;
        private Label lblBrandSub;
        private PentagonLauncher.Launcher.Controls.GlassPanel profileChip;
        private Label lblProfileDot;
        private Label lblProfileCaption;
        private Label lblUsername;
        private Label lblGreeting;
        private Label lblTopSub;
        private PentagonLauncher.Launcher.Controls.NeonButton btnQuick;
        private PentagonLauncher.Launcher.Controls.NeonButton btnRooms;
        private PentagonLauncher.Launcher.Controls.NeonButton btnLeaderboard;
        private PentagonLauncher.Launcher.Controls.NeonButton btnAccountSide;
        private PentagonLauncher.Launcher.Controls.GlassPanel infoPanel;
        private Label lblInfoHeading;
        private Label lblInfoBody;
        private PentagonLauncher.Launcher.Controls.GlassPanel rankPanel;
        private Label lblRankTitle;
        private Label lblRankHeader;


        private PentagonLauncher.Launcher.Controls.GlassPanel roomPanel;
        private Label lblRoomsTitle;
        private Label lblRoomsHint;

        private PentagonLauncher.Launcher.Controls.NeonButton btnJoin1;

        private PentagonLauncher.Launcher.Controls.NeonButton btnJoin2;

        private PentagonLauncher.Launcher.Controls.NeonButton btnLogoutSide;
        private Label lblBuild;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.logoBrand = new PentagonLauncher.Launcher.Controls.CaroLogo();
            this.lblBrand = new Label();
            this.lblBrandSub = new Label();
            this.profileChip = new PentagonLauncher.Launcher.Controls.GlassPanel();
            this.lblProfileDot = new Label();
            this.lblProfileCaption = new Label();
            this.lblUsername = new Label();
            this.lblGreeting = new Label();
            this.lblTopSub = new Label();
            this.btnQuick = new PentagonLauncher.Launcher.Controls.NeonButton();
            this.btnRooms = new PentagonLauncher.Launcher.Controls.NeonButton();
            this.btnLeaderboard = new PentagonLauncher.Launcher.Controls.NeonButton();
            this.btnAccountSide = new PentagonLauncher.Launcher.Controls.NeonButton();
            this.infoPanel = new PentagonLauncher.Launcher.Controls.GlassPanel();
            this.lblInfoHeading = new Label();
            this.lblInfoBody = new Label();
            this.rankPanel = new PentagonLauncher.Launcher.Controls.GlassPanel();
            this.lblRankTitle = new Label();
            this.lblRankHeader = new Label();


            this.roomPanel = new PentagonLauncher.Launcher.Controls.GlassPanel();
            this.lblRoomsTitle = new Label();
            this.lblRoomsHint = new Label();

            this.btnJoin1 = new PentagonLauncher.Launcher.Controls.NeonButton();

            this.btnJoin2 = new PentagonLauncher.Launcher.Controls.NeonButton();

            this.btnLogoutSide = new PentagonLauncher.Launcher.Controls.NeonButton();
            this.lblBuild = new Label();
            this.profileChip.SuspendLayout();
            this.infoPanel.SuspendLayout();
            this.rankPanel.SuspendLayout();
            this.roomPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // logoBrand
            //
            this.logoBrand.BackColor = Color.Transparent;
            this.logoBrand.GridColor = Color.FromArgb(103, 109, 206);
            this.logoBrand.Location = new Point(31, 19);
            this.logoBrand.MinimumSize = new Size(28, 28);
            this.logoBrand.Name = "logoBrand";
            this.logoBrand.OColor = Color.FromArgb(245, 128, 222);
            this.logoBrand.Size = new Size(72, 72);
            this.logoBrand.TabIndex = 0;
            this.logoBrand.XColor = Color.FromArgb(50, 214, 255);
            //
            // lblBrand
            //
            this.lblBrand.BackColor = Color.Transparent;
            this.lblBrand.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
            this.lblBrand.ForeColor = Color.FromArgb(246, 244, 255);
            this.lblBrand.Location = new Point(116, 13);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new Size(420, 58);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "Caro Online";
            this.lblBrand.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblBrandSub
            //
            this.lblBrandSub.BackColor = Color.Transparent;
            this.lblBrandSub.Font = new Font("Segoe UI", 10F);
            this.lblBrandSub.ForeColor = Color.FromArgb(170, 168, 205);
            this.lblBrandSub.Location = new Point(116, 74);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new Size(470, 28);
            this.lblBrandSub.TabIndex = 2;
            this.lblBrandSub.Text = "Chơi Caro trực tuyến cùng bạn bè";
            this.lblBrandSub.TextAlign = ContentAlignment.MiddleLeft;
            //
            // profileChip
            //
            this.profileChip.BackColor = Color.FromArgb(27, 27, 66);
            this.profileChip.BorderColor = Color.FromArgb(103, 91, 158);
            this.profileChip.Controls.Add(this.lblProfileDot);
            this.profileChip.Controls.Add(this.lblProfileCaption);
            this.profileChip.Controls.Add(this.lblUsername);
            this.profileChip.CornerRadius = 16;
            this.profileChip.GradientColor = Color.FromArgb(27, 27, 66);
            this.profileChip.Location = new Point(830, 24);
            this.profileChip.Name = "profileChip";
            this.profileChip.Padding = new Padding(1);
            this.profileChip.Size = new Size(257, 66);
            this.profileChip.TabIndex = 3;
            //
            // lblProfileDot
            //
            this.lblProfileDot.BackColor = Color.Transparent;
            this.lblProfileDot.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblProfileDot.ForeColor = Color.FromArgb(116, 236, 182);
            this.lblProfileDot.Location = new Point(18, 18);
            this.lblProfileDot.Name = "lblProfileDot";
            this.lblProfileDot.Size = new Size(24, 29);
            this.lblProfileDot.TabIndex = 0;
            this.lblProfileDot.Text = "●";
            this.lblProfileDot.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblProfileCaption
            //
            this.lblProfileCaption.BackColor = Color.Transparent;
            this.lblProfileCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblProfileCaption.ForeColor = Color.FromArgb(170, 168, 205);
            this.lblProfileCaption.Location = new Point(54, 9);
            this.lblProfileCaption.Name = "lblProfileCaption";
            this.lblProfileCaption.Size = new Size(180, 20);
            this.lblProfileCaption.TabIndex = 1;
            this.lblProfileCaption.Text = "XIN CHÀO,";
            this.lblProfileCaption.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblUsername
            //
            this.lblUsername.BackColor = Color.Transparent;
            this.lblUsername.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblUsername.ForeColor = Color.FromArgb(246, 244, 255);
            this.lblUsername.Location = new Point(54, 30);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new Size(185, 28);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "—";
            this.lblUsername.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblGreeting
            //
            this.lblGreeting.BackColor = Color.Transparent;
            this.lblGreeting.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            this.lblGreeting.ForeColor = Color.FromArgb(246, 244, 255);
            this.lblGreeting.Location = new Point(33, 133);
            this.lblGreeting.Name = "lblGreeting";
            this.lblGreeting.Size = new Size(509, 49);
            this.lblGreeting.TabIndex = 4;
            this.lblGreeting.Text = "Bắt đầu cuộc chơi";
            this.lblGreeting.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTopSub
            //
            this.lblTopSub.BackColor = Color.Transparent;
            this.lblTopSub.Font = new Font("Segoe UI", 10F);
            this.lblTopSub.ForeColor = Color.FromArgb(170, 168, 205);
            this.lblTopSub.Location = new Point(35, 183);
            this.lblTopSub.Name = "lblTopSub";
            this.lblTopSub.Size = new Size(490, 30);
            this.lblTopSub.TabIndex = 5;
            this.lblTopSub.Text = "Chọn chế độ và thách đấu bạn bè ngay hôm nay.";
            this.lblTopSub.TextAlign = ContentAlignment.MiddleLeft;
            //
            // btnQuick
            //
            this.btnQuick.BackColor = Color.FromArgb(49, 190, 235);
            this.btnQuick.BorderColor = Color.FromArgb(173, 141, 255);
            this.btnQuick.CornerRadius = 12;
            this.btnQuick.FlatStyle = FlatStyle.Flat;
            this.btnQuick.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.btnQuick.ForeColor = Color.FromArgb(246, 244, 255);
            this.btnQuick.GradientColor = Color.FromArgb(146, 86, 237);
            this.btnQuick.Location = new Point(34, 239);
            this.btnQuick.Name = "btnQuick";
            this.btnQuick.Size = new Size(250, 112);
            this.btnQuick.TabIndex = 0;
            this.btnQuick.Text = "▶   Chơi nhanh";
            this.btnQuick.UseVisualStyleBackColor = false;
            this.btnQuick.Click += btnQuick_Click;
            //
            // btnRooms
            //
            this.btnRooms.BackColor = Color.FromArgb(49, 39, 93);
            this.btnRooms.BorderColor = Color.FromArgb(101, 89, 158);
            this.btnRooms.CornerRadius = 12;
            this.btnRooms.FlatStyle = FlatStyle.Flat;
            this.btnRooms.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.btnRooms.ForeColor = Color.FromArgb(246, 244, 255);
            this.btnRooms.GradientColor = Color.FromArgb(33, 29, 72);
            this.btnRooms.Location = new Point(301, 239);
            this.btnRooms.Name = "btnRooms";
            this.btnRooms.Size = new Size(250, 112);
            this.btnRooms.TabIndex = 1;
            this.btnRooms.Text = "Phòng chơi";
            this.btnRooms.UseVisualStyleBackColor = false;
            this.btnRooms.Click += btnRooms_Click;
            //
            // btnLeaderboard
            //
            this.btnLeaderboard.BackColor = Color.FromArgb(49, 39, 93);
            this.btnLeaderboard.BorderColor = Color.FromArgb(101, 89, 158);
            this.btnLeaderboard.CornerRadius = 12;
            this.btnLeaderboard.FlatStyle = FlatStyle.Flat;
            this.btnLeaderboard.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.btnLeaderboard.ForeColor = Color.FromArgb(246, 244, 255);
            this.btnLeaderboard.GradientColor = Color.FromArgb(33, 29, 72);
            this.btnLeaderboard.Location = new Point(34, 370);
            this.btnLeaderboard.Name = "btnLeaderboard";
            this.btnLeaderboard.Size = new Size(250, 112);
            this.btnLeaderboard.TabIndex = 2;
            this.btnLeaderboard.Text = "★   Bảng xếp hạng";
            this.btnLeaderboard.UseVisualStyleBackColor = false;
            this.btnLeaderboard.Click += btnLeaderboard_Click;
            //
            // btnAccountSide
            //
            this.btnAccountSide.BackColor = Color.FromArgb(49, 39, 93);
            this.btnAccountSide.BorderColor = Color.FromArgb(101, 89, 158);
            this.btnAccountSide.CornerRadius = 12;
            this.btnAccountSide.FlatStyle = FlatStyle.Flat;
            this.btnAccountSide.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.btnAccountSide.ForeColor = Color.FromArgb(246, 244, 255);
            this.btnAccountSide.GradientColor = Color.FromArgb(33, 29, 72);
            this.btnAccountSide.Location = new Point(301, 370);
            this.btnAccountSide.Name = "btnAccountSide";
            this.btnAccountSide.Size = new Size(250, 112);
            this.btnAccountSide.TabIndex = 3;
            this.btnAccountSide.Text = "Tài khoản";
            this.btnAccountSide.UseVisualStyleBackColor = false;
            this.btnAccountSide.Click += btnAccount_Click;
            //
            // infoPanel
            //
            this.infoPanel.BackColor = Color.FromArgb(27, 27, 66);
            this.infoPanel.BorderColor = Color.FromArgb(96, 85, 143);
            this.infoPanel.Controls.Add(this.lblInfoHeading);
            this.infoPanel.Controls.Add(this.lblInfoBody);
            this.infoPanel.CornerRadius = 15;
            this.infoPanel.GradientColor = Color.FromArgb(27, 27, 66);
            this.infoPanel.Location = new Point(34, 512);
            this.infoPanel.Name = "infoPanel";
            this.infoPanel.Padding = new Padding(1);
            this.infoPanel.Size = new Size(518, 118);
            this.infoPanel.TabIndex = 6;
            //
            // lblInfoHeading
            //
            this.lblInfoHeading.BackColor = Color.Transparent;
            this.lblInfoHeading.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblInfoHeading.ForeColor = Color.FromArgb(64, 217, 255);
            this.lblInfoHeading.Location = new Point(22, 17);
            this.lblInfoHeading.Name = "lblInfoHeading";
            this.lblInfoHeading.Size = new Size(470, 26);
            this.lblInfoHeading.TabIndex = 0;
            this.lblInfoHeading.Text = "THÁCH ĐẤU • KẾT NỐI • THĂNG HẠNG";
            this.lblInfoHeading.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblInfoBody
            //
            this.lblInfoBody.BackColor = Color.Transparent;
            this.lblInfoBody.Font = new Font("Segoe UI", 10.4F);
            this.lblInfoBody.ForeColor = Color.FromArgb(246, 244, 255);
            this.lblInfoBody.Location = new Point(22, 45);
            this.lblInfoBody.Name = "lblInfoBody";
            this.lblInfoBody.Size = new Size(466, 52);
            this.lblInfoBody.TabIndex = 1;
            this.lblInfoBody.Text = "Chơi cùng bạn bè, khám phá phòng chơi và rèn\nluyện chiến thuật với cộng đồng Caro Online.";
            this.lblInfoBody.TextAlign = ContentAlignment.MiddleLeft;
            //
            // rankPanel
            //
            this.rankPanel.BackColor = Color.FromArgb(27, 27, 66);
            this.rankPanel.BorderColor = Color.FromArgb(96, 85, 143);
            this.rankPanel.Controls.Add(this.lblRankTitle);
            this.rankPanel.Controls.Add(this.lblRankHeader);


            this.rankPanel.CornerRadius = 17;
            this.rankPanel.GradientColor = Color.FromArgb(27, 27, 66);
            this.rankPanel.Location = new Point(577, 133);
            this.rankPanel.Name = "rankPanel";
            this.rankPanel.Padding = new Padding(1);
            this.rankPanel.Size = new Size(511, 232);
            this.rankPanel.TabIndex = 7;
            //
            // lblRankTitle
            //
            this.lblRankTitle.BackColor = Color.Transparent;
            this.lblRankTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblRankTitle.ForeColor = Color.FromArgb(246, 244, 255);
            this.lblRankTitle.Location = new Point(21, 17);
            this.lblRankTitle.Name = "lblRankTitle";
            this.lblRankTitle.Size = new Size(460, 31);
            this.lblRankTitle.TabIndex = 0;
            this.lblRankTitle.Text = "★  Bảng xếp hạng";
            this.lblRankTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblRankHeader
            //
            this.lblRankHeader.BackColor = Color.Transparent;
            this.lblRankHeader.Font = new Font("Segoe UI", 9.3F, FontStyle.Bold);
            this.lblRankHeader.ForeColor = Color.FromArgb(64, 217, 255);
            this.lblRankHeader.Location = new Point(23, 58);
            this.lblRankHeader.Name = "lblRankHeader";
            this.lblRankHeader.Size = new Size(465, 25);
            this.lblRankHeader.TabIndex = 1;
            this.lblRankHeader.Text = "Chưa có dữ liệu xếp hạng";
            this.lblRankHeader.TextAlign = ContentAlignment.MiddleLeft;


            //
            // roomPanel
            //
            this.roomPanel.BackColor = Color.FromArgb(27, 27, 66);
            this.roomPanel.BorderColor = Color.FromArgb(96, 85, 143);
            this.roomPanel.Controls.Add(this.lblRoomsTitle);
            this.roomPanel.Controls.Add(this.lblRoomsHint);

            this.roomPanel.Controls.Add(this.btnJoin1);

            this.roomPanel.Controls.Add(this.btnJoin2);

            this.roomPanel.CornerRadius = 17;
            this.roomPanel.GradientColor = Color.FromArgb(27, 27, 66);
            this.roomPanel.Location = new Point(577, 381);
            this.roomPanel.Name = "roomPanel";
            this.roomPanel.Padding = new Padding(1);
            this.roomPanel.Size = new Size(511, 249);
            this.roomPanel.TabIndex = 8;
            //
            // lblRoomsTitle
            //
            this.lblRoomsTitle.BackColor = Color.Transparent;
            this.lblRoomsTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            this.lblRoomsTitle.ForeColor = Color.FromArgb(246, 244, 255);
            this.lblRoomsTitle.Location = new Point(22, 20);
            this.lblRoomsTitle.Name = "lblRoomsTitle";
            this.lblRoomsTitle.Size = new Size(464, 34);
            this.lblRoomsTitle.TabIndex = 0;
            this.lblRoomsTitle.Text = "Phòng chơi";
            this.lblRoomsTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblRoomsHint
            //
            this.lblRoomsHint.BackColor = Color.Transparent;
            this.lblRoomsHint.Font = new Font("Segoe UI", 9.5F);
            this.lblRoomsHint.ForeColor = Color.FromArgb(170, 168, 205);
            this.lblRoomsHint.Location = new Point(24, 61);
            this.lblRoomsHint.Name = "lblRoomsHint";
            this.lblRoomsHint.Size = new Size(454, 28);
            this.lblRoomsHint.TabIndex = 1;
            this.lblRoomsHint.Text = "Nhập mã do chủ phòng chia sẻ.";
            this.lblRoomsHint.TextAlign = ContentAlignment.MiddleLeft;

            //
            // btnJoin1
            //
            this.btnJoin1.BackColor = Color.FromArgb(49, 39, 93);
            this.btnJoin1.BorderColor = Color.FromArgb(101, 89, 158);
            this.btnJoin1.CornerRadius = 12;
            this.btnJoin1.FlatStyle = FlatStyle.Flat;
            this.btnJoin1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnJoin1.ForeColor = Color.FromArgb(246, 244, 255);
            this.btnJoin1.GradientColor = Color.FromArgb(33, 29, 72);
            this.btnJoin1.Location = new Point(24, 112);
            this.btnJoin1.Name = "btnJoin1";
            this.btnJoin1.Size = new Size(219, 55);
            this.btnJoin1.TabIndex = 4;
            this.btnJoin1.Text = "Tìm phòng";
            this.btnJoin1.UseVisualStyleBackColor = false;
            this.btnJoin1.Click += btnRooms_Click;

            //
            // btnJoin2
            //
            this.btnJoin2.BackColor = Color.FromArgb(49, 39, 93);
            this.btnJoin2.BorderColor = Color.FromArgb(101, 89, 158);
            this.btnJoin2.CornerRadius = 12;
            this.btnJoin2.FlatStyle = FlatStyle.Flat;
            this.btnJoin2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnJoin2.ForeColor = Color.FromArgb(246, 244, 255);
            this.btnJoin2.GradientColor = Color.FromArgb(33, 29, 72);
            this.btnJoin2.Location = new Point(265, 112);
            this.btnJoin2.Name = "btnJoin2";
            this.btnJoin2.Size = new Size(219, 55);
            this.btnJoin2.TabIndex = 5;
            this.btnJoin2.Text = "Tạo phòng";
            this.btnJoin2.UseVisualStyleBackColor = false;
            this.btnJoin2.Click += BtnCreateRoomClick;

            //
            // btnLogoutSide
            //
            this.btnLogoutSide.BackColor = Color.FromArgb(49, 39, 93);
            this.btnLogoutSide.BorderColor = Color.FromArgb(101, 89, 158);
            this.btnLogoutSide.CornerRadius = 12;
            this.btnLogoutSide.FlatStyle = FlatStyle.Flat;
            this.btnLogoutSide.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLogoutSide.ForeColor = Color.FromArgb(246, 244, 255);
            this.btnLogoutSide.GradientColor = Color.FromArgb(33, 29, 72);
            this.btnLogoutSide.Location = new Point(33, 644);
            this.btnLogoutSide.Name = "btnLogoutSide";
            this.btnLogoutSide.Size = new Size(178, 32);
            this.btnLogoutSide.TabIndex = 7;
            this.btnLogoutSide.Text = "↪  Đăng xuất";
            this.btnLogoutSide.UseVisualStyleBackColor = false;
            this.btnLogoutSide.Click += btnLogout_Click;
            //
            // lblBuild
            //
            this.lblBuild.BackColor = Color.Transparent;
            this.lblBuild.Font = new Font("Segoe UI", 9F);
            this.lblBuild.ForeColor = Color.FromArgb(170, 168, 205);
            this.lblBuild.Location = new Point(680, 646);
            this.lblBuild.Name = "lblBuild";
            this.lblBuild.Size = new Size(407, 26);
            this.lblBuild.TabIndex = 9;
            this.lblBuild.Text = "CARO ONLINE   ";
            this.lblBuild.TextAlign = ContentAlignment.MiddleRight;
            this.lblBuild.Click += lblBuild_Click;
            //
            // LauncherForm
            //
            this.AutoScaleDimensions = new SizeF(120F, 120F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(16, 16, 44);
            this.ClientSize = new Size(1120, 690);
            this.Controls.Add(this.logoBrand);
            this.Controls.Add(this.lblBrand);
            this.Controls.Add(this.lblBrandSub);
            this.Controls.Add(this.profileChip);
            this.Controls.Add(this.lblGreeting);
            this.Controls.Add(this.lblTopSub);
            this.Controls.Add(this.btnQuick);
            this.Controls.Add(this.btnRooms);
            this.Controls.Add(this.btnLeaderboard);
            this.Controls.Add(this.btnAccountSide);
            this.Controls.Add(this.infoPanel);
            this.Controls.Add(this.rankPanel);
            this.Controls.Add(this.roomPanel);
            this.Controls.Add(this.btnLogoutSide);
            this.Controls.Add(this.lblBuild);
            this.Font = new Font("Segoe UI", 10F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LauncherForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Caro Online  ·  Launcher";
            this.profileChip.ResumeLayout(false);
            this.infoPanel.ResumeLayout(false);
            this.rankPanel.ResumeLayout(false);
            this.roomPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
