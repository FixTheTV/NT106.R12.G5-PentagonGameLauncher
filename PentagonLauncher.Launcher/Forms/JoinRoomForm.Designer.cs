#nullable disable
using System.Drawing;
using System.Windows.Forms;
using PentagonLauncher.Launcher.Controls;
namespace PentagonLauncher.Launcher.Forms;

public partial class JoinRoomForm
{
    private PentagonLauncher.Launcher.Controls.CaroLogo logo;
    private Label brand;
    private Label subtitle;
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
    private PentagonLauncher.Launcher.Controls.GlassPanel board;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell0;
    private Label piece0;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell1;
    private Label piece1;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell2;
    private Label piece2;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell3;
    private Label piece3;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell4;
    private Label piece4;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell5;
    private Label piece5;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell6;
    private Label piece6;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell7;
    private Label piece7;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell8;
    private Label piece8;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell9;
    private Label piece9;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell10;
    private Label piece10;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell11;
    private Label piece11;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell12;
    private Label piece12;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell13;
    private Label piece13;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell14;
    private Label piece14;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell15;
    private Label piece15;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell16;
    private Label piece16;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell17;
    private Label piece17;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell18;
    private Label piece18;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell19;
    private Label piece19;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell20;
    private Label piece20;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell21;
    private Label piece21;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell22;
    private Label piece22;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell23;
    private Label piece23;
    private PentagonLauncher.Launcher.Controls.GlassPanel cell24;
    private Label piece24;
    private Label tagline;

