using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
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

    private readonly Dictionary<string, Button> _navButtons = new();
    private readonly Dictionary<string, UserControl> _views = new();
    private string _currentTab = "Dashboard";

    public MainForm() : this(null, null, null)
    {
    }

    public MainForm(ClinicDatabase? db = null, ClinicService? service = null, UserAccount? currentUser = null)
    {
        _db = db ?? new ClinicDatabase();
        _service = service ?? new ClinicService(_db);
        _currentUser = currentUser ?? new UserAccount { FullName = "Administrator", Role = "Admin", Username = "admin" };
        ClinicSession.CurrentUser = _currentUser;

        InitializeComponent();
        ConfigureRuntime();
        NavigateTo("Dashboard");
    }

    private void ConfigureRuntime()
    {
        this.BackColor = AppColors.BgMain;
        this.Font = AppColors.BodyFont;
        AppColors.ApplyAppIcon(this);

        pnlSidebar.BackColor = AppColors.SidebarBg;
        pnlBrand.BackColor = AppColors.SidebarBg;
        pnlProfile.BackColor = AppColors.SidebarHover;
        pnlLogout.BackColor = AppColors.SidebarBg;
        pnlNav.BackColor = AppColors.SidebarBg;
        pnlContent.BackColor = AppColors.BgMain;

        // Brand separator
        pnlBrand.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.SidebarBorder, 1);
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

        // Profile paint
        pnlProfile.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(AppColors.SidebarBorder, 1);
            e.Graphics.DrawLine(pen, 15, 0, pnlProfile.Width - 15, 0);
            using var brushGreen = new SolidBrush(AppColors.Success);
            e.Graphics.FillEllipse(brushGreen, 20, 48, 8, 8);
        };

        UpdateUserProfile();

        // Logout paint & event
        pnlLogout.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.SidebarBorder, 1);
            e.Graphics.DrawLine(pen, 15, 0, pnlLogout.Width - 15, 0);
        };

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

        CreateNavButtons(pnlNav);

        pnlBrand.SendToBack();
        pnlProfile.SendToBack();
        pnlLogout.SendToBack();
        pnlNav.BringToFront();

        pnlSidebar.SendToBack();
        pnlContent.BringToFront();

        // Preload views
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
                Cursor = Cursors.Hand,
                UseMnemonic = false
            };
            btn.FlatAppearance.BorderSize = 0;

            string key = item.Key;
            btn.Click += (s, e) => NavigateTo(key);
            btn.Paint += (s, e) =>
            {
                if (_currentTab == key)
                {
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

        pnlContent.SuspendLayout();
        pnlContent.Controls.Clear();

        var view = _views[key];
        view.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(view);
        pnlContent.ResumeLayout(true);

        if (view is DashboardControl d) d.LoadDashboard();
        else if (view is PatientsForm p) p.LoadPatients();
        else if (view is VisitsForm v) v.LoadVisits();
        else if (view is InventoryForm i) i.LoadMedicines();
        else if (view is TransactionsForm t) t.LoadMedicinesAndTransactions();
        else if (view is ReportsForm r) r.LoadReportData();
        else if (view is UsersForm u) u.LoadUsers();
    }
}
