#nullable disable
using System.Drawing;
using System.Windows.Forms;
using PentagonLauncher.Launcher.Controls;
namespace PentagonLauncher.Launcher.Forms;

public partial class JoinRoomForm
{
    private Label brand;
    private PentagonLauncher.Launcher.Controls.GlassPanel profile;
    private Label profileName;
    private Panel divider;
    private Label footer;
    private Label heading;
    private Label description;
    private PentagonLauncher.Launcher.Controls.GlassPanel joinPanel;
    private Label panelTitle;
    private Label roomLabel;
    private TextBox room;
    private PentagonLauncher.Launcher.Controls.NeonButton paste;
    private Label error;
    private PentagonLauncher.Launcher.Controls.NeonButton join;
    private PentagonLauncher.Launcher.Controls.NeonButton back;
    private Label shareHint;

    private void InitializeComponent()
    {
        brand = new Label();
        profile = new GlassPanel();
        profileName = new Label();
        divider = new Panel();
        footer = new Label();
        heading = new Label();
        description = new Label();
        joinPanel = new GlassPanel();
        panelTitle = new Label();
        roomLabel = new Label();
        room = new TextBox();
        paste = new NeonButton();
        error = new Label();
        join = new NeonButton();
        back = new NeonButton();
        shareHint = new Label();
        profile.SuspendLayout();
        joinPanel.SuspendLayout();
        SuspendLayout();
        //
        // brand
        //
        brand.AutoEllipsis = true;
        brand.BackColor = Color.Transparent;
        brand.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        brand.ForeColor = Color.FromArgb(246, 244, 255);
        brand.Location = new Point(34, 33);
        brand.Name = "brand";
        brand.Size = new Size(480, 48);
        brand.TabIndex = 1;
        brand.Text = "Pentagon";
        brand.TextAlign = ContentAlignment.MiddleLeft;
        //
        // profile
        //
        profile.BackColor = Color.FromArgb(27, 27, 66);
        profile.BorderColor = Color.FromArgb(96, 85, 143);
        profile.Controls.Add(profileName);
        profile.GradientColor = Color.FromArgb(27, 27, 66);
        profile.Location = new Point(840, 28);
        profile.Name = "profile";
        profile.Padding = new Padding(1);
        profile.Size = new Size(246, 64);
        profile.TabIndex = 3;
        //
        // profileName
        //
        profileName.AutoEllipsis = true;
        profileName.BackColor = Color.Transparent;
        profileName.Font = new Font("Segoe UI", 12F);
        profileName.ForeColor = Color.FromArgb(116, 236, 182);
        profileName.Location = new Point(16, 12);
        profileName.Name = "profileName";
        profileName.Size = new Size(214, 40);
        profileName.TabIndex = 0;
        profileName.Text = "Xin chào";
        profileName.TextAlign = ContentAlignment.MiddleLeft;
        //
        // divider
        //
        divider.BackColor = Color.FromArgb(49, 39, 93);
        divider.Location = new Point(34, 110);
        divider.Name = "divider";
        divider.Size = new Size(1052, 1);
        divider.TabIndex = 4;
        //
        // footer
        //
        footer.AutoEllipsis = true;
        footer.BackColor = Color.Transparent;
        footer.Font = new Font("Segoe UI", 11F);
        footer.ForeColor = Color.FromArgb(170, 168, 205);
        footer.Location = new Point(820, 650);
        footer.Name = "footer";
        footer.Size = new Size(266, 25);
        footer.TabIndex = 5;
        footer.Text = "Pentagon Game Launcher";
        footer.TextAlign = ContentAlignment.MiddleLeft;
        //
        // heading
        //
        heading.AutoEllipsis = true;
        heading.BackColor = Color.Transparent;
        heading.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
        heading.ForeColor = Color.FromArgb(246, 244, 255);
        heading.Location = new Point(305, 112);
        heading.Name = "heading";
        heading.Size = new Size(510, 66);
        heading.TabIndex = 6;
        heading.Text = "Tìm phòng";
        heading.TextAlign = ContentAlignment.MiddleLeft;
        heading.Click += heading_Click;
        //
        // description
        //
        description.AutoEllipsis = true;
        description.BackColor = Color.Transparent;
        description.Font = new Font("Segoe UI", 11F);
        description.ForeColor = Color.FromArgb(170, 168, 205);
        description.Location = new Point(305, 180);
        description.Name = "description";
        description.Size = new Size(510, 30);
        description.TabIndex = 7;
        description.Text = "Nhập mã phòng để tham gia cùng bạn bè.";
        description.TextAlign = ContentAlignment.MiddleLeft;
        //
        // joinPanel
        //
        joinPanel.BackColor = Color.FromArgb(27, 27, 66);
        joinPanel.BorderColor = Color.FromArgb(96, 85, 143);
        joinPanel.Controls.Add(panelTitle);
        joinPanel.Controls.Add(roomLabel);
        joinPanel.Controls.Add(room);
        joinPanel.Controls.Add(paste);
        joinPanel.Controls.Add(error);
        joinPanel.Controls.Add(join);
        joinPanel.Controls.Add(back);
        joinPanel.GradientColor = Color.FromArgb(27, 27, 66);
        joinPanel.Location = new Point(305, 245);
        joinPanel.Name = "joinPanel";
        joinPanel.Padding = new Padding(1);
        joinPanel.Size = new Size(510, 340);
        joinPanel.TabIndex = 8;
        //
        // panelTitle
        //
        panelTitle.AutoEllipsis = true;
        panelTitle.BackColor = Color.Transparent;
        panelTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        panelTitle.ForeColor = Color.FromArgb(246, 244, 255);
        panelTitle.Location = new Point(25, 20);
        panelTitle.Name = "panelTitle";
        panelTitle.Size = new Size(460, 42);
        panelTitle.TabIndex = 0;
        panelTitle.Text = "Tham gia phòng chơi";
        panelTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // roomLabel
        //
        roomLabel.AutoEllipsis = true;
        roomLabel.BackColor = Color.Transparent;
        roomLabel.Font = new Font("Segoe UI", 11F);
        roomLabel.ForeColor = Color.FromArgb(246, 244, 255);
        roomLabel.Location = new Point(25, 69);
        roomLabel.Name = "roomLabel";
        roomLabel.Size = new Size(450, 28);
        roomLabel.TabIndex = 1;
        roomLabel.Text = "Mã ID phòng";
        roomLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // room
        //
        room.BackColor = Color.FromArgb(16, 16, 44);
        room.BorderStyle = BorderStyle.FixedSingle;
        room.Font = new Font("Segoe UI", 14F);
        room.ForeColor = Color.FromArgb(246, 244, 255);
        room.Location = new Point(25, 112);
        room.MaxLength = 10;
        room.Name = "room";
        room.PlaceholderText = "Nhập ID phòng...";
        room.Size = new Size(350, 39);
        room.TabIndex = 2;
        //
        // paste
        //
        paste.BackColor = Color.FromArgb(49, 39, 93);
        paste.BorderColor = Color.FromArgb(101, 89, 158);
        paste.FlatStyle = FlatStyle.Flat;
        paste.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        paste.ForeColor = Color.FromArgb(246, 245, 255);
        paste.GradientColor = Color.FromArgb(33, 29, 72);
        paste.Location = new Point(386, 106);
        paste.Name = "paste";
        paste.Size = new Size(98, 45);
        paste.TabIndex = 3;
        paste.Text = "Dán";
        paste.UseVisualStyleBackColor = false;
        paste.Click += PasteClick;
        //
        // error
        //
        error.AutoEllipsis = true;
        error.BackColor = Color.Transparent;
        error.Font = new Font("Segoe UI", 10F);
        error.ForeColor = Color.FromArgb(255, 182, 193);
        error.Location = new Point(25, 153);
        error.Name = "error";
        error.Size = new Size(459, 48);
        error.TabIndex = 4;
        error.TextAlign = ContentAlignment.MiddleLeft;
        //
        // join
        //
        join.BackColor = Color.FromArgb(31, 135, 188);
        join.BorderColor = Color.FromArgb(64, 217, 255);
        join.FlatStyle = FlatStyle.Flat;
        join.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        join.ForeColor = Color.FromArgb(246, 245, 255);
        join.GradientColor = Color.FromArgb(103, 82, 220);
        join.Location = new Point(25, 202);
        join.Name = "join";
        join.Size = new Size(459, 48);
        join.TabIndex = 5;
        join.Text = "Tham gia phòng";
        join.UseVisualStyleBackColor = false;
        join.Click += JoinClick;
        //
        // back
        //
        back.BackColor = Color.FromArgb(49, 39, 93);
        back.BorderColor = Color.FromArgb(101, 89, 158);
        back.FlatStyle = FlatStyle.Flat;
        back.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        back.ForeColor = Color.FromArgb(246, 245, 255);
        back.GradientColor = Color.FromArgb(33, 29, 72);
        back.Location = new Point(25, 260);
        back.Name = "back";
        back.Size = new Size(459, 45);
        back.TabIndex = 6;
        back.Text = "← Quay lại";
        back.UseVisualStyleBackColor = false;
        back.Click += BackClick;
        //
        // shareHint
        //
        shareHint.AutoEllipsis = true;
        shareHint.BackColor = Color.Transparent;
        shareHint.Font = new Font("Segoe UI", 11F);
        shareHint.ForeColor = Color.FromArgb(170, 168, 205);
        shareHint.Location = new Point(330, 592);
        shareHint.Name = "shareHint";
        shareHint.Size = new Size(485, 28);
        shareHint.TabIndex = 9;
        shareHint.Text = "Mã phòng được chia sẻ bởi chủ phòng.";
        shareHint.TextAlign = ContentAlignment.MiddleLeft;
        //
        // JoinRoomForm
        //
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(16, 16, 44);
        ClientSize = new Size(1120, 690);
        Controls.Add(brand);
        Controls.Add(profile);
        Controls.Add(divider);
        Controls.Add(footer);
        Controls.Add(heading);
        Controls.Add(description);
        Controls.Add(joinPanel);
        Controls.Add(shareHint);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(246, 244, 255);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "JoinRoomForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Pentagon - Tìm phòng";
        profile.ResumeLayout(false);
        joinPanel.ResumeLayout(false);
        joinPanel.PerformLayout();
        ResumeLayout(false);
    }
}
