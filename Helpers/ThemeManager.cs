using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace SCMS_WinForms.Helpers;

/// <summary>
/// Light / dark mode.
/// Light mode = your normal AppColors (nothing is changed).
/// Dark mode  = every control on a page is recolored after the page is built.
/// The choice is saved in %AppData%\SCMS\theme.txt.
/// </summary>
public static class ThemeManager
{
    public static bool IsDark { get; private set; }

    public static readonly Color DarkPage = Color.FromArgb(18, 18, 22);
    public static readonly Color DarkCard = Color.FromArgb(30, 30, 36);
    public static readonly Color DarkLine = Color.FromArgb(55, 55, 64);
    public static readonly Color DarkText = Color.FromArgb(235, 235, 240);
    public static readonly Color DarkMuted = Color.FromArgb(160, 165, 175);

    // Sidebar in dark mode (the maroon sidebar becomes a dark charcoal)
    public static readonly Color DarkSidebar = Color.FromArgb(26, 26, 32);
    public static readonly Color DarkSidebarHover = Color.FromArgb(42, 42, 52);
    public static readonly Color DarkSidebarPressed = Color.FromArgb(52, 52, 64);

    private static readonly ConditionalWeakTable<DataGridView, object> HookedGrids = new();

    private static string SettingsFile => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SCMS", "theme.txt");

    // ---------- save / load ----------

    public static void Load()
    {
        try
        {
            if (File.Exists(SettingsFile))
                IsDark = File.ReadAllText(SettingsFile).Trim().Equals("dark", StringComparison.OrdinalIgnoreCase);
        }
        catch { }
    }

