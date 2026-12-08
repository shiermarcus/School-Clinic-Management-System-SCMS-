using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace SCMS_WinForms.Helpers;

// Gives every drop-down the rounded, flat look (white box, thin border, chevron, rose hover row).
// Works on the existing ComboBox controls, so no Designer changes and no field changes are needed.
public static class ComboBoxStyler
{
    public const int ListItemHeight = 28;
    private const int WM_PAINT = 0x000F;

    private static readonly ConditionalWeakTable<ComboBox, Skin> _skins = new();

    /// <summary>Styles every drop-down inside a form or view.</summary>
    public static void ApplyAll(Control root)
    {
        foreach (Control child in root.Controls)
        {
            if (child is ComboBox cb)
                Apply(cb);
            else
                ApplyAll(child);
        }
    }

    public static void Apply(ComboBox cb)
    {
        if (cb is ModernComboBox) return;                          // Already draws itself
        if (cb.DropDownStyle != ComboBoxStyle.DropDownList) return; // Editable boxes keep their normal look
        if (_skins.TryGetValue(cb, out _)) return;                 // Never style twice

        cb.FlatStyle = FlatStyle.Flat;
        cb.DrawMode = DrawMode.OwnerDrawFixed;
        cb.ItemHeight = ListItemHeight;
        cb.IntegralHeight = false;
        cb.DrawItem += (s, e) => DrawItem(cb, e);

        var skin = new Skin(cb);
        _skins.Add(cb, skin);

        cb.MouseEnter += (s, e) => { skin.Hover = true; cb.Invalidate(); };
        cb.MouseLeave += (s, e) => { skin.Hover = false; cb.Invalidate(); };
        cb.DropDownClosed += (s, e) => cb.Invalidate();
        cb.HandleCreated += (s, e) => skin.AssignHandle(cb.Handle);
        cb.HandleDestroyed += (s, e) => skin.ReleaseHandle();
        if (cb.IsHandleCreated) skin.AssignHandle(cb.Handle);
    }

    /// <summary>One row of the open list.</summary>
    public static void DrawItem(ComboBox cb, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;

        bool inList = (e.State & DrawItemState.ComboBoxEdit) == 0;
        bool highlighted = inList && (e.State & DrawItemState.Selected) != 0;
        var g = e.Graphics;

        using (var bg = new SolidBrush(highlighted ? AppColors.PrimaryLight : Color.White))
            g.FillRectangle(bg, e.Bounds);

        string text = cb.GetItemText(cb.Items[e.Index]);
        var rect = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 16, e.Bounds.Height);
        TextRenderer.DrawText(g, text, cb.Font, rect, highlighted ? AppColors.Primary : AppColors.TextMain,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    /// <summary>The closed box.</summary>
    public static void PaintBox(ComboBox cb, Graphics g, bool hover)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(cb.Parent?.BackColor ?? Color.White);

        bool enabled = cb.Enabled;
        var box = new Rectangle(0, 0, cb.Width - 1, cb.Height - 1);
        using var path = SidebarNavButton.RoundedRect(box, 9);

        using (var fill = new SolidBrush(enabled ? Color.White : AppColors.CardHeaderBg))
            g.FillPath(fill, path);

        Color border = !enabled ? AppColors.CardBorder
                     : (cb.DroppedDown || cb.Focused) ? AppColors.Primary
                     : hover ? AppColors.TextLight
                     : AppColors.CardBorder;
        using (var pen = new Pen(border, 1f))
            g.DrawPath(pen, path);

        TextRenderer.DrawText(g, cb.Text, cb.Font, new Rectangle(14, 0, cb.Width - 44, cb.Height),
            enabled ? AppColors.TextMain : AppColors.TextLight,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        // Chevron
        int cx = cb.Width - 20, cy = cb.Height / 2;
        using var arrow = new Pen(cb.DroppedDown ? AppColors.Primary : AppColors.TextMuted, 1.8f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        g.DrawLines(arrow, new[]
        {
            new Point(cx - 4, cy - 2),
            new Point(cx, cy + 2),
            new Point(cx + 4, cy - 2)
        });
    }

    // Paints over the native control after it draws itself
    private sealed class Skin : NativeWindow
    {
        private readonly ComboBox _cb;
        public bool Hover;

        public Skin(ComboBox cb) { _cb = cb; }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_PAINT && _cb.Width > 20 && _cb.Height > 20)
            {
                using var g = Graphics.FromHwnd(Handle);
                PaintBox(_cb, g, Hover);
            }
        }
    }
}
