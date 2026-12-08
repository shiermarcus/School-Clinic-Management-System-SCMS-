using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SCMS_WinForms.Helpers;

// Profile card (avatar, name, role, arrow) that opens a Sign Out menu
public class ProfileDropdown : Control
{
    private readonly ToolStripDropDown _menu = new() { Padding = Padding.Empty, AutoSize = true };
    private readonly SignOutItem _signOut = new();
    private readonly Font _nameFont = new("Segoe UI", 9f, FontStyle.Bold);
    private readonly Font _roleFont = new("Segoe UI", 8f);
    private string _userName = "";
    private string _role = "";

    public event EventHandler? SignOutClicked;

    public ProfileDropdown()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.Selectable, true);
        TabStop = true;
        Cursor = Cursors.Hand;

        _signOut.Click += (s, e) =>
        {
            _menu.Close();
            SignOutClicked?.Invoke(this, EventArgs.Empty);
        };
        _menu.Items.Add(new ToolStripControlHost(_signOut)
        {
            AutoSize = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        });
    }

    public void SetUser(string name, string role)
    {
        _userName = name;
        _role = role;
        AccessibleName = $"{name}, {role}. Open account menu";
        Invalidate();
    }

    private void OpenMenu()
    {
        var size = new Size(Width, 46);
        _signOut.Size = size;
        _menu.Items[0].Size = size;

        // Rounded popup, same width as the profile card
        using var path = SidebarNavButton.RoundedRect(new Rectangle(Point.Empty, size), 14);
        var old = _menu.Region;
        _menu.Region = new Region(path);
        old?.Dispose();

        _menu.Show(this, new Point(0, -6), ToolStripDropDownDirection.AboveRight);
        _signOut.Focus();
    }

    protected override void OnClick(EventArgs e) { base.OnClick(e); Focus(); OpenMenu(); }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) OpenMenu();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;

        // Corners around the white card use the sidebar color of the current theme
        // (maroon in light mode, charcoal in dark mode), so no red shows in dark mode.
        g.Clear(ThemeManager.IsDark ? ThemeManager.DarkSidebar : AppColors.SidebarBg);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // White rounded card
        using (var card = SidebarNavButton.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 16))
        using (var white = new SolidBrush(Color.White))
            g.FillPath(white, card);

        // Round avatar with the user's initial
        var avatar = new Rectangle(8, (Height - 34) / 2, 34, 34);
        using (var tint = new SolidBrush(AppColors.PrimaryBorder))
            g.FillEllipse(tint, avatar);
        string initial = _userName.Length > 0 ? _userName.Substring(0, 1).ToUpper() : "?";
        TextRenderer.DrawText(g, initial, _nameFont, avatar, AppColors.PrimaryDark,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        var flags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
        int textWidth = Width - 50 - 28;
        TextRenderer.DrawText(g, _userName, _nameFont, new Rectangle(48, Height / 2 - 17, textWidth, 17), AppColors.TextMain, flags);
        TextRenderer.DrawText(g, _role, _roleFont, new Rectangle(48, Height / 2 + 1, textWidth, 16), AppColors.TextMuted, flags);

        // Small down arrow
        int x = Width - 18, y = Height / 2 - 2;
        using var arrow = new SolidBrush(AppColors.TextMain);
        g.FillPolygon(arrow, new[] { new Point(x - 4, y), new Point(x + 4, y), new Point(x, y + 5) });

        if (Focused && ShowFocusCues)
            ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -4, -4));
    }

    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _menu.Dispose(); _nameFont.Dispose(); _roleFont.Dispose(); }
        base.Dispose(disposing);
    }
}

// The red "Sign Out" row inside the popup
internal class SignOutItem : Button
{
    private readonly Font _iconFont = new("Segoe MDL2 Assets", 11f);
    private readonly Font _textFont = new("Segoe UI", 9.5f, FontStyle.Bold);
    private bool _hover;

    public SignOutItem()
    {
        Text = "Sign Out";
        Cursor = Cursors.Hand;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Color.White);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        if (_hover)
        {
            using var path = SidebarNavButton.RoundedRect(new Rectangle(5, 5, Width - 11, Height - 11), 10);
            using var brush = new SolidBrush(AppColors.DangerLight);
            g.FillPath(brush, path);
        }

        var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix;
        TextRenderer.DrawText(g, "\uF3B1", _iconFont, new Rectangle(16, 1, 28, Height), AppColors.Danger, flags);
        TextRenderer.DrawText(g, Text, _textFont, new Rectangle(48, 0, Width - 52, Height), AppColors.Danger, flags);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _iconFont.Dispose(); _textFont.Dispose(); }
        base.Dispose(disposing);
    }
}
