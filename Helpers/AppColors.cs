using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SCMS_WinForms.Helpers;

public static class AppColors
{
    // Primary Palette - City College of Tagaytay Crimson Maroon & Gold
    public static readonly Color Primary = Color.FromArgb(136, 14, 30);          // #880e1e - Deep Maroon
    public static readonly Color PrimaryDark = Color.FromArgb(105, 10, 22);      // #690a16 - Dark Maroon
    public static readonly Color PrimaryLight = Color.FromArgb(254, 242, 242);    // #fef2f2 - Soft Rose/Maroon Tint
    public static readonly Color PrimaryBorder = Color.FromArgb(254, 202, 202);   // #fecaca - Soft Maroon Border

    // Gold Accent Palette (from Logo Ribbon & Laurel)
    public static readonly Color Gold = Color.FromArgb(217, 140, 0);             // #d98c00 - Warm Gold Accent
    public static readonly Color GoldDark = Color.FromArgb(180, 115, 0);         // #b47300 - Deep Gold
    public static readonly Color GoldLight = Color.FromArgb(254, 249, 195);       // #fef9c3 - Soft Gold Tint

    // Sidebar Palette - Elegant Maroon Navy / Deep Burgundy Charcoal
    public static readonly Color SidebarBg = Color.FromArgb(36, 12, 18);          // #240c12 - Deep Burgundy Black
    public static readonly Color SidebarHover = Color.FromArgb(58, 20, 30);       // #3a141e - Subtle Wine Hover
    public static readonly Color SidebarActive = Color.FromArgb(74, 24, 38);      // #4a1826 - Selected Nav Wine
    public static readonly Color SidebarBorder = Color.FromArgb(88, 30, 46);      // #581e2e - Wine Border
    public static readonly Color SidebarText = Color.FromArgb(248, 240, 242);     // #f8f0f2 - Off-white
    public static readonly Color SidebarTextMuted = Color.FromArgb(200, 170, 178);// #c8aab2 - Muted Rose Grey

    // Canvas & Cards
    public static readonly Color BgMain = Color.FromArgb(250, 248, 249);          // #faf8f9 - Crisp subtle warm tinted canvas
    public static readonly Color Surface = Color.White;
    public static readonly Color CardBorder = Color.FromArgb(232, 225, 228);      // #e8e1e4
    public static readonly Color CardHeaderBg = Color.FromArgb(250, 248, 249);

    // Typography
    public static readonly Color TextMain = Color.FromArgb(26, 10, 15);           // #1a0a0f - Deep Charcoal Maroon
    public static readonly Color TextMuted = Color.FromArgb(112, 90, 98);         // #705a62 - Muted Neutral
    public static readonly Color TextLight = Color.FromArgb(160, 140, 148);       // #a08c94

    // Accents
    public static readonly Color Success = Color.FromArgb(16, 185, 129);          // #10b981
    public static readonly Color SuccessLight = Color.FromArgb(209, 250, 229);    // #d1fae5
    public static readonly Color SuccessText = Color.FromArgb(6, 95, 70);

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
        grid.DefaultCellStyle.SelectionBackColor = PrimaryLight;
        grid.DefaultCellStyle.SelectionForeColor = Primary;
        grid.DefaultCellStyle.Padding = new Padding(8, 6, 8, 6);

        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 250, 251);
        grid.AlternatingRowsDefaultCellStyle.ForeColor = TextMain;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = PrimaryLight;
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Primary;

        grid.RowTemplate.Height = 48;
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
