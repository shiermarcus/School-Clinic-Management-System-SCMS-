using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SCMS_WinForms.Helpers;

public static class AppColors
{
    // Primary Palette - City College of Tagaytay Crimson Maroon & Gold
    public static readonly Color Primary = Color.FromArgb(158, 27, 52);          // #9e1b34 - Crimson (buttons, accents)
    public static readonly Color PrimaryDark = Color.FromArgb(127, 18, 40);      // #7f1228 - Dark Crimson
    public static readonly Color PrimaryLight = Color.FromArgb(253, 242, 245);    // #fdf2f5 - Soft Rose Tint
    public static readonly Color PrimaryBorder = Color.FromArgb(248, 208, 218);   // #f8d0da - Soft Rose Border

    // Gold Accent Palette (from Logo Ribbon & Laurel)
    public static readonly Color Gold = Color.FromArgb(217, 140, 0);             // #d98c00 - Warm Gold Accent
    public static readonly Color GoldDark = Color.FromArgb(180, 115, 0);         // #b47300 - Deep Gold
    public static readonly Color GoldLight = Color.FromArgb(254, 249, 195);       // #fef9c3 - Soft Gold Tint

    // Sidebar Palette - Deep Burgundy
    public static readonly Color SidebarBg = Color.FromArgb(38, 10, 16);      // #260a10 - Very dark maroon
    public static readonly Color SidebarHover = Color.FromArgb(60, 16, 26);   // #3c101a - Hover
    public static readonly Color SidebarActive = Color.FromArgb(72, 20, 32);  // #481420 - Mouse down
    public static readonly Color SidebarBorder = Color.FromArgb(76, 30, 40);  // #4c1e28 - Divider
    public static readonly Color SidebarText = Color.FromArgb(250, 244, 246);     // #faf4f6 - Off-white
    public static readonly Color SidebarTextMuted = Color.FromArgb(205, 176, 186);  // #cdb0ba - Muted Rose

    // Canvas & Cards
    public static readonly Color BgMain = Color.FromArgb(248, 249, 251);          // #f8f9fb - Soft cool-white canvas
    public static readonly Color Surface = Color.White;                           // #ffffff - Cards & tables
    public static readonly Color CardBorder = Color.FromArgb(230, 233, 238);      // #e6e9ee
    public static readonly Color CardHeaderBg = Color.FromArgb(249, 250, 252);
    public static readonly Color RowDivider = Color.FromArgb(238, 241, 245);      // #eef1f5 - Thin line between table rows
    public static readonly Color RowSelected = Color.FromArgb(240, 242, 245);     // #f0f2f5 - Selected table row (a darker white)

    // Typography
    public static readonly Color TextMain = Color.FromArgb(20, 20, 30);           // #14141e - Near-black
    public static readonly Color TextMuted = Color.FromArgb(100, 112, 130);       // #647082 - Slate Gray
    public static readonly Color TextLight = Color.FromArgb(148, 158, 175);       // #949eaf

    // Accents
    public static readonly Color Success = Color.FromArgb(22, 128, 80);           // #168050 - Deep Green (Pharmacy button)
    public static readonly Color SuccessLight = Color.FromArgb(220, 252, 231);    // #dcfce7
    public static readonly Color SuccessText = Color.FromArgb(21, 101, 52);

    public static readonly Color Warning = Color.FromArgb(217, 119, 6);           // #d97706
    public static readonly Color WarningLight = Color.FromArgb(254, 243, 199);    // #fef3c7
    public static readonly Color WarningText = Color.FromArgb(146, 64, 14);

    public static readonly Color Danger = Color.FromArgb(220, 38, 38);            // #dc2626
    public static readonly Color DangerLight = Color.FromArgb(254, 226, 226);     // #fee2e2
    public static readonly Color DangerText = Color.FromArgb(153, 27, 27);

