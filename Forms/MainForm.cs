using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SCMS_WinForms.Data;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class MainForm : Form
{
    private readonly ClinicDatabase _db;
    private readonly ClinicService _service;
    private UserAccount _currentUser;

    private Panel pnlSidebar = null!;
    private Panel pnlContent = null!;
    private Panel pnlNav = null!;
    private Label lblNurseName = null!;
    private Label lblNurseRole = null!;
    private readonly Dictionary<string, Button> _navButtons = new();
    private readonly Dictionary<string, UserControl> _views = new();
    private string _currentTab = "Dashboard";

    public MainForm(ClinicDatabase? db = null, ClinicService? service = null, UserAccount? currentUser = null)
    {
        _db = db ?? new ClinicDatabase();
        _service = service ?? new ClinicService(_db);
        _currentUser = currentUser ?? new UserAccount { FullName = "Administrator", Role = "Admin", Username = "admin" };
        ClinicSession.CurrentUser = _currentUser;

        InitializeComponent();
        NavigateTo("Dashboard");
    }

    private void InitializeComponent()
    {
        this.Text = "School Clinic Management System (SCMS)";
        this.Size = new Size(1366, 768);
        this.MinimumSize = new Size(1150, 720);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.WindowState = FormWindowState.Maximized;
        this.BackColor = AppColors.BgMain;
        this.Font = AppColors.BodyFont;

        // Set window icon (title bar top-left, taskbar, Alt+Tab)
        AppColors.ApplyAppIcon(this);

        // 1. SIDEBAR CONTAINER (Left, 260px)
        pnlSidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 260,
            BackColor = AppColors.SidebarBg
        };

        // 1A. Brand Header (Top of Sidebar)
        var pnlBrand = new Panel
        {
            Dock = DockStyle.Top,
            Height = 85,
            BackColor = AppColors.SidebarBg,
            Padding = new Padding(20, 16, 20, 10)
        };
        pnlBrand.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.SidebarBorder, 1);
            e.Graphics.DrawLine(pen, 15, pnlBrand.Height - 1, pnlBrand.Width - 15, pnlBrand.Height - 1);
        };

        var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo-web.png");
        Control logoControl;
        if (File.Exists(logoPath))
        {
            var picLogo = new PictureBox
            {
                Size = new Size(38, 38),
                Location = new Point(20, 22),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            picLogo.Image = Image.FromFile(logoPath);
            logoControl = picLogo;
        }
        else
        {
            var pnlLogoBadge = new Panel
            {
                Size = new Size(38, 38),
                Location = new Point(20, 22),
                BackColor = AppColors.Primary
            };
            pnlLogoBadge.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var font = new Font("Segoe UI", 16f, FontStyle.Bold);
                using var brush = new SolidBrush(Color.White);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString("+", font, brush, new RectangleF(0, 0, pnlLogoBadge.Width, pnlLogoBadge.Height), sf);
            };
            logoControl = pnlLogoBadge;
        }

        var lblBrandTitle = new Label
        {
            Text = "SCMS PORTAL",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(66, 20),
            AutoSize = true
        };

        var lblBrandSub = new Label
        {
            Text = "School Clinic Management",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
            ForeColor = AppColors.SidebarTextMuted,
            Location = new Point(67, 43),
            AutoSize = true
        };

        pnlBrand.Controls.Add(logoControl);
        pnlBrand.Controls.Add(lblBrandTitle);
        pnlBrand.Controls.Add(lblBrandSub);

        // 1B. Nurse Profile Card (Directly Under Brand)
        var pnlProfile = new Panel
        {
            Dock = DockStyle.Top,
            Height = 75,
            BackColor = Color.FromArgb(20, 29, 50),
            Padding = new Padding(15, 12, 15, 12),
            Margin = new Padding(12, 10, 12, 10)
        };
        pnlProfile.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            // Green status dot
            using var brushGreen = new SolidBrush(AppColors.Success);
            e.Graphics.FillEllipse(brushGreen, 20, 48, 8, 8);
        };

        lblNurseName = new Label
        {
            Text = _currentUser.FullName,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(15, 14),
            AutoSize = true
        };

        lblNurseRole = new Label
        {
            Text = $"       On Duty  •  {_currentUser.Role}",
            Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
            ForeColor = AppColors.SidebarTextMuted,
            Location = new Point(15, 42),
            AutoSize = true
        };

        pnlProfile.Controls.Add(lblNurseName);
        pnlProfile.Controls.Add(lblNurseRole);

        // 1C. Logout Button Panel (Bottom of Sidebar)
        var pnlLogout = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 65,
            BackColor = AppColors.SidebarBg,
            Padding = new Padding(16, 10, 16, 14)
        };
        pnlLogout.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.SidebarBorder, 1);
            e.Graphics.DrawLine(pen, 15, 0, pnlLogout.Width - 15, 0);
        };

        var btnLogout = new Button
        {
            Text = "🚪   Sign Out",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(24, 34, 58),
            ForeColor = AppColors.SidebarTextMuted,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.Click += (s, e) =>
        {
            var res = MessageBox.Show("Are you sure you want to sign out?", "Confirm Sign Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                this.Hide();
                using var login = new LoginForm(_service);
                if (login.ShowDialog() == DialogResult.OK && login.CurrentUser != null)
                {
                    _currentUser = login.CurrentUser;
                    ClinicSession.CurrentUser = login.CurrentUser;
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
        };
        pnlLogout.Controls.Add(btnLogout);

        // 1D. Nav Buttons Container (Fills middle between profile & logout)
        pnlNav = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppColors.SidebarBg,
            Padding = new Padding(12, 14, 12, 14),
            AutoScroll = false
        };

        // Add nav buttons inside pnlNav in natural order
        CreateNavButtons(pnlNav);

        // Build sidebar control tree in correct docking sequence:
        pnlSidebar.Controls.Add(pnlNav);       // Fill
        pnlSidebar.Controls.Add(pnlProfile);   // Top
        pnlSidebar.Controls.Add(pnlBrand);     // Top
        pnlSidebar.Controls.Add(pnlLogout);    // Bottom

        pnlBrand.SendToBack();                 // Brand is absolute top
        pnlProfile.SendToBack();               // Profile is under Brand
        pnlLogout.SendToBack();                // Logout is absolute bottom
        pnlNav.BringToFront();                 // Nav fills remainder

        // 2. MAIN CONTENT PANEL (Fills remaining screen)
        pnlContent = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = AppColors.BgMain
        };

        this.Controls.Add(pnlContent);
        this.Controls.Add(pnlSidebar);
        pnlSidebar.SendToBack();
        pnlContent.BringToFront();

        // 3. Preload all views
        _views["Dashboard"] = new DashboardControl(_service, NavigateTo, _currentUser);
        _views["Patients"] = new PatientsForm(_service);
        _views["Visits"] = new VisitsForm(_service, _currentUser);
        _views["Inventory"] = new InventoryForm(_service);
        _views["Transactions"] = new TransactionsForm(_service);
        _views["Reports"] = new ReportsForm(_service);
        _views["Users"] = new UsersForm(_service);
    }

    private void UpdateUserProfile()
    {
        lblNurseName.Text = _currentUser.FullName;
        lblNurseRole.Text = $"       On Duty  •  {_currentUser.Role}";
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

    private void CreateNavButtons(Panel parent)
    {
        var items = new List<(string Key, string Label)>
        {
            ("Dashboard", "📊   Dashboard"),
            ("Patients", "👥   Patients & Students"),
            ("Visits", "🩺   Consultations & Visits"),
            ("Inventory", "💊   Medicine Inventory"),
            ("Transactions", "📋   Stock Audit Trail"),
            ("Reports", "📄   Reports & Exports")
        };

        if (_currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            items.Add(("Users", "🔐   Staff & Nurses"));
        }

        int btnY = 8;
        foreach (var item in items)
        {
            var btn = new Button
            {
                Text = item.Label,
                Location = new Point(6, btnY),
                Size = new Size(224, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.SidebarBg,
                ForeColor = AppColors.SidebarTextMuted,
                Font = new Font("Segoe UI", 9.75f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;

            string key = item.Key;
            btn.Click += (s, e) => NavigateTo(key);
            btn.Paint += (s, e) =>
            {
                if (_currentTab == key)
                {
                    // Active left highlight bar
                    using var brush = new SolidBrush(AppColors.Primary);
                    e.Graphics.FillRectangle(brush, 0, 4, 4, btn.Height - 8);
                }
            };

            _navButtons[key] = btn;
            parent.Controls.Add(btn);
            btnY += 50;
        }
    }

    public void NavigateTo(string key)
    {
        if (!_views.ContainsKey(key)) return;

        _currentTab = key;

        // Update button visual styles
        foreach (var kvp in _navButtons)
        {
            if (kvp.Key == key)
            {
                kvp.Value.BackColor = AppColors.SidebarActive;
                kvp.Value.ForeColor = Color.White;
                kvp.Value.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
            }
            else
            {
                kvp.Value.BackColor = AppColors.SidebarBg;
                kvp.Value.ForeColor = AppColors.SidebarTextMuted;
                kvp.Value.Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            }
            kvp.Value.Invalidate();
        }

        // Swap view inside Content Panel
        pnlContent.SuspendLayout();
        pnlContent.Controls.Clear();

        var view = _views[key];
        view.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(view);
        pnlContent.ResumeLayout(true);

        // Refresh data when switching to this tab
        if (view is DashboardControl d) d.LoadDashboard();
        else if (view is PatientsForm p) p.LoadPatients();
        else if (view is VisitsForm v) v.LoadVisits();
        else if (view is InventoryForm i) i.LoadMedicines();
        else if (view is TransactionsForm t) t.LoadMedicinesAndTransactions();
        else if (view is ReportsForm r) r.LoadReportData();
        else if (view is UsersForm u) u.LoadUsers();
    }
}