    private void InitializeComponent()
    {
        logo = new CaroLogo();
        brand = new Label();
        subtitle = new Label();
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
        board = new GlassPanel();
        cell0 = new GlassPanel();
        piece0 = new Label();
        cell1 = new GlassPanel();
        piece1 = new Label();
        cell2 = new GlassPanel();
        piece2 = new Label();
        cell3 = new GlassPanel();
        piece3 = new Label();
        cell4 = new GlassPanel();
        piece4 = new Label();
        cell5 = new GlassPanel();
        piece5 = new Label();
        cell6 = new GlassPanel();
        piece6 = new Label();
        cell7 = new GlassPanel();
        piece7 = new Label();
        cell8 = new GlassPanel();
        piece8 = new Label();
        cell9 = new GlassPanel();
        piece9 = new Label();
        cell10 = new GlassPanel();
        piece10 = new Label();
        cell11 = new GlassPanel();
        piece11 = new Label();
        cell12 = new GlassPanel();
        piece12 = new Label();
        cell13 = new GlassPanel();
        piece13 = new Label();
        cell14 = new GlassPanel();
        piece14 = new Label();
        cell15 = new GlassPanel();
        piece15 = new Label();
        cell16 = new GlassPanel();
        piece16 = new Label();
        cell17 = new GlassPanel();
        piece17 = new Label();
        cell18 = new GlassPanel();
        piece18 = new Label();
        cell19 = new GlassPanel();
        piece19 = new Label();
        cell20 = new GlassPanel();
        piece20 = new Label();
        cell21 = new GlassPanel();
        piece21 = new Label();
        cell22 = new GlassPanel();
        piece22 = new Label();
        cell23 = new GlassPanel();
        piece23 = new Label();
        cell24 = new GlassPanel();
        piece24 = new Label();
        tagline = new Label();
        profile.SuspendLayout();
        joinPanel.SuspendLayout();
        board.SuspendLayout();
        cell0.SuspendLayout();
        cell1.SuspendLayout();
        cell2.SuspendLayout();
        cell3.SuspendLayout();
        cell4.SuspendLayout();
        cell5.SuspendLayout();
        cell6.SuspendLayout();
        cell7.SuspendLayout();
        cell8.SuspendLayout();
        cell9.SuspendLayout();
        cell10.SuspendLayout();
        cell11.SuspendLayout();
        cell12.SuspendLayout();
        cell13.SuspendLayout();
        cell14.SuspendLayout();
        cell15.SuspendLayout();
        cell16.SuspendLayout();
        cell17.SuspendLayout();
        cell18.SuspendLayout();
        cell19.SuspendLayout();
        cell20.SuspendLayout();
        cell21.SuspendLayout();
        cell22.SuspendLayout();
        cell23.SuspendLayout();
        cell24.SuspendLayout();
        SuspendLayout();
        //
        // logo
        //
        logo.BackColor = Color.Transparent;
        logo.GridColor = Color.FromArgb(103, 109, 206);
        logo.Location = new Point(34, 24);
        logo.MinimumSize = new Size(28, 28);
        logo.Name = "logo";
        logo.OColor = Color.FromArgb(245, 128, 222);
        logo.Size = new Size(64, 64);
        logo.TabIndex = 0;
        logo.XColor = Color.FromArgb(50, 214, 255);
        //
        // brand
        //
        brand.AutoEllipsis = true;
        brand.BackColor = Color.Transparent;
        brand.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        brand.ForeColor = Color.FromArgb(246, 244, 255);
        brand.Location = new Point(114, 19);
        brand.Name = "brand";
        brand.Size = new Size(480, 48);
        brand.TabIndex = 1;
        brand.Text = "Caro Online";
        brand.TextAlign = ContentAlignment.MiddleLeft;
        //
        // subtitle
        //
        subtitle.AutoEllipsis = true;
        subtitle.BackColor = Color.Transparent;
        subtitle.Font = new Font("Segoe UI", 11F);
        subtitle.ForeColor = Color.FromArgb(170, 168, 205);
        subtitle.Location = new Point(116, 70);
        subtitle.Name = "subtitle";
        subtitle.Size = new Size(480, 26);
        subtitle.TabIndex = 2;
        subtitle.Text = "Chơi Caro trực tuyến cùng bạn bè";
        subtitle.TextAlign = ContentAlignment.MiddleLeft;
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
        heading.Location = new Point(34, 112);
        heading.Name = "heading";
        heading.Size = new Size(600, 66);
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
        description.Location = new Point(36, 180);
        description.Name = "description";
        description.Size = new Size(700, 30);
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
        joinPanel.Location = new Point(34, 245);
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
        shareHint.Location = new Point(59, 592);
        shareHint.Name = "shareHint";
        shareHint.Size = new Size(485, 28);
        shareHint.TabIndex = 9;
        shareHint.Text = "Mã phòng được chia sẻ bởi chủ phòng.";
        shareHint.TextAlign = ContentAlignment.MiddleLeft;
        //
        // board
        //
        board.BackColor = Color.FromArgb(27, 27, 66);
        board.BorderColor = Color.FromArgb(96, 85, 143);
        board.Controls.Add(cell0);
        board.Controls.Add(cell1);
        board.Controls.Add(cell2);
        board.Controls.Add(cell3);
        board.Controls.Add(cell4);
        board.Controls.Add(cell5);
        board.Controls.Add(cell6);
        board.Controls.Add(cell7);
        board.Controls.Add(cell8);
        board.Controls.Add(cell9);
        board.Controls.Add(cell10);
        board.Controls.Add(cell11);
        board.Controls.Add(cell12);
        board.Controls.Add(cell13);
        board.Controls.Add(cell14);
        board.Controls.Add(cell15);
        board.Controls.Add(cell16);
        board.Controls.Add(cell17);
        board.Controls.Add(cell18);
        board.Controls.Add(cell19);
        board.Controls.Add(cell20);
        board.Controls.Add(cell21);
        board.Controls.Add(cell22);
        board.Controls.Add(cell23);
        board.Controls.Add(cell24);
        board.GradientColor = Color.FromArgb(27, 27, 66);
        board.Location = new Point(684, 245);
        board.Name = "board";
        board.Padding = new Padding(1);
        board.Size = new Size(295, 295);
        board.TabIndex = 10;
        //
        // cell0
        //
        cell0.BackColor = Color.FromArgb(27, 27, 66);
        cell0.BorderColor = Color.FromArgb(96, 85, 143);
        cell0.Controls.Add(piece0);
        cell0.GradientColor = Color.FromArgb(27, 27, 66);
        cell0.Location = new Point(15, 15);
        cell0.Name = "cell0";
        cell0.Padding = new Padding(1);
        cell0.Size = new Size(49, 49);
        cell0.TabIndex = 0;
        //
        // piece0
        //
        piece0.AutoEllipsis = true;
        piece0.BackColor = Color.Transparent;
        piece0.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece0.ForeColor = Color.FromArgb(255, 105, 180);
        piece0.Location = new Point(0, 0);
        piece0.Name = "piece0";
        piece0.Size = new Size(49, 49);
        piece0.TabIndex = 0;
        piece0.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell1
        //
        cell1.BackColor = Color.FromArgb(27, 27, 66);
        cell1.BorderColor = Color.FromArgb(96, 85, 143);
        cell1.Controls.Add(piece1);
        cell1.GradientColor = Color.FromArgb(27, 27, 66);
        cell1.Location = new Point(69, 15);
        cell1.Name = "cell1";
        cell1.Padding = new Padding(1);
        cell1.Size = new Size(49, 49);
        cell1.TabIndex = 1;
        //
        // piece1
        //
        piece1.AutoEllipsis = true;
        piece1.BackColor = Color.Transparent;
        piece1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece1.ForeColor = Color.FromArgb(64, 217, 255);
        piece1.Location = new Point(0, 0);
        piece1.Name = "piece1";
        piece1.Size = new Size(49, 49);
        piece1.TabIndex = 0;
        piece1.Text = "X";
        piece1.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell2
        //
        cell2.BackColor = Color.FromArgb(27, 27, 66);
        cell2.BorderColor = Color.FromArgb(96, 85, 143);
        cell2.Controls.Add(piece2);
        cell2.GradientColor = Color.FromArgb(27, 27, 66);
        cell2.Location = new Point(123, 15);
        cell2.Name = "cell2";
        cell2.Padding = new Padding(1);
        cell2.Size = new Size(49, 49);
        cell2.TabIndex = 2;
        //
        // piece2
        //
        piece2.AutoEllipsis = true;
        piece2.BackColor = Color.Transparent;
        piece2.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece2.ForeColor = Color.FromArgb(255, 105, 180);
        piece2.Location = new Point(0, 0);
        piece2.Name = "piece2";
        piece2.Size = new Size(49, 49);
        piece2.TabIndex = 0;
        piece2.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell3
        //
        cell3.BackColor = Color.FromArgb(27, 27, 66);
        cell3.BorderColor = Color.FromArgb(96, 85, 143);
        cell3.Controls.Add(piece3);
        cell3.GradientColor = Color.FromArgb(27, 27, 66);
        cell3.Location = new Point(177, 15);
        cell3.Name = "cell3";
        cell3.Padding = new Padding(1);
        cell3.Size = new Size(49, 49);
        cell3.TabIndex = 3;
        //
        // piece3
        //
        piece3.AutoEllipsis = true;
        piece3.BackColor = Color.Transparent;
        piece3.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece3.ForeColor = Color.FromArgb(255, 105, 180);
        piece3.Location = new Point(0, 0);
        piece3.Name = "piece3";
        piece3.Size = new Size(49, 49);
        piece3.TabIndex = 0;
        piece3.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell4
        //
        cell4.BackColor = Color.FromArgb(27, 27, 66);
        cell4.BorderColor = Color.FromArgb(96, 85, 143);
        cell4.Controls.Add(piece4);
        cell4.GradientColor = Color.FromArgb(27, 27, 66);
        cell4.Location = new Point(231, 15);
        cell4.Name = "cell4";
        cell4.Padding = new Padding(1);
        cell4.Size = new Size(49, 49);
        cell4.TabIndex = 4;
        //
        // piece4
        //
        piece4.AutoEllipsis = true;
        piece4.BackColor = Color.Transparent;
        piece4.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece4.ForeColor = Color.FromArgb(255, 105, 180);
        piece4.Location = new Point(0, 0);
        piece4.Name = "piece4";
        piece4.Size = new Size(49, 49);
        piece4.TabIndex = 0;
        piece4.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell5
        //
        cell5.BackColor = Color.FromArgb(27, 27, 66);
        cell5.BorderColor = Color.FromArgb(96, 85, 143);
        cell5.Controls.Add(piece5);
        cell5.GradientColor = Color.FromArgb(27, 27, 66);
        cell5.Location = new Point(15, 69);
        cell5.Name = "cell5";
        cell5.Padding = new Padding(1);
        cell5.Size = new Size(49, 49);
        cell5.TabIndex = 5;
        //
        // piece5
        //
        piece5.AutoEllipsis = true;
        piece5.BackColor = Color.Transparent;
        piece5.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece5.ForeColor = Color.FromArgb(255, 105, 180);
        piece5.Location = new Point(-11, 2);
        piece5.Name = "piece5";
        piece5.Size = new Size(75, 49);
        piece5.TabIndex = 0;
        piece5.Text = "O";
        piece5.TextAlign = ContentAlignment.MiddleCenter;
        piece5.Click += piece5_Click;
        //
        // cell6
        //
        cell6.BackColor = Color.FromArgb(27, 27, 66);
        cell6.BorderColor = Color.FromArgb(96, 85, 143);
        cell6.Controls.Add(piece6);
        cell6.GradientColor = Color.FromArgb(27, 27, 66);
        cell6.Location = new Point(69, 69);
        cell6.Name = "cell6";
        cell6.Padding = new Padding(1);
        cell6.Size = new Size(49, 49);
        cell6.TabIndex = 6;
        //
        // piece6
        //
        piece6.AutoEllipsis = true;
        piece6.BackColor = Color.Transparent;
        piece6.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece6.ForeColor = Color.FromArgb(255, 105, 180);
        piece6.Location = new Point(0, 0);
        piece6.Name = "piece6";
        piece6.Size = new Size(49, 49);
        piece6.TabIndex = 0;
        piece6.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell7
        //
        cell7.BackColor = Color.FromArgb(27, 27, 66);
        cell7.BorderColor = Color.FromArgb(96, 85, 143);
        cell7.Controls.Add(piece7);
        cell7.GradientColor = Color.FromArgb(27, 27, 66);
        cell7.Location = new Point(123, 69);
        cell7.Name = "cell7";
        cell7.Padding = new Padding(1);
        cell7.Size = new Size(49, 49);
        cell7.TabIndex = 7;
        //
        // piece7
        //
        piece7.AutoEllipsis = true;
        piece7.BackColor = Color.Transparent;
        piece7.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece7.ForeColor = Color.FromArgb(64, 217, 255);
        piece7.Location = new Point(0, 0);
        piece7.Name = "piece7";
        piece7.Size = new Size(49, 49);
        piece7.TabIndex = 0;
        piece7.Text = "X";
        piece7.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell8
        //
        cell8.BackColor = Color.FromArgb(27, 27, 66);
        cell8.BorderColor = Color.FromArgb(96, 85, 143);
        cell8.Controls.Add(piece8);
        cell8.GradientColor = Color.FromArgb(27, 27, 66);
        cell8.Location = new Point(177, 69);
        cell8.Name = "cell8";
        cell8.Padding = new Padding(1);
        cell8.Size = new Size(49, 49);
        cell8.TabIndex = 8;
        //
        // piece8
        //
        piece8.AutoEllipsis = true;
        piece8.BackColor = Color.Transparent;
        piece8.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece8.ForeColor = Color.FromArgb(255, 105, 180);
        piece8.Location = new Point(0, 0);
        piece8.Name = "piece8";
        piece8.Size = new Size(49, 49);
        piece8.TabIndex = 0;
        piece8.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell9
        //
        cell9.BackColor = Color.FromArgb(27, 27, 66);
        cell9.BorderColor = Color.FromArgb(96, 85, 143);
        cell9.Controls.Add(piece9);
        cell9.GradientColor = Color.FromArgb(27, 27, 66);
        cell9.Location = new Point(231, 69);
        cell9.Name = "cell9";
        cell9.Padding = new Padding(1);
        cell9.Size = new Size(49, 49);
        cell9.TabIndex = 9;
        //
        // piece9
        //
        piece9.AutoEllipsis = true;
        piece9.BackColor = Color.Transparent;
        piece9.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece9.ForeColor = Color.FromArgb(255, 105, 180);
        piece9.Location = new Point(0, 0);
        piece9.Name = "piece9";
        piece9.Size = new Size(49, 49);
        piece9.TabIndex = 0;
        piece9.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell10
        //
        cell10.BackColor = Color.FromArgb(27, 27, 66);
        cell10.BorderColor = Color.FromArgb(96, 85, 143);
        cell10.Controls.Add(piece10);
        cell10.GradientColor = Color.FromArgb(27, 27, 66);
        cell10.Location = new Point(15, 123);
        cell10.Name = "cell10";
        cell10.Padding = new Padding(1);
        cell10.Size = new Size(49, 49);
        cell10.TabIndex = 10;
        //
        // piece10
        //
        piece10.AutoEllipsis = true;
        piece10.BackColor = Color.Transparent;
        piece10.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece10.ForeColor = Color.FromArgb(255, 105, 180);
        piece10.Location = new Point(0, 0);
        piece10.Name = "piece10";
        piece10.Size = new Size(49, 49);
        piece10.TabIndex = 0;
        piece10.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell11
        //
        cell11.BackColor = Color.FromArgb(27, 27, 66);
        cell11.BorderColor = Color.FromArgb(96, 85, 143);
        cell11.Controls.Add(piece11);
        cell11.GradientColor = Color.FromArgb(27, 27, 66);
        cell11.Location = new Point(69, 123);
        cell11.Name = "cell11";
        cell11.Padding = new Padding(1);
        cell11.Size = new Size(49, 49);
        cell11.TabIndex = 11;
        //
        // piece11
        //
        piece11.AutoEllipsis = true;
        piece11.BackColor = Color.Transparent;
        piece11.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece11.ForeColor = Color.FromArgb(255, 105, 180);
        piece11.Location = new Point(-12, 0);
        piece11.Name = "piece11";
        piece11.Size = new Size(77, 49);
        piece11.TabIndex = 0;
        piece11.Text = "O";
        piece11.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell12
        //
        cell12.BackColor = Color.FromArgb(27, 27, 66);
        cell12.BorderColor = Color.FromArgb(96, 85, 143);
        cell12.Controls.Add(piece12);
        cell12.GradientColor = Color.FromArgb(27, 27, 66);
        cell12.Location = new Point(123, 123);
        cell12.Name = "cell12";
        cell12.Padding = new Padding(1);
        cell12.Size = new Size(49, 49);
        cell12.TabIndex = 12;
        //
        // piece12
        //
        piece12.AutoEllipsis = true;
        piece12.BackColor = Color.Transparent;
        piece12.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece12.ForeColor = Color.FromArgb(255, 105, 180);
        piece12.Location = new Point(0, 0);
        piece12.Name = "piece12";
        piece12.Size = new Size(49, 49);
        piece12.TabIndex = 0;
        piece12.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell13
        //
        cell13.BackColor = Color.FromArgb(27, 27, 66);
        cell13.BorderColor = Color.FromArgb(96, 85, 143);
        cell13.Controls.Add(piece13);
        cell13.GradientColor = Color.FromArgb(27, 27, 66);
        cell13.Location = new Point(177, 123);
        cell13.Name = "cell13";
        cell13.Padding = new Padding(1);
        cell13.Size = new Size(49, 49);
        cell13.TabIndex = 13;
        //
        // piece13
        //
        piece13.AutoEllipsis = true;
        piece13.BackColor = Color.Transparent;
        piece13.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece13.ForeColor = Color.FromArgb(64, 217, 255);
        piece13.Location = new Point(0, 0);
        piece13.Name = "piece13";
        piece13.Size = new Size(49, 49);
        piece13.TabIndex = 0;
        piece13.Text = "X";
        piece13.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell14
        //
        cell14.BackColor = Color.FromArgb(27, 27, 66);
        cell14.BorderColor = Color.FromArgb(96, 85, 143);
        cell14.Controls.Add(piece14);
        cell14.GradientColor = Color.FromArgb(27, 27, 66);
        cell14.Location = new Point(231, 123);
        cell14.Name = "cell14";
        cell14.Padding = new Padding(1);
        cell14.Size = new Size(49, 49);
        cell14.TabIndex = 14;
        //
        // piece14
        //
        piece14.AutoEllipsis = true;
        piece14.BackColor = Color.Transparent;
        piece14.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece14.ForeColor = Color.FromArgb(255, 105, 180);
        piece14.Location = new Point(0, 0);
        piece14.Name = "piece14";
        piece14.Size = new Size(49, 49);
        piece14.TabIndex = 0;
        piece14.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell15
        //
        cell15.BackColor = Color.FromArgb(27, 27, 66);
        cell15.BorderColor = Color.FromArgb(96, 85, 143);
        cell15.Controls.Add(piece15);
        cell15.GradientColor = Color.FromArgb(27, 27, 66);
        cell15.Location = new Point(15, 177);
        cell15.Name = "cell15";
        cell15.Padding = new Padding(1);
        cell15.Size = new Size(49, 49);
        cell15.TabIndex = 15;
        //
        // piece15
        //
        piece15.AutoEllipsis = true;
        piece15.BackColor = Color.Transparent;
        piece15.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece15.ForeColor = Color.FromArgb(255, 105, 180);
        piece15.Location = new Point(0, 0);
        piece15.Name = "piece15";
        piece15.Size = new Size(49, 49);
        piece15.TabIndex = 0;
        piece15.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell16
        //
        cell16.BackColor = Color.FromArgb(27, 27, 66);
        cell16.BorderColor = Color.FromArgb(96, 85, 143);
        cell16.Controls.Add(piece16);
        cell16.GradientColor = Color.FromArgb(27, 27, 66);
        cell16.Location = new Point(69, 177);
        cell16.Name = "cell16";
        cell16.Padding = new Padding(1);
        cell16.Size = new Size(49, 49);
        cell16.TabIndex = 16;
        //
        // piece16
        //
        piece16.AutoEllipsis = true;
        piece16.BackColor = Color.Transparent;
        piece16.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece16.ForeColor = Color.FromArgb(255, 105, 180);
        piece16.Location = new Point(0, 0);
        piece16.Name = "piece16";
        piece16.Size = new Size(49, 49);
        piece16.TabIndex = 0;
        piece16.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell17
        //
        cell17.BackColor = Color.FromArgb(27, 27, 66);
        cell17.BorderColor = Color.FromArgb(96, 85, 143);
        cell17.Controls.Add(piece17);
        cell17.GradientColor = Color.FromArgb(27, 27, 66);
        cell17.Location = new Point(123, 177);
        cell17.Name = "cell17";
        cell17.Padding = new Padding(1);
        cell17.Size = new Size(49, 49);
        cell17.TabIndex = 17;
        //
        // piece17
        //
        piece17.AutoEllipsis = true;
        piece17.BackColor = Color.Transparent;
        piece17.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece17.ForeColor = Color.FromArgb(255, 105, 180);
        piece17.Location = new Point(0, 0);
        piece17.Name = "piece17";
        piece17.Size = new Size(57, 49);
        piece17.TabIndex = 0;
        piece17.Text = "O";
        piece17.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell18
        //
        cell18.BackColor = Color.FromArgb(27, 27, 66);
        cell18.BorderColor = Color.FromArgb(96, 85, 143);
        cell18.Controls.Add(piece18);
        cell18.GradientColor = Color.FromArgb(27, 27, 66);
        cell18.Location = new Point(177, 177);
        cell18.Name = "cell18";
        cell18.Padding = new Padding(1);
        cell18.Size = new Size(49, 49);
        cell18.TabIndex = 18;
        //
        // piece18
        //
        piece18.AutoEllipsis = true;
        piece18.BackColor = Color.Transparent;
        piece18.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece18.ForeColor = Color.FromArgb(255, 105, 180);
        piece18.Location = new Point(0, 0);
        piece18.Name = "piece18";
        piece18.Size = new Size(49, 49);
        piece18.TabIndex = 0;
        piece18.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell19
        //
        cell19.BackColor = Color.FromArgb(27, 27, 66);
        cell19.BorderColor = Color.FromArgb(96, 85, 143);
        cell19.Controls.Add(piece19);
        cell19.GradientColor = Color.FromArgb(27, 27, 66);
        cell19.Location = new Point(231, 177);
        cell19.Name = "cell19";
        cell19.Padding = new Padding(1);
        cell19.Size = new Size(49, 49);
        cell19.TabIndex = 19;
        //
        // piece19
        //
        piece19.AutoEllipsis = true;
        piece19.BackColor = Color.Transparent;
        piece19.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece19.ForeColor = Color.FromArgb(64, 217, 255);
        piece19.Location = new Point(0, 0);
        piece19.Name = "piece19";
        piece19.Size = new Size(49, 49);
        piece19.TabIndex = 0;
        piece19.Text = "X";
        piece19.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell20
        //
        cell20.BackColor = Color.FromArgb(27, 27, 66);
        cell20.BorderColor = Color.FromArgb(96, 85, 143);
        cell20.Controls.Add(piece20);
        cell20.GradientColor = Color.FromArgb(27, 27, 66);
        cell20.Location = new Point(15, 231);
        cell20.Name = "cell20";
        cell20.Padding = new Padding(1);
        cell20.Size = new Size(49, 49);
        cell20.TabIndex = 20;
        //
        // piece20
        //
        piece20.AutoEllipsis = true;
        piece20.BackColor = Color.Transparent;
        piece20.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece20.ForeColor = Color.FromArgb(255, 105, 180);
        piece20.Location = new Point(0, 0);
        piece20.Name = "piece20";
        piece20.Size = new Size(49, 49);
        piece20.TabIndex = 0;
        piece20.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell21
        //
        cell21.BackColor = Color.FromArgb(27, 27, 66);
        cell21.BorderColor = Color.FromArgb(96, 85, 143);
        cell21.Controls.Add(piece21);
        cell21.GradientColor = Color.FromArgb(27, 27, 66);
        cell21.Location = new Point(69, 231);
        cell21.Name = "cell21";
        cell21.Padding = new Padding(1);
        cell21.Size = new Size(49, 49);
        cell21.TabIndex = 21;
        //
        // piece21
        //
        piece21.AutoEllipsis = true;
        piece21.BackColor = Color.Transparent;
        piece21.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece21.ForeColor = Color.FromArgb(255, 105, 180);
        piece21.Location = new Point(0, 0);
        piece21.Name = "piece21";
        piece21.Size = new Size(49, 49);
        piece21.TabIndex = 0;
        piece21.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell22
        //
        cell22.BackColor = Color.FromArgb(27, 27, 66);
        cell22.BorderColor = Color.FromArgb(96, 85, 143);
        cell22.Controls.Add(piece22);
        cell22.GradientColor = Color.FromArgb(27, 27, 66);
        cell22.Location = new Point(123, 231);
        cell22.Name = "cell22";
        cell22.Padding = new Padding(1);
        cell22.Size = new Size(49, 49);
        cell22.TabIndex = 22;
        //
        // piece22
        //
        piece22.AutoEllipsis = true;
        piece22.BackColor = Color.Transparent;
        piece22.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece22.ForeColor = Color.FromArgb(255, 105, 180);
        piece22.Location = new Point(0, 0);
        piece22.Name = "piece22";
        piece22.Size = new Size(49, 49);
        piece22.TabIndex = 0;
        piece22.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell23
        //
        cell23.BackColor = Color.FromArgb(27, 27, 66);
        cell23.BorderColor = Color.FromArgb(96, 85, 143);
        cell23.Controls.Add(piece23);
        cell23.GradientColor = Color.FromArgb(27, 27, 66);
        cell23.Location = new Point(177, 231);
        cell23.Name = "cell23";
        cell23.Padding = new Padding(1);
        cell23.Size = new Size(49, 49);
        cell23.TabIndex = 23;
        //
        // piece23
        //
        piece23.AutoEllipsis = true;
        piece23.BackColor = Color.Transparent;
        piece23.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece23.ForeColor = Color.FromArgb(255, 105, 180);
        piece23.Location = new Point(-5, 0);
        piece23.Name = "piece23";
        piece23.Size = new Size(66, 49);
        piece23.TabIndex = 0;
        piece23.Text = "O";
        piece23.TextAlign = ContentAlignment.MiddleCenter;
        //
        // cell24
        //
        cell24.BackColor = Color.FromArgb(27, 27, 66);
        cell24.BorderColor = Color.FromArgb(96, 85, 143);
        cell24.Controls.Add(piece24);
        cell24.GradientColor = Color.FromArgb(27, 27, 66);
        cell24.Location = new Point(231, 231);
        cell24.Name = "cell24";
        cell24.Padding = new Padding(1);
        cell24.Size = new Size(49, 49);
        cell24.TabIndex = 24;
        //
        // piece24
        //
        piece24.AutoEllipsis = true;
        piece24.BackColor = Color.Transparent;
        piece24.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        piece24.ForeColor = Color.FromArgb(255, 105, 180);
        piece24.Location = new Point(0, 0);
        piece24.Name = "piece24";
        piece24.Size = new Size(49, 49);
        piece24.TabIndex = 0;
        piece24.TextAlign = ContentAlignment.MiddleCenter;
        //
        // tagline
        //
        tagline.AutoEllipsis = true;
        tagline.BackColor = Color.Transparent;
        tagline.Font = new Font("Segoe UI", 12F);
        tagline.ForeColor = Color.FromArgb(64, 217, 255);
        tagline.Location = new Point(590, 565);
        tagline.Name = "tagline";
        tagline.Size = new Size(485, 36);
        tagline.TabIndex = 11;
        tagline.Text = "THÁCH ĐẤU  •  KẾT NỐI  •  THĂNG HẠNG";
        tagline.TextAlign = ContentAlignment.MiddleCenter;
        //
        // JoinRoomForm
        //
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(16, 16, 44);
        ClientSize = new Size(1120, 690);
        Controls.Add(logo);
        Controls.Add(brand);
        Controls.Add(subtitle);
        Controls.Add(profile);
        Controls.Add(divider);
        Controls.Add(footer);
        Controls.Add(heading);
        Controls.Add(description);
        Controls.Add(joinPanel);
        Controls.Add(shareHint);
        Controls.Add(board);
        Controls.Add(tagline);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(246, 244, 255);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "JoinRoomForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Caro Online - Tìm phòng";
        profile.ResumeLayout(false);
        joinPanel.ResumeLayout(false);
        joinPanel.PerformLayout();
        board.ResumeLayout(false);
        cell0.ResumeLayout(false);
        cell1.ResumeLayout(false);
        cell2.ResumeLayout(false);
        cell3.ResumeLayout(false);
        cell4.ResumeLayout(false);
        cell5.ResumeLayout(false);
        cell6.ResumeLayout(false);
        cell7.ResumeLayout(false);
        cell8.ResumeLayout(false);
        cell9.ResumeLayout(false);
        cell10.ResumeLayout(false);
        cell11.ResumeLayout(false);
        cell12.ResumeLayout(false);
        cell13.ResumeLayout(false);
        cell14.ResumeLayout(false);
        cell15.ResumeLayout(false);
        cell16.ResumeLayout(false);
        cell17.ResumeLayout(false);
        cell18.ResumeLayout(false);
        cell19.ResumeLayout(false);
        cell20.ResumeLayout(false);
        cell21.ResumeLayout(false);
        cell22.ResumeLayout(false);
        cell23.ResumeLayout(false);
        cell24.ResumeLayout(false);
        ResumeLayout(false);
    }
}