    public static readonly Color Info = Color.FromArgb(37, 99, 235);              // #2563eb
    public static readonly Color InfoLight = Color.FromArgb(219, 234, 254);
    public static readonly Color InfoText = Color.FromArgb(30, 64, 175);

    // Modern Typography
    public static readonly Font HeaderFont = new Font("Segoe UI Semibold", 17f, FontStyle.Bold);
    public static readonly Font SubHeaderFont = new Font("Segoe UI Semibold", 12f, FontStyle.Bold);
    public static readonly Font TitleFont = new Font("Segoe UI", 10f, FontStyle.Bold);
    public static readonly Font BodyFont = new Font("Segoe UI", 9.5f, FontStyle.Regular);
    public static readonly Font BodyBoldFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font SmallFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);

    public static void StylePrimaryButton(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = Primary;
        btn.ForeColor = Color.White;
        btn.Font = BodyBoldFont;
        btn.Cursor = Cursors.Hand;
        btn.Height = 36;
        btn.Padding = new Padding(12, 0, 12, 0);
        RoundButton(btn);
    }

    public static void StyleSuccessButton(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = Success;
        btn.ForeColor = Color.White;
        btn.Font = BodyBoldFont;
        btn.Cursor = Cursors.Hand;
        btn.Height = 36;
        btn.Padding = new Padding(12, 0, 12, 0);
        RoundButton(btn);
    }

    public static void StyleDangerButton(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.BackColor = Danger;
        btn.ForeColor = Color.White;
        btn.Font = BodyBoldFont;
        btn.Cursor = Cursors.Hand;
        btn.Height = 36;
        btn.Padding = new Padding(12, 0, 12, 0);
        RoundButton(btn);
    }

    public static void StyleSecondaryButton(Button btn)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = CardBorder;
        btn.FlatAppearance.BorderSize = 1;
        btn.BackColor = Color.White;
        btn.ForeColor = TextMain;
        btn.Font = BodyFont;
        btn.Cursor = Cursors.Hand;
        btn.Height = 36;
        btn.Padding = new Padding(10, 0, 10, 0);
        RoundButton(btn);
    }

    // Remembers rounded buttons so events are not attached twice
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Button, object> _roundedButtons = new();

    public static void RoundButton(Button btn)
    {
        bool hasBorder = btn.FlatStyle == FlatStyle.Flat && btn.FlatAppearance.BorderSize > 0;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;   // The square border is replaced by a rounded one

        if (_roundedButtons.TryGetValue(btn, out _)) return;
        _roundedButtons.Add(btn, new object());
        RoundControl(btn, 8, hasBorder);
    }

    /// <summary>
    /// Rounds every button inside a form or view (sidebar items already draw their own shape).
    /// </summary>
    public static void RoundButtons(Control root)
    {
        foreach (Control child in root.Controls)
        {
            if (child is Button btn && child is not SidebarNavButton)
                RoundButton(btn);
            else
                RoundButtons(child);
        }
    }

    /// <summary>
    /// Repaints white panels and cards with the Surface color. Input boxes and buttons stay as they are.
    /// </summary>
    public static void RecolorWhiteAreas(Control root)
    {
        foreach (Control child in root.Controls)
        {
            bool isArea = child is Panel || child is Label || child is GroupBox || child is UserControl;
            // The white panel around a table stays white
            bool holdsTable = child.Controls.OfType<DataGridView>().Any();

            if (isArea && !holdsTable && child.BackColor.ToArgb() == Color.White.ToArgb())
                child.BackColor = Surface;

            RecolorWhiteAreas(child);
        }
    }

    /// <summary>
    /// Makes a page's title bigger and hides the small description line under it.
    /// The title is the largest label near the top of the page; the subtitle is any smaller
    /// label sitting just below it, lined up with its left edge.
    /// </summary>
    public static void StylePageHeader(Control view)
    {
        var labels = new List<(Label Label, int Left, int Top)>();
        CollectLabels(view, view, labels);

        var title = labels
            .Where(x => x.Label.Visible && x.Top < 100 && x.Label.Font.Size >= 12f)
            .OrderByDescending(x => x.Label.Font.Size)
            .ThenBy(x => x.Top)
            .Cast<(Label Label, int Left, int Top)?>()
            .FirstOrDefault();
        if (title == null) return;

        var t = title.Value;

        // Hide the description under the title (positions are read before the title grows)
        foreach (var x in labels)
        {
            if (ReferenceEquals(x.Label, t.Label)) continue;
            bool below = x.Top > t.Top && x.Top < t.Top + 80;
            bool aligned = Math.Abs(x.Left - t.Left) <= 60;
            if (below && aligned && x.Label.Font.Size < t.Label.Font.Size)
                x.Label.Visible = false;
        }

        // Bigger title
        t.Label.AutoSize = true;
        t.Label.Font = new Font("Segoe UI Semibold", 22f, FontStyle.Bold);
        t.Label.ForeColor = TextMain;

        // Make sure a docked header strip is tall enough for the bigger text
        if (t.Label.Parent is Panel strip && strip != view && strip.Dock == DockStyle.Top)
            strip.Height = Math.Max(strip.Height, t.Label.Top + t.Label.PreferredHeight + 16);
    }

    private static void CollectLabels(Control root, Control view, List<(Label Label, int Left, int Top)> list)
    {
        foreach (Control c in root.Controls)
        {
            if (c is Label l)
            {
                int x = 0, y = 0;
                for (Control? p = l; p != null && p != view; p = p.Parent)
                {
                    x += p.Left;
                    y += p.Top;
                }
                list.Add((l, x, y));
            }
            CollectLabels(c, view, list);
        }
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.None;   // Row dividers are drawn in PaintRowBackground
        grid.GridColor = RowDivider;
        grid.EnableHeadersVisualStyles = false;

        // Header: small, gray, uppercase labels on a light band
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = CardHeaderBg;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = CardHeaderBg;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextMuted;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(16, 0, 16, 0);
        grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        // Header text in capitals (-= first so it is never attached twice)
        grid.CellFormatting -= FormatHeaderText;
        grid.CellFormatting += FormatHeaderText;

        // Rows: flat white with a thin divider, no zebra stripes
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = TextMain;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
        grid.DefaultCellStyle.SelectionBackColor = RowSelected;
        grid.DefaultCellStyle.SelectionForeColor = TextMain;
        grid.DefaultCellStyle.Padding = new Padding(16, 6, 16, 6);

        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
        grid.AlternatingRowsDefaultCellStyle.ForeColor = TextMain;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = RowSelected;
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextMain;

        grid.RowTemplate.Height = 56;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // Flat rows with dividers (-= first so it is never attached twice)
        grid.CellPainting -= PaintRoundedRow;
        grid.CellPainting += PaintRoundedRow;

        // If the grid fills a background panel, make that panel the rounded white card
        if (grid.Parent is Panel card && grid.Dock == DockStyle.Fill)
        {
            card.BackColor = Color.White;
            card.Padding = new Padding(1);
            RoundControl(card, 16, drawBorder: true);
            RoundControl(grid, 15, drawBorder: false);
        }
        else
        {
            RoundControl(grid, 14, drawBorder: true);
        }
    }

    private static void FormatHeaderText(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex == -1 && e.Value is string text)
        {
            e.Value = text.ToUpperInvariant();
            e.FormattingApplied = true;
        }
    }

    private static void PaintRoundedRow(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (sender is not DataGridView grid || e.RowIndex < 0 || e.Graphics == null || e.CellStyle == null) return;

        PaintRowBackground(grid, e);
        e.PaintContent(e.CellBounds);
        e.Handled = true;
    }

    /// <summary>
    /// Draws one cell's background: flat fill, thin bottom divider, and a rounded badge for status cells.
    /// Use it in custom CellPainting handlers.
    /// </summary>
    public static void PaintRowBackground(DataGridView grid, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Graphics == null || e.CellStyle == null) return;

        bool selected = (e.State & DataGridViewElementStates.Selected) != 0;
        Color fill = selected ? e.CellStyle.SelectionBackColor : e.CellStyle.BackColor;

        // Status cells (In Stock, Low Stock, Expired) get their own rounded badge
        var gridRow = grid.Rows[e.RowIndex];
        Color normal = gridRow.DefaultCellStyle.BackColor;
        if (normal.IsEmpty && e.RowIndex % 2 == 1) normal = grid.AlternatingRowsDefaultCellStyle.BackColor;
        if (normal.IsEmpty) normal = grid.DefaultCellStyle.BackColor;

        Color badge = e.CellStyle.BackColor;
        bool isBadge = badge.ToArgb() != normal.ToArgb() &&
            (badge.ToArgb() == SuccessLight.ToArgb() || badge.ToArgb() == WarningLight.ToArgb() ||
             badge.ToArgb() == DangerLight.ToArgb() || badge.ToArgb() == InfoLight.ToArgb());

        if (isBadge)
        {
            fill = selected ? grid.DefaultCellStyle.SelectionBackColor : normal;
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;   // Keep the status text color
        }

        // Rows with their own color (expired = red, low stock = yellow, ...) are drawn as rounded colored bars
        bool tinted = normal.ToArgb() != grid.DefaultCellStyle.BackColor.ToArgb() &&
                      normal.ToArgb() != grid.AlternatingRowsDefaultCellStyle.BackColor.ToArgb();

        var state = e.Graphics.Save();
        e.Graphics.SetClip(e.CellBounds);

        if (tinted)
        {
            // Shape of the whole row, with a small gap around it
            Rectangle row = grid.GetRowDisplayRectangle(e.RowIndex, false);
            row = new Rectangle(row.X + 4, row.Y + 3, row.Width - 9, row.Height - 6);

            const int d = 20;   // Corner diameter: bigger = rounder
            using var rowPath = new GraphicsPath();
            rowPath.AddArc(row.X, row.Y, d, d, 180, 90);
            rowPath.AddArc(row.Right - d, row.Y, d, d, 270, 90);
            rowPath.AddArc(row.Right - d, row.Bottom - d, d, d, 0, 90);
            rowPath.AddArc(row.X, row.Bottom - d, d, d, 90, 90);
            rowPath.CloseFigure();

            // Each cell draws only its own slice of the rounded row
            using (var background = new SolidBrush(grid.BackgroundColor))
                e.Graphics.FillRectangle(background, e.CellBounds);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(fill))
                e.Graphics.FillPath(brush, rowPath);
        }
        else
        {
            // Flat cell background
            using (var brush = new SolidBrush(fill))
                e.Graphics.FillRectangle(brush, e.CellBounds);

            // Thin divider under the row
            using (var pen = new Pen(RowDivider, 1))
                e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
        }

        if (isBadge)
        {
            // Pill sized to the text, like the status chips in the dashboard
            string text = e.FormattedValue?.ToString() ?? "";
            var font = e.CellStyle.Font ?? grid.Font;
            var textSize = TextRenderer.MeasureText(text, font);

            int pillH = 24;
            int pillW = Math.Min(textSize.Width + 22, e.CellBounds.Width - 8);
            int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2;

            bool centered = e.CellStyle.Alignment is DataGridViewContentAlignment.MiddleCenter
                or DataGridViewContentAlignment.TopCenter or DataGridViewContentAlignment.BottomCenter;
            int pillX = centered
                ? e.CellBounds.X + (e.CellBounds.Width - pillW) / 2
                : e.CellBounds.X + Math.Max(0, e.CellStyle.Padding.Left - 11);

            var pill = new Rectangle(pillX, pillY, pillW, pillH);
            if (pill.Width > pillH)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var pillPath = new GraphicsPath();
                pillPath.AddArc(pill.X, pill.Y, pillH, pillH, 90, 180);
                pillPath.AddArc(pill.Right - pillH, pill.Y, pillH, pillH, 270, 180);
                pillPath.CloseFigure();
                using var pillBrush = new SolidBrush(badge);
                e.Graphics.FillPath(pillBrush, pillPath);
            }
        }
        e.Graphics.Restore(state);
    }

    /// <summary>
    /// Rounds a control's corners and optionally draws a border around it.
    /// </summary>
    public static void RoundControl(Control control, int radius, bool drawBorder)
    {
        bool TooSmall() => control.Width <= radius * 2 || control.Height <= radius * 2;

        GraphicsPath CreatePath()
        {
            int d = radius * 2;
            int w = control.Width - 1, h = control.Height - 1;
            var path = new GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(w - d, 0, d, d, 270, 90);
            path.AddArc(w - d, h - d, d, d, 0, 90);
            path.AddArc(0, h - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        void Clip()
        {
            if (TooSmall()) return;
            using var path = CreatePath();
            var old = control.Region;
            control.Region = new Region(path);
            old?.Dispose();
            control.Invalidate();
        }

        control.Resize += (s, e) => Clip();
        if (drawBorder)
        {
            control.Paint += (s, e) =>
            {
                if (TooSmall()) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CreatePath();
                using var pen = new Pen(CardBorder, 1);
                e.Graphics.DrawPath(pen, path);
            };
        }
        Clip();
    }

    private static Icon? _cachedAppIcon;
    private static bool _iconLoaded;

    /// <summary>
    /// Applies the custom application icon (Assets/logo.ico) to the specified form.
    /// </summary>
    public static void ApplyAppIcon(Form form)
    {
        // Also round the buttons and restyle the drop-downs on every form that calls this
        form.Load += (s, e) =>
        {
            RoundButtons(form);
            ComboBoxStyler.ApplyAll(form);
        };

        if (!_iconLoaded)
        {
            _iconLoaded = true;
            try
            {
                var iconPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.ico");
                var pngPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo-web.png");
                if (System.IO.File.Exists(iconPath))
                {
                    _cachedAppIcon = new Icon(iconPath);
                }
                else if (System.IO.File.Exists(pngPath))
                {
                    using var bmp = new Bitmap(pngPath);
                    _cachedAppIcon = Icon.FromHandle(new Bitmap(bmp, 32, 32).GetHicon());
                }
            }
            catch
            {
                // Fallback gracefully if icon cannot be loaded
            }
        }

        if (_cachedAppIcon != null)
        {
            form.Icon = _cachedAppIcon;
        }
    }
}

// ============================================================================
// Shared UI helpers (moved here): RoundedBox, SearchBoxStyler, RoundedLabel
// ============================================================================

// Rounded white panel with a thin border; hosts the search TextBox
internal class RoundedBox : Panel
{
    public int Radius { get; set; } = 8;
    public Color BorderColor { get; set; } = Color.FromArgb(229, 231, 235);
    public Color FillColor { get; set; } = Color.White;

    public RoundedBox()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        int d = Radius * 2;

        using var path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();

        using var fill = new SolidBrush(FillColor);
        using var pen = new Pen(BorderColor, 1);
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(pen, path);
    }
}