    public static void Toggle()
    {
        IsDark = !IsDark;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)!);
            File.WriteAllText(SettingsFile, IsDark ? "dark" : "light");
        }
        catch { }
    }

    // ---------- apply ----------

    /// <summary>
    /// Call on a freshly built page or dialog. Does nothing in light mode.
    /// Put Tag = "nodark" on any control you want to skip.
    /// </summary>
    public static void Apply(Control root)
    {
        if (!IsDark || root == null) return;
        ApplyRecursive(root);
    }

    private static void ApplyRecursive(Control c)
    {
        if ((c.Tag as string) == "nodark") return;

        if (c is DataGridView grid)
        {
            StyleGrid(grid);
            return;
        }

        if (c is PictureBox) return;

        // Search bars: the app paints a white rounded box and puts a text box (and a
        // magnifier icon) on top of it. Those parts must stay white, or a black patch shows.
        // (Found before this control is recolored, while its children still have their light colors.)
        var keep = FindSearchParts(c);

        c.BackColor = DarkBack(c.BackColor);
        c.ForeColor = DarkFore(c.ForeColor);

        foreach (Control child in c.Controls)
        {
            if (keep.Contains(child)) continue;
            ApplyRecursive(child);
        }
    }

    private static HashSet<Control> FindSearchParts(Control parent)
    {
        var keep = new HashSet<Control>();

        foreach (Control child in parent.Controls)
            if (IsSearchBox(child)) keep.Add(child);

        if (keep.Count == 0) return keep;

        // The magnifier icon: a small light-colored label / picture / panel next to the search box
        foreach (Control child in parent.Controls)
        {
            if (child is TextBox || keep.Contains(child)) continue;
            bool smallIcon = child.Width <= 48 && child.Height <= 48;
            bool lightBack = child.BackColor.A == 255 && DarkBack(child.BackColor) != child.BackColor;
            bool kind = child is Label || child is PictureBox || child is Panel;
            if (smallIcon && lightBack && kind) keep.Add(child);
        }

        return keep;
    }

    private static bool IsSearchBox(Control c)
    {
        if (c is not TextBox tb) return false;
        if (tb.BorderStyle == BorderStyle.None) return true;   // text box sitting inside a painted box
        string n = tb.Name ?? "";
        return n.IndexOf("search", StringComparison.OrdinalIgnoreCase) >= 0
            || n.IndexOf("find", StringComparison.OrdinalIgnoreCase) >= 0
            || n.IndexOf("filter", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static void StyleGrid(DataGridView g)
    {
        g.BackgroundColor = DarkCard;
        g.GridColor = DarkLine;
        g.EnableHeadersVisualStyles = false;

        MapStyle(g.DefaultCellStyle, DarkCard, DarkText);
        MapStyle(g.ColumnHeadersDefaultCellStyle, DarkPage, DarkText);
        MapStyle(g.RowHeadersDefaultCellStyle, DarkPage, DarkText);
        MapStyle(g.AlternatingRowsDefaultCellStyle, null, null);

        // Rows are added later with their own colors (e.g. low-stock pink/yellow),
        // so every cell is also recolored just before it is drawn.
        if (!HookedGrids.TryGetValue(g, out _))
        {
            HookedGrids.Add(g, new object());
            g.CellFormatting += Grid_CellFormatting;
        }
    }

    private static void MapStyle(DataGridViewCellStyle s, Color? defaultBack, Color? defaultFore)
    {
        if (s.BackColor.IsEmpty) { if (defaultBack.HasValue) s.BackColor = defaultBack.Value; }
        else s.BackColor = DarkBack(s.BackColor);

        if (s.ForeColor.IsEmpty) { if (defaultFore.HasValue) s.ForeColor = defaultFore.Value; }
        else s.ForeColor = DarkFore(s.ForeColor);

        if (!s.SelectionBackColor.IsEmpty) s.SelectionBackColor = DarkBack(s.SelectionBackColor);
        if (!s.SelectionForeColor.IsEmpty) s.SelectionForeColor = DarkFore(s.SelectionForeColor);
    }

    private static void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (!IsDark || e.CellStyle == null) return;
        var s = e.CellStyle;
        if (!s.BackColor.IsEmpty) s.BackColor = DarkBack(s.BackColor);
        if (!s.ForeColor.IsEmpty) s.ForeColor = DarkFore(s.ForeColor);
    }

    // ---------- color mapping (safe to run more than once) ----------

    /// <summary>Light backgrounds become dark. Dark/saturated accents (buttons, sidebar) are kept.</summary>
    public static Color DarkBack(Color c)
    {
        if (c.A < 255) return c;                      // transparent stays transparent
        double lum = Lum(c);
        if (lum < 0.8) return c;                      // already dark or an accent color

        int max = Math.Max(c.R, Math.Max(c.G, c.B));
        int min = Math.Min(c.R, Math.Min(c.G, c.B));

        if (max - min < 16)                           // white / off-white / light gray
            return lum > 0.995 ? DarkCard : DarkPage;

        // light tinted colors (pink and yellow alert rows): keep the hue, make it dark
        return Color.FromArgb((int)(c.R * 0.3), (int)(c.G * 0.3), (int)(c.B * 0.3));
    }

    /// <summary>Dark text becomes light. Light text (on buttons, sidebar) is kept.</summary>
    public static Color DarkFore(Color c)
    {
        if (c.A < 255) return c;
        double lum = Lum(c);
        int max = Math.Max(c.R, Math.Max(c.G, c.B));
        int min = Math.Min(c.R, Math.Min(c.G, c.B));

        if (max - min < 45)                           // black / dark gray / slate text
        {
            if (lum < 0.3) return DarkText;
            if (lum < 0.6) return DarkMuted;
            return c;
        }

        if (lum < 0.35)                               // dark colored text (maroon, red): lighten
            return Color.FromArgb(
                c.R + (int)((255 - c.R) * 0.4),
                c.G + (int)((255 - c.G) * 0.4),
                c.B + (int)((255 - c.B) * 0.4));

        return c;
    }

    private static double Lum(Color c) => (0.2126 * c.R + 0.7152 * c.G + 0.0722 * c.B) / 255.0;
}
