namespace PentagonLauncher.Launcher.Forms;

// Shared behavior for the fixed-layout designer screens.
internal static class FormExperience
{
    private static readonly Lazy<Icon?> AppIcon = new(() => Icon.ExtractAssociatedIcon(Application.ExecutablePath));

    public static void Apply(Form form)
    {
        if (AppIcon.Value is { } icon) form.Icon = icon;
        Configure(form);
        form.Load += (_, _) =>
        {
            var work = Screen.FromControl(form).WorkingArea;
            if (form.Width > work.Width || form.Height > work.Height)
            {
                form.AutoScrollMinSize = form.ClientSize;
                form.AutoScroll = true;
                form.Size = new Size(Math.Min(form.Width, work.Width), Math.Min(form.Height, work.Height));
                form.Location = new Point(work.Left + (work.Width - form.Width) / 2,
                    work.Top + (work.Height - form.Height) / 2);
            }
        };
    }

    private static void Configure(Control parent)
    {
        int index = 0;
        foreach (Control child in parent.Controls.Cast<Control>().OrderBy(c => c.Top).ThenBy(c => c.Left))
        {
            child.TabIndex = index++;
            if (child is TextBox text)
            {
                text.AccessibleName ??= string.IsNullOrWhiteSpace(text.PlaceholderText)
                    ? text.Name.Replace("txt", "") : text.PlaceholderText;
                if (text.UseSystemPasswordChar)
                {
                    var menu = new ContextMenuStrip();
                    var toggle = new ToolStripMenuItem("Hiện mật khẩu") { CheckOnClick = true };
                    toggle.CheckedChanged += (_, _) => text.UseSystemPasswordChar = !toggle.Checked;
                    menu.Items.Add(toggle);
                    menu.Items.Add("Dán", null, (_, _) => text.Paste());
                    text.ContextMenuStrip = menu;
                    text.Disposed += (_, _) => menu.Dispose();
                    text.Leave += (_, _) => toggle.Checked = false;
                }
            }
            Configure(child);
        }
    }
}
