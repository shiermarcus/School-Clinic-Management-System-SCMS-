using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using SCMS_WinForms.Data;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class MainForm : Form
{
    private readonly ClinicDatabase _db;
    private readonly ClinicService _service;
    private UserAccount _currentUser;

    private readonly Dictionary<string, SidebarNavButton> _navButtons = new();
    private readonly Dictionary<string, UserControl> _views = new();
    private string _currentTab = "Dashboard";
    private readonly ProfileDropdown _profileDropdown = new();
    private DateTime _loginTime = DateTime.Now;   // the greeting depends on when the user logged in

    // Light / dark mode toggle
    private Label? _themeToggle;
    private readonly ToolTip _themeTip = new();

    public MainForm() : this(null, null, null)
    {
    }

    public MainForm(ClinicDatabase? db = null, ClinicService? service = null, UserAccount? currentUser = null)
    {
        ThemeManager.Load();   // remembered light/dark choice

        _db = db ?? new ClinicDatabase();
        _service = service ?? new ClinicService(_db);
        _currentUser = currentUser ?? new UserAccount { FullName = "Administrator", Role = "Admin", Username = "admin" };
        ClinicSession.CurrentUser = _currentUser;

        InitializeComponent();
        ConfigureRuntime();
        NavigateTo("Dashboard");
        Shown += (s, e) => ClearGridSelections(pnlContent);   // First screen on startup
    }

    private void ConfigureRuntime()
    {
        this.BackColor = AppColors.BgMain;
        this.Font = AppColors.BodyFont;
        AppColors.ApplyAppIcon(this);

        ApplySidebarTheme();
        pnlContent.BackColor = AppColors.BgMain;

        // Brand separator
        pnlBrand.Paint += (s, e) =>
        {
            using var pen = new Pen(ThemeManager.IsDark ? ThemeManager.DarkLine : AppColors.SidebarBorder, 1);
            e.Graphics.DrawLine(pen, 15, pnlBrand.Height - 1, pnlBrand.Width - 15, pnlBrand.Height - 1);
        };

        // Brand logo
        var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo-web.png");
        if (File.Exists(logoPath))
        {
            try
            {
                picLogo.Image = Image.FromFile(logoPath);
            }
            catch { }
        }
        else
        {
            picLogo.BackColor = AppColors.Primary;
            picLogo.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var font = new Font("Segoe UI", 16f, FontStyle.Bold);
                using var brush = new SolidBrush(Color.White);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString("+", font, brush, new RectangleF(0, 0, picLogo.Width, picLogo.Height), sf);
            };
        }

        // Sun / moon button in the brand area
        SetupThemeToggle();

        // Profile dropdown replaces the old labels and Sign Out button
        SetupProfileDropdown();
        UpdateUserProfile();

        // Flat, full-height sidebar
        pnlSidebar.Resize += (s, e) => RoundSidebar();
        RoundSidebar();
        pnlNav.AutoScroll = true;

        CreateNavButtons(pnlNav);

        pnlBrand.SendToBack();
        pnlProfile.SendToBack();
        pnlLogout.SendToBack();
        pnlNav.BringToFront();

        pnlSidebar.SendToBack();
        pnlContent.BringToFront();

        // No title bar: custom minimize / maximize / close buttons and drag area
        SetupWindowChrome();

        // Preload views
        _views["Dashboard"] = new DashboardControl(_service, NavigateTo, _currentUser);
        _views["Patients"] = new PatientsForm(_service);
        _views["Visits"] = new VisitsForm(_service, _currentUser);
        _views["Inventory"] = new InventoryForm(_service);
        _views["Transactions"] = new TransactionsForm(_service);
        _views["Reports"] = new ReportsForm(_service);
        _views["Users"] = new UsersForm(_service);

        ApplyTheme();
    }

    // ---------- light / dark mode ----------

    private void SetupThemeToggle()
    {
        _themeToggle = new Label
        {
            Font = new Font("Segoe MDL2 Assets", 14f),
            ForeColor = AppColors.SidebarTextMuted,
            BackColor = Color.Transparent,
            Size = new Size(32, 32),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        _themeToggle.Location = new Point(pnlBrand.Width - 44, Math.Max((pnlBrand.Height - 32) / 2, 4));
        _themeToggle.Click += (s, e) => ToggleTheme();
        _themeTip.SetToolTip(_themeToggle, "Switch light / dark mode");

        pnlBrand.Controls.Add(_themeToggle);
        _themeToggle.BringToFront();
    }

    private void ApplyTheme()
    {
        var page = ThemeManager.IsDark ? ThemeManager.DarkPage : AppColors.BgMain;
        this.BackColor = page;
        pnlContent.BackColor = page;

        // Sun while dark (click for light), moon while light (click for dark)
        if (_themeToggle != null)
            _themeToggle.Text = ThemeManager.IsDark ? "\uE706" : "\uE708";

        ApplySidebarTheme();
        ApplyWindowChromeTheme();
    }

    // ---------- sidebar color (maroon in light mode, charcoal in dark mode) ----------

    private static Color SidebarColor => ThemeManager.IsDark ? ThemeManager.DarkSidebar : AppColors.SidebarBg;

    private void ApplySidebarTheme()
    {
        var c = SidebarColor;
        pnlSidebar.BackColor = c;
        pnlBrand.BackColor = c;
        pnlProfile.BackColor = c;
        pnlLogout.BackColor = c;
        pnlNav.BackColor = c;

        // Labels / logo that were given the old sidebar color
        foreach (Control child in pnlBrand.Controls)
        {
            if (child == _themeToggle) continue;
            if (child is Label && child.BackColor.A == 255) child.BackColor = c;
            if (child is PictureBox pic && pic.Image != null) pic.BackColor = c;
        }

        pnlBrand.Invalidate();   // redraw the separator line
        _profileDropdown.Invalidate();   // redraw its corners in the new sidebar color
    }

    // ---------- borderless window (no title bar) ----------

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    private const int WM_NCLBUTTONDOWN = 0xA1;
    private const int HTCAPTION = 2;

    private Panel? _dragBar;
    private Label? _btnMin;
    private Label? _btnMax;
    private Label? _btnClose;

    private void SetupWindowChrome()
    {
        FormBorderStyle = FormBorderStyle.None;                 // hides the title bar
        MaximizedBounds = Screen.FromControl(this).WorkingArea; // maximize without covering the taskbar

        const int btnW = 46, btnH = 32;

        // Thin strip along the top that you can drag to move the window (double-click = maximize)
        _dragBar = new Panel
        {
            Location = new Point(pnlSidebar.Right, 0),
            Size = new Size(Math.Max(ClientSize.Width - pnlSidebar.Right - btnW * 3, 10), 20),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        _dragBar.MouseDown += DragWindow;
        Controls.Add(_dragBar);

        Label MakeButton(string glyph, int slotFromRight, Action onClick)
        {
            var b = new Label
            {
                Text = glyph,
                Font = new Font("Segoe MDL2 Assets", 9.5f),
                Size = new Size(btnW, btnH),
                Location = new Point(ClientSize.Width - btnW * slotFromRight, 0),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            b.Click += (s, e) => onClick();
            Controls.Add(b);
            return b;
        }

        _btnMin = MakeButton("\uE921", 3, () => WindowState = FormWindowState.Minimized);
        _btnMax = MakeButton("\uE922", 2, ToggleMaximize);
        _btnClose = MakeButton("\uE8BB", 1, Close);

        foreach (var b in new[] { _btnMin, _btnMax, _btnClose })
        {
            var btn = b;
            btn.MouseEnter += (s, e) => PaintChromeButton(btn, true);
            btn.MouseLeave += (s, e) => PaintChromeButton(btn, false);
        }

        // Drag the window by the logo / brand area too
        pnlBrand.MouseDown += DragWindow;
        foreach (Control c in pnlBrand.Controls)
            if (c != _themeToggle) c.MouseDown += DragWindow;

        Resize += (s, e) => UpdateMaximizeGlyph();

        _dragBar.BringToFront();
        _btnMin.BringToFront();
        _btnMax.BringToFront();
        _btnClose.BringToFront();
    }

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;

        if (e.Clicks == 2)
        {
            ToggleMaximize();
            return;
        }

        ReleaseCapture();
        SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
    }

    private void ToggleMaximize()
    {
        MaximizedBounds = Screen.FromControl(this).WorkingArea;
        WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
        UpdateMaximizeGlyph();
    }

    private void UpdateMaximizeGlyph()
    {
        if (_btnMax != null)
            _btnMax.Text = WindowState == FormWindowState.Maximized ? "\uE923" : "\uE922";   // restore / maximize
    }

    private void PaintChromeButton(Label btn, bool hover)
    {
        Color page = ThemeManager.IsDark ? ThemeManager.DarkPage : AppColors.BgMain;
        Color text = ThemeManager.IsDark ? ThemeManager.DarkText : AppColors.TextMain;

        if (hover && btn == _btnClose)
        {
            btn.BackColor = Color.FromArgb(232, 17, 35);
            btn.ForeColor = Color.White;
        }
        else if (hover)
        {
            btn.BackColor = ThemeManager.IsDark ? Color.FromArgb(48, 48, 56) : Color.FromArgb(229, 231, 235);
            btn.ForeColor = text;
        }
        else
        {
            btn.BackColor = page;
            btn.ForeColor = text;
        }
    }

    private void ApplyWindowChromeTheme()
    {
        Color page = ThemeManager.IsDark ? ThemeManager.DarkPage : AppColors.BgMain;
        if (_dragBar != null) _dragBar.BackColor = page;
        foreach (var b in new[] { _btnMin, _btnMax, _btnClose })
            if (b != null) PaintChromeButton(b, false);
    }

    // Lets you resize the borderless window by dragging its edges
    protected override void WndProc(ref Message m)
    {
        const int WM_NCHITTEST = 0x84;
        const int grip = 8;

        if (m.Msg == WM_NCHITTEST && WindowState == FormWindowState.Normal)
        {
            base.WndProc(ref m);
            if ((int)m.Result == 1)   // HTCLIENT
            {
                long lp = m.LParam.ToInt64();
                var pt = PointToClient(new Point((short)(lp & 0xFFFF), (short)((lp >> 16) & 0xFFFF)));

                bool left = pt.X <= grip, right = pt.X >= ClientSize.Width - grip;
                bool top = pt.Y <= grip, bottom = pt.Y >= ClientSize.Height - grip;

                if (top && left) m.Result = (IntPtr)13;           // top-left
                else if (top && right) m.Result = (IntPtr)14;     // top-right
                else if (bottom && left) m.Result = (IntPtr)16;   // bottom-left
                else if (bottom && right) m.Result = (IntPtr)17;  // bottom-right
                else if (left) m.Result = (IntPtr)10;
                else if (right) m.Result = (IntPtr)11;
                else if (top) m.Result = (IntPtr)12;
                else if (bottom) m.Result = (IntPtr)15;
            }
            return;
        }

        base.WndProc(ref m);
    }

    private void ToggleTheme()
    {
        ThemeManager.Toggle();
        ApplyTheme();

        // Sidebar buttons are rebuilt so they pick up the new sidebar color
        RebuildNavButtons();

        // Pages are rebuilt so they start from clean light colors;
        // NavigateTo then darkens them again if dark mode is on.
        RebuildViews();
        NavigateTo(_views.ContainsKey(_currentTab) ? _currentTab : "Dashboard");
    }

    // ---------- profile / sign out ----------

    private void SetupProfileDropdown()
    {
        pnlLogout.Visible = false;
        lblNurseName.Visible = false;
        lblNurseRole.Visible = false;

        pnlProfile.Height = 64;
        _profileDropdown.SetBounds(16, 6, pnlProfile.Width - 32, 52);
        _profileDropdown.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _profileDropdown.SignOutClicked += (s, e) => BeginInvoke(SignOut);
        pnlProfile.Controls.Add(_profileDropdown);
    }

    private void SignOut()
    {
        var res = MessageBox.Show("Are you sure you want to sign out?", "Confirm Sign Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (res != DialogResult.Yes) return;

        this.Hide();
        using var login = new LoginForm(_service);
        if (login.ShowDialog() == DialogResult.OK && login.CurrentUser != null)
        {
            _currentUser = login.CurrentUser;
            ClinicSession.CurrentUser = login.CurrentUser;
            _loginTime = DateTime.Now;
            UpdateUserProfile();
            RebuildNavButtons();
            RebuildViews();
            this.Show();
            NavigateTo("Dashboard");
        }
        else
        {
            this.Close();
        }
    }

    private void UpdateUserProfile()
    {
        _profileDropdown.SetUser(_currentUser.FullName, _currentUser.Role);
    }

    private void RebuildViews()
    {
        foreach (var view in _views.Values)
        {
            view.Dispose();
        }
        _views.Clear();

        _views["Dashboard"] = new DashboardControl(_service, NavigateTo, _currentUser);
        _views["Patients"] = new PatientsForm(_service);
        _views["Visits"] = new VisitsForm(_service, _currentUser);
        _views["Inventory"] = new InventoryForm(_service);
        _views["Transactions"] = new TransactionsForm(_service);
        _views["Reports"] = new ReportsForm(_service);
        _views["Users"] = new UsersForm(_service);
    }

    private void RebuildNavButtons()
    {
        pnlNav.Controls.Clear();
        _navButtons.Clear();
        CreateNavButtons(pnlNav);
    }

    private void RoundSidebar()
    {
        // Flat full-height sidebar (no floating rounded card)
        var old = pnlSidebar.Region;
        pnlSidebar.Region = null;
        old?.Dispose();
    }

    private void CreateNavButtons(Panel parent)
    {
        // Icons are outline glyphs from the built-in "Segoe MDL2 Assets" font
        var items = new List<(string Section, string Key, string Icon, string Label)>
        {
            ("Clinic Workspace", "Dashboard",    "\uE8A9", "Dashboard"),
            ("Clinic Workspace", "Patients",     "\uE716", "Patients"),
            ("Clinic Workspace", "Visits",       "\uE8A5", "Consultations"),
            ("Clinic Workspace", "Inventory",    "\uE7B8", "Medical Supply Inventory"),
            ("Clinic Workspace", "Transactions", "\uE8F1", "Stock Audit"),
            ("Clinic Workspace", "Reports",      "\uE9D9", "Reports")
        };

        if (_currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            items.Add(("Clinic Workspace", "Users", "\uE77B", "Staff"));
        }

        int y = 4;
        string section = "";
        foreach (var item in items)
        {
            if (item.Section != section)
            {
                section = item.Section;
                parent.Controls.Add(new Label
                {
                    Text = section.ToUpperInvariant(),
                    Location = new Point(24, y + 8),
                    Size = new Size(220, 26),
                    ForeColor = AppColors.SidebarTextMuted,
                    BackColor = SidebarColor,
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold)   // section label size (was 7.5f)
                });
                y += 44;
            }

            var btn = new SidebarNavButton(item.Icon, item.Label)
            {
                Location = new Point(14, y),
                Size = new Size(parent.Width - 28, 48)
            };

            string key = item.Key;
            btn.Click += (s, e) => NavigateTo(key);

            _navButtons[key] = btn;
            parent.Controls.Add(btn);
            y += 52;
        }
    }

    public void NavigateTo(string key)
    {
        if (!_views.ContainsKey(key)) return;

        _currentTab = key;

        foreach (var kvp in _navButtons)
        {
            kvp.Value.IsActive = kvp.Key == key;
        }

        pnlContent.SuspendLayout();
        pnlContent.Controls.Clear();

        var view = _views[key];
        view.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(view);
        pnlContent.ResumeLayout(true);
        AppColors.RoundButtons(view);
        AppColors.StylePageHeader(view);   // Bigger page title, no subtitle
        ComboBoxStyler.ApplyAll(view);     // Rounded drop-downs on every page

        if (view is DashboardControl d) d.LoadDashboard();
        else if (view is PatientsForm p) p.LoadPatients();
        else if (view is VisitsForm v) v.LoadVisits();
        else if (view is InventoryForm i) i.LoadMedicines();
        else if (view is TransactionsForm t) t.LoadMedicinesAndTransactions();
        else if (view is ReportsForm r) r.LoadReportData();
        else if (view is UsersForm u) u.LoadUsers();

        // "Good morning, name" under the page title
        AddGreeting(view);

        // Dark mode: recolor the page (does nothing in light mode)
        ThemeManager.Apply(view);

        // Nothing selected after switching pages
        ClearGridSelections(view);
        if (IsHandleCreated) BeginInvoke(() => ClearGridSelections(view));
    }

    // ---------- greeting under the page title ----------

    private string GreetingText()
    {
        int hour = _loginTime.Hour;
        string part = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening";
        string name = (_currentUser.FullName ?? "").Trim();   // use .Split(' ')[0] for the first name only
        return string.IsNullOrEmpty(name) ? part : $"{part}, {name}";
    }

    private void AddGreeting(Control view)
    {
        // The page is reused, so clear the old greeting first
        RemoveGreetings(view);

        var title = FindTitleLabel(view);
        if (title?.Parent == null) return;

        var parent = title.Parent;

        var greeting = new Label
        {
            Tag = "greeting",
            AutoSize = true,
            Font = new Font("Segoe UI", 11f),
            ForeColor = AppColors.TextMuted,
            BackColor = Color.Transparent
        };

        greeting.Text = GreetingText();
        greeting.ForeColor = AppColors.TextMuted;   // fresh pages start light; dark mode recolors after this

        if (greeting.Parent != parent) parent.Controls.Add(greeting);

        if (title.Dock == DockStyle.None)
        {
            greeting.Dock = DockStyle.None;
            greeting.Location = new Point(title.Left + 3, title.Bottom - 2);
            greeting.BringToFront();

            // Make the header tall enough to hold the greeting
            int need = greeting.Bottom + 6;
            if (parent.Dock == DockStyle.Top && parent.Height < need)
                parent.Height = need;
        }
        else
        {
            // Title is docked: dock the greeting right below it
            greeting.Dock = DockStyle.Top;
            greeting.Padding = new Padding(3, 0, 0, 6);
            parent.Controls.SetChildIndex(greeting, parent.Controls.GetChildIndex(title));
        }
    }

    // The page title is the big label nearest the top of the page
    // (not the biggest one: the numbers in the stat cards use a bigger font than the title)
    private static Label? FindTitleLabel(Control root)
    {
        Label? best = null;
        int bestY = int.MaxValue;

        void Walk(Control c)
        {
            foreach (Control child in c.Controls)
            {
                if (child is Label l && child.Visible && child.Parent != null
                    && (l.Tag as string) != "greeting" && l.Font.Size >= 16f)
                {
                    int y = child.Parent.PointToScreen(child.Location).Y;
                    if (best == null || y < bestY || (y == bestY && l.Font.Size > best.Font.Size))
                    {
                        best = l;
                        bestY = y;
                    }
                }
                Walk(child);
            }
        }

        Walk(root);
        return best;
    }

    // Removes any greeting already added to this page (so it never ends up in the wrong place)
    private static void RemoveGreetings(Control root)
    {
        foreach (Control child in root.Controls.Cast<Control>().ToList())
        {
            if ((child.Tag as string) == "greeting")
            {
                root.Controls.Remove(child);
                child.Dispose();
            }
            else
            {
                RemoveGreetings(child);
            }
        }
    }

    private static void ClearGridSelections(Control root)
    {
        foreach (Control child in root.Controls)
        {
            if (child is DataGridView grid)
            {
                grid.CurrentCell = null;
                grid.ClearSelection();
            }
            else
            {
                ClearGridSelections(child);
            }
        }
    }
}