/// <summary>
/// One place that styles every page's search bar so they all look and line up the same:
/// rounded white box, same width/height/row as the dropdown beside it,
/// starting at the table's left edge, with the dropdown 10px to its right.
/// </summary>
internal static class SearchBoxStyler
{
    private const int MinWidth = 220;   // search box and dropdown are never narrower than this
    private const int Gap = 10;         // space between the search box and the dropdown

    public static void Apply(TextBox search, Control reference, string placeholder,
                             Control gridCard, bool removeOldIcons = true)
    {
        Control parent = search.Parent!;
        Control refParent = reference.Parent!;
        Rectangle original = search.Bounds;

        // Some pages had a "🔍" typed into the box as text: use a placeholder instead
        if (search.Text.Contains("🔍")) search.Text = string.Empty;
        search.PlaceholderText = placeholder;

        // Remove old magnifier icons sitting on top of the box (we draw our own)
        if (removeOldIcons)
        {
            var oldIcons = parent.Controls.Cast<Control>()
                .Where(c => c != search && c != reference
                            && (c is PictureBox || c is Label)
                            && c.Width <= 40 && c.Height <= 40
                            && original.IntersectsWith(c.Bounds))
                .ToList();
            foreach (var c in oldIcons)
            {
                parent.Controls.Remove(c);
                c.Dispose();
            }
        }

        int widthBefore = reference.Width;
        if (reference.Width < MinWidth) reference.Width = MinWidth;
        int widthGrow = reference.Width - widthBefore;   // neighbours must make room for this too

        var host = new RoundedBox
        {
            BorderColor = AppColors.CardBorder,
            BackColor = parent.BackColor,
            Anchor = AnchorStyles.Top | AnchorStyles.Left
        };

        int index = parent.Controls.GetChildIndex(search);
        parent.Controls.Add(host);
        parent.Controls.SetChildIndex(host, index);
        parent.Controls.Remove(search);
        host.Controls.Add(search);

        // Magnifier drawn in code, so no image file is needed
        var icon = new Panel { Size = new Size(16, 16), BackColor = Color.White };
        icon.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(107, 114, 128), 1.6f) { EndCap = LineCap.Round };
            e.Graphics.DrawEllipse(pen, 1, 1, 9, 9);
            e.Graphics.DrawLine(pen, 9, 9, 14, 14);
        };
        host.Controls.Add(icon);

        search.BorderStyle = BorderStyle.None;
        search.BackColor = Color.White;
        search.Font = reference.Font;
        search.Anchor = AnchorStyles.Left | AnchorStyles.Right;

        // Keeps the box exactly the size/row of the dropdown, even after the form finishes laying out
        void Sync()
        {
            Rectangle r = ToParent(parent, reference);
            if (host.Top != r.Top || host.Height != r.Height || host.Width != r.Width)
                host.SetBounds(host.Left, r.Top, r.Width, r.Height);

            int textWidth = host.Width - 40;
            if (search.Left != 32 || search.Width != textWidth)
            {
                search.Left = 32;
                search.Width = textWidth;
            }
            int textTop = (host.Height - search.PreferredHeight) / 2;
            if (search.Top != textTop) search.Top = textTop;

            var iconPos = new Point(10, (host.Height - icon.Height) / 2);
            if (icon.Location != iconPos) icon.Location = iconPos;
        }

        // Start at the table's left edge, same row/size as the dropdown
        host.Left = ToParent(parent, gridCard).Left;
        Sync();

        // Dropdown moves to the right of the search box; any other dropdown/control after it on the
        // same row moves too, so nothing overlaps (including room for the dropdown's extra width)
        int refLeft = reference.Left;
        int targetLeft = refParent.PointToClient(parent.PointToScreen(new Point(host.Right + Gap, 0))).X;
        int delta = targetLeft - refLeft;

        var neighbours = refParent.Controls.Cast<Control>()
            .Where(c => c != host && c != reference
                        && c.Bottom > reference.Top && c.Top < reference.Bottom
                        && c.Left >= refLeft && (c.Anchor & AnchorStyles.Right) == 0)
            .ToList();

        reference.Left += delta;
        foreach (var c in neighbours)
            c.Left += delta + widthGrow;

        // Always leave a visible gap between the dropdown and the next control
        if (neighbours.Count > 0)
        {
            int minLeft = neighbours.Min(c => c.Left);
            int needed = reference.Right + Gap - minLeft;
            if (needed > 0)
                foreach (var c in neighbours) c.Left += needed;
        }

        reference.SizeChanged += (s, e) => Sync();
        reference.LocationChanged += (s, e) => Sync();
        parent.Layout += (s, e) => Sync();
        host.HandleCreated += (s, e) => Sync();
        host.VisibleChanged += (s, e) => Sync();

        // Highlight the border while typing
        search.Enter += (s, e) => { host.BorderColor = Color.FromArgb(122, 15, 31); host.Invalidate(); };
        search.Leave += (s, e) => { host.BorderColor = AppColors.CardBorder; host.Invalidate(); };
        host.Click += (s, e) => search.Focus();
    }

    // Bounds of control c expressed in the coordinates of 'parent'
    private static Rectangle ToParent(Control parent, Control c)
    {
        if (c.Parent == parent) return c.Bounds;
        return parent.RectangleToClient(c.Parent!.RectangleToScreen(c.Bounds));
    }
}

