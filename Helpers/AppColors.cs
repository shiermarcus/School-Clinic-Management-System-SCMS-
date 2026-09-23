using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SCMS_WinForms.Helpers;

public static class AppColors
{
    // Primary Palette - Medical Teal
    public static readonly Color Primary = Color.FromArgb(13, 148, 136);          // #0d9488
    public static readonly Color PrimaryDark = Color.FromArgb(15, 118, 110);      // #0f766e
    public static readonly Color PrimaryLight = Color.FromArgb(240, 253, 250);    // #f0fdfa
    public static readonly Color PrimaryBorder = Color.FromArgb(153, 246, 228);   // #99f6e4

    // Sidebar Palette - Deep Slate
    public static readonly Color SidebarBg = Color.FromArgb(15, 23, 42);          // #0f172a
    public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);       // #1e293b
    public static readonly Color SidebarActive = Color.FromArgb(30, 41, 59);      // #1e293b
    public static readonly Color SidebarBorder = Color.FromArgb(51, 65, 85);      // #334155
    public static readonly Color SidebarText = Color.FromArgb(226, 232, 240);     // #e2e8f0
    public static readonly Color SidebarTextMuted = Color.FromArgb(148, 163, 184);// #94a3b8

    // Canvas & Cards
    public static readonly Color BgMain = Color.FromArgb(248, 250, 252);          // #f8fafc
    public static readonly Color Surface = Color.White;
    public static readonly Color CardBorder = Color.FromArgb(226, 232, 240);      // #e2e8f0
    public static readonly Color CardHeaderBg = Color.FromArgb(248, 250, 252);

    // Typography
    public static readonly Color TextMain = Color.FromArgb(15, 23, 42);           // #0f172a
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);       // #64748b
    public static readonly Color TextLight = Color.FromArgb(148, 163, 184);       // #94a3b8

    // Accents
    public static readonly Color Success = Color.FromArgb(16, 185, 129);          // #10b981
    public static readonly Color SuccessLight = Color.FromArgb(209, 250, 229);    // #d1fae5
    public static readonly Color SuccessText = Color.FromArgb(6, 95, 70);

    public static readonly Color Warning = Color.FromArgb(245, 158, 11);          // #f59e0b
    public static readonly Color WarningLight = Color.FromArgb(254, 243, 199);    // #fef3c7
    public static readonly Color WarningText = Color.FromArgb(146, 64, 14);

    public static readonly Color Danger = Color.FromArgb(239, 68, 68);            // #ef4444
    public static readonly Color DangerLight = Color.FromArgb(254, 226, 226);     // #fee2e2
    public static readonly Color DangerText = Color.FromArgb(153, 27, 27);

    public static readonly Color Info = Color.FromArgb(59, 130, 246);             // #3b82f6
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
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(241, 245, 249);
        grid.EnableHeadersVisualStyles = false;
        
        // Header
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 10, 10, 10);
        grid.ColumnHeadersHeight = 44;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        // Rows
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = TextMain;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.25f);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 253, 250);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(13, 148, 136);
        grid.DefaultCellStyle.Padding = new Padding(8, 6, 8, 6);

        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.AlternatingRowsDefaultCellStyle.ForeColor = TextMain;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 253, 250);
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(13, 148, 136);

        grid.RowTemplate.Height = 40;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    private static Icon? _cachedAppIcon;
    private static bool _iconLoaded;

    /// <summary>
    /// Applies the custom application icon (Assets/logo.ico) to the specified form.
    /// </summary>
    public static void ApplyAppIcon(Form form)
    {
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
