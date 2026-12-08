using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SCMS_WinForms.Helpers;

/// <summary>
/// Drop-in replacement for MessageBox.Show(text, title, buttons, icon) with a nicer look.
/// Usage: ClinicMessage.Show("Patient record has been saved successfully.", "Success",
///                           MessageBoxButtons.OK, MessageBoxIcon.Information);
/// </summary>
public static class ClinicMessage
{
    public static DialogResult Show(string text, string title = "",
        MessageBoxButtons buttons = MessageBoxButtons.OK,
        MessageBoxIcon icon = MessageBoxIcon.None)
    {
        using var dlg = new ClinicMessageDialog(text, title, buttons, icon);
        var owner = Form.ActiveForm;
        return owner != null ? dlg.ShowDialog(owner) : dlg.ShowDialog();
    }
}

internal sealed class ClinicMessageDialog : Form
{
    private enum Kind { Success, Info, Warning, Error, Question }

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    private readonly Kind _kind;
    private readonly Color _accent;
    private readonly Color _border;
    private Rectangle _iconRect;

    public ClinicMessageDialog(string text, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
    {
        _kind = Pick(text, title, icon);
        _accent = _kind switch
        {
            Kind.Success => AppColors.Success,
            Kind.Warning => AppColors.Warning,
            Kind.Error => AppColors.Danger,
            _ => Color.FromArgb(59, 130, 246)
        };

        bool dark = ThemeManager.IsDark;
        Color back = dark ? ThemeManager.DarkPage : Color.White;
        Color footerBack = dark ? ThemeManager.DarkSidebar : AppColors.BgMain;
        Color fore = dark ? ThemeManager.DarkText : AppColors.TextMain;
        _border = dark ? ThemeManager.DarkLine : AppColors.CardBorder;

        const int W = 440, pad = 28, iconSize = 52, footerH = 68;
        int textX = pad + iconSize + 18;
        int textW = W - textX - pad;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        DoubleBuffered = true;
        BackColor = back;
        Font = new Font("Segoe UI", 10f);

        // Heading + message
        string heading = string.IsNullOrWhiteSpace(title) ? DefaultTitle(_kind) : title;
        var headFont = new Font("Segoe UI", 13f, FontStyle.Bold);
        var bodyFont = new Font("Segoe UI", 10.5f);

        var lblHead = new Label
        {
            Text = heading,
            Font = headFont,
            ForeColor = fore,
            BackColor = Color.Transparent,
            AutoSize = false,
            Location = new Point(textX, pad),
            Size = new Size(textW, 28)
        };

        int bodyH = TextRenderer.MeasureText(text, bodyFont, new Size(textW, int.MaxValue),
            TextFormatFlags.WordBreak).Height + 4;

        var lblBody = new Label
        {
            Text = text,
            Font = bodyFont,
            ForeColor = fore,
            BackColor = Color.Transparent,
            AutoSize = false,
            Location = new Point(textX, pad + 34),
            Size = new Size(textW, bodyH)
        };

        int contentH = Math.Max(iconSize, 34 + bodyH);
        _iconRect = new Rectangle(pad, pad, iconSize, iconSize);
        ClientSize = new Size(W, pad + contentH + pad + footerH);

        // Footer with buttons
        var footer = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = footerH,
            BackColor = footerBack
        };

        (string Text, DialogResult Result, bool Primary)[] defs = buttons switch
        {
            MessageBoxButtons.OKCancel => new[] { ("OK", DialogResult.OK, true), ("Cancel", DialogResult.Cancel, false) },
            MessageBoxButtons.YesNo => new[] { ("Yes", DialogResult.Yes, true), ("No", DialogResult.No, false) },
            MessageBoxButtons.YesNoCancel => new[] { ("Yes", DialogResult.Yes, true), ("No", DialogResult.No, false), ("Cancel", DialogResult.Cancel, false) },
            _ => new[] { ("OK", DialogResult.OK, true) }
        };

        const int btnW = 100, btnH = 38, gap = 10;
        int x = W - pad;
        Button? first = null, cancelLike = null;

        for (int i = defs.Length - 1; i >= 0; i--)
        {
            var d = defs[i];
            var btn = new Button
            {
                Text = d.Text,
                DialogResult = d.Result,
                Cursor = Cursors.Hand
            };
            if (d.Primary) AppColors.StylePrimaryButton(btn);
            else AppColors.StyleSecondaryButton(btn);

            btn.Size = new Size(btnW, btnH);
            x -= btnW;
            btn.Location = new Point(x, (footerH - btnH) / 2);
            x -= gap;

            footer.Controls.Add(btn);

            if (i == 0) first = btn;
            if (d.Result == DialogResult.Cancel || d.Result == DialogResult.No || defs.Length == 1)
                cancelLike ??= btn;
        }

        AcceptButton = first;
        CancelButton = cancelLike;

        Controls.Add(lblHead);
        Controls.Add(lblBody);
        Controls.Add(footer);

        // Rounded corners
        using (var path = RoundedRect(new Rectangle(0, 0, Width, Height), 14))
            Region = new Region(path);

        // Drag the dialog by its body
        MouseDown += DragMe;
        lblHead.MouseDown += DragMe;
        lblBody.MouseDown += DragMe;
        footer.MouseDown += DragMe;
    }

    private void DragMe(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, 2, 0);   // WM_NCLBUTTONDOWN, HTCAPTION
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Border
        using (var path = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 14))
        using (var pen = new Pen(_border, 1))
            g.DrawPath(pen, path);

        // Icon: soft ring + solid circle
        using (var ring = new SolidBrush(Color.FromArgb(45, _accent)))
            g.FillEllipse(ring, _iconRect);

        var inner = Rectangle.Inflate(_iconRect, -6, -6);
        using (var solid = new SolidBrush(_accent))
            g.FillEllipse(solid, inner);

        int cx = inner.X + inner.Width / 2;
        int cy = inner.Y + inner.Height / 2;

        using var white = new Pen(Color.White, 3.5f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        switch (_kind)
        {
            case Kind.Success:   // check mark
                g.DrawLines(white, new[]
                {
                    new Point(cx - 9, cy + 1),
                    new Point(cx - 3, cy + 8),
                    new Point(cx + 9, cy - 7)
                });
                break;

            case Kind.Error:     // X
                g.DrawLine(white, cx - 7, cy - 7, cx + 7, cy + 7);
                g.DrawLine(white, cx + 7, cy - 7, cx - 7, cy + 7);
                break;

            default:             // i / ! / ?
                string glyph = _kind == Kind.Warning ? "!" : _kind == Kind.Question ? "?" : "i";
                using (var f = new Font("Segoe UI", 20f, FontStyle.Bold))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var wb = new SolidBrush(Color.White))
                    g.DrawString(glyph, f, wb, inner, sf);
                break;
        }
    }

    private static Kind Pick(string text, string title, MessageBoxIcon icon)
    {
        switch (icon)
        {
            case MessageBoxIcon.Error: return Kind.Error;
            case MessageBoxIcon.Warning: return Kind.Warning;
            case MessageBoxIcon.Question: return Kind.Question;
            case MessageBoxIcon.Information:
                bool success = (title + " " + text).Contains("success", StringComparison.OrdinalIgnoreCase);
                return success ? Kind.Success : Kind.Info;
            default: return Kind.Info;
        }
    }

    private static string DefaultTitle(Kind kind) => kind switch
    {
        Kind.Success => "Success",
        Kind.Warning => "Warning",
        Kind.Error => "Error",
        Kind.Question => "Confirm",
        _ => "Information"
    };

    private static GraphicsPath RoundedRect(Rectangle r, int radius)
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
}