/// <summary>
/// The "Total: N item(s)" badge: rounded corners, slightly larger text.
/// It resizes itself to fit its text and keeps its right edge in place if it is right-anchored.
/// </summary>
internal class RoundedLabel : Label
{
    public int Radius { get; set; } = 8;
    public Color FillColor { get; set; } = Color.FromArgb(254, 242, 242);
    public int PadX { get; set; } = 16;
    public int PadY { get; set; } = 7;

    private bool _fitting;

    public RoundedLabel()
    {
        SetStyle(ControlStyles.UserPaint
               | ControlStyles.AllPaintingInWmPaint
               | ControlStyles.OptimizedDoubleBuffer
               | ControlStyles.ResizeRedraw
               | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        AutoSize = false;
    }

    /// <summary>Replaces an existing label with a rounded one (same place, color and anchor, text ~1.5pt larger).</summary>
    public static RoundedLabel Upgrade(Label old)
    {
        Control? parent = old.Parent;
        bool hasFill = !old.BackColor.IsEmpty && old.BackColor.A > 0 && old.BackColor != Color.Transparent;

        var lbl = new RoundedLabel
        {
            Name = old.Name,
            Anchor = old.Anchor,
            Dock = old.Dock,
            TabIndex = old.TabIndex,
            Visible = old.Visible,
            ForeColor = old.ForeColor,
            Font = new Font(old.Font.FontFamily, old.Font.Size + 1.5f, old.Font.Style),
            Location = old.Location,
            Size = old.Size
        };
        if (hasFill) lbl.FillColor = old.BackColor;
        lbl.Text = old.Text;   // also sizes the badge to the text

        if (parent != null)
        {
            int index = parent.Controls.GetChildIndex(old);
            parent.Controls.Add(lbl);
            parent.Controls.SetChildIndex(lbl, index);
            parent.Controls.Remove(old);
        }
        old.Dispose();
        return lbl;
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        FitToText();
        Invalidate();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        FitToText();
        Invalidate();
    }

    private void FitToText()
    {
        if (_fitting || Dock != DockStyle.None || string.IsNullOrEmpty(Text)) return;

        Size textSize = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue),
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        int w = textSize.Width + 2 * PadX;
        int h = textSize.Height + 2 * PadY;
        if (w == Width && h == Height) return;

        _fitting = true;
        int right = Left + Width;
        int midY = Top + Height / 2;
        bool growLeft = (Anchor & AnchorStyles.Right) != 0 && (Anchor & AnchorStyles.Left) == 0;

        Width = w;
        Height = h;
        Top = midY - h / 2;
        if (growLeft) Left = right - w;
        _fitting = false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        int d = Math.Min(Radius * 2, Math.Min(rect.Width, rect.Height));

        using var path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();

        using var fill = new SolidBrush(FillColor);
        e.Graphics.FillPath(fill, path);

        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }
}
