using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SCMS_WinForms.Helpers;

// Sidebar item: rounded button + thin outline icon + label
// Normal = maroon button, hover = lighter maroon, selected (clicked) = white button with maroon text
public class SidebarNavButton : Button
{
    // Sidebar colors follow the theme: maroon in light mode, charcoal in dark mode
    private static Color SidebarFill => ThemeManager.IsDark ? ThemeManager.DarkSidebar : AppColors.SidebarBg;
    private static Color ButtonMaroon => SidebarFill;                                                                   // same color as the sidebar
    private static Color ButtonMaroonHover => ThemeManager.IsDark ? ThemeManager.DarkSidebarHover : AppColors.SidebarHover;        // hover
    private static Color ButtonMaroonPressed => ThemeManager.IsDark ? ThemeManager.DarkSidebarPressed : AppColors.SidebarActive;   // mouse down
    private static readonly Color ActiveFillPressed = Color.FromArgb(240, 232, 235); // #f0e8eb - mouse down on selected

    // Normal labels use 11.5pt. Long labels (like "Medical Supply Inventory") use the smaller size.
    private const float NormalTextSize = 11.5f;
    private const float LongTextSize = 9.5f;
    private const int LongLabelLength = 20;

    private readonly string _icon;
    private readonly Font _iconFont = new("Segoe MDL2 Assets", 14f);
    private readonly Font _textFont;
    private bool _hover;
    private bool _pressed;
    private bool _active;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsActive
    {
        get => _active;
        set { _active = value; Invalidate(); }
    }

    public SidebarNavButton(string icon, string label)
    {
        _icon = icon;
        Text = label;
        _textFont = new Font("Segoe UI", label.Length > LongLabelLength ? LongTextSize : NormalTextSize);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        UseMnemonic = false;
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _pressed = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(SidebarFill);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Inset by 1px so the edges are not clipped
        var shape = new Rectangle(1, 1, Width - 3, Height - 3);

        Color fill;
        Color iconColor;
        Color textColor;

        if (_active)
        {
            // Selected page: white button, maroon icon and label
            fill = _pressed ? ActiveFillPressed : Color.White;
            iconColor = AppColors.Primary;
            textColor = AppColors.Primary;
        }
        else
        {
            // Normal page: maroon button, light icon and label
            fill = _pressed ? ButtonMaroonPressed : _hover ? ButtonMaroonHover : ButtonMaroon;
            iconColor = AppColors.SidebarText;
            textColor = AppColors.SidebarText;
        }

        using (var path = RoundedRect(shape, 10))
        using (var brush = new SolidBrush(fill))
            g.FillPath(brush, path);

        var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix;

        TextRenderer.DrawText(g, _icon, _iconFont, new Rectangle(12, 1, 30, Height), iconColor, flags);
        TextRenderer.DrawText(g, Text, _textFont, new Rectangle(48, 0, Width - 52, Height), textColor,
            flags | TextFormatFlags.EndEllipsis);

        if (Focused && ShowFocusCues)
            ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -4, -4));
    }

    public static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _iconFont.Dispose(); _textFont.Dispose(); }
        base.Dispose(disposing);
    }
}
