using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class DashboardControl : UserControl
{
    private readonly ClinicService? _service;
    private readonly Action<string>? _navigateCallback;
    private readonly UserAccount? _currentUser;

    public DashboardControl()
    {
        InitializeComponent();
    }

    public DashboardControl(ClinicService service, Action<string>? navigateCallback = null, UserAccount? currentUser = null) : this()
    {
        _service = service;
        _navigateCallback = navigateCallback;
        _currentUser = currentUser;
        ConfigureRuntime();
        LoadDashboard();
    }

    private void ConfigureRuntime()
    {
        this.Dock = DockStyle.Fill;
        this.BackColor = AppColors.BgMain;
        this.Font = AppColors.BodyFont;
        this.Padding = new Padding(28, 24, 28, 24);

        pnlHeader.BackColor = AppColors.BgMain;
        lblTitle.Font = AppColors.HeaderFont;
        lblTitle.ForeColor = AppColors.TextMain;
        lblSub.Font = AppColors.SmallFont;
        lblSub.ForeColor = AppColors.TextMuted;

        pnlBody.BackColor = AppColors.BgMain;
        pnlCards.BackColor = AppColors.BgMain;
        pnlActions.BackColor = AppColors.BgMain;
        tblCards.BackColor = AppColors.BgMain;

        // KPI Borders and Accents
        SetupKpiPaint(pnlKpi1, AppColors.Primary);
        SetupKpiPaint(pnlKpi2, Color.FromArgb(59, 130, 246));
        SetupKpiPaint(pnlKpi3, AppColors.Warning);
        SetupKpiPaint(pnlKpi4, AppColors.Danger);

        // Resize KPI cards proportionally
        pnlCards.Resize += (s, e) =>
        {
            int gap = 12;
            int available = pnlCards.ClientSize.Width - (gap * 3);
            int cardW = Math.Max(available / 4, 200);
            foreach (Control c in pnlCards.Controls)
            {
                c.Width = cardW;
                c.Height = 102;
            }
        };

        // Buttons
        AppColors.StylePrimaryButton(btnNewConsult);
        AppColors.StyleSecondaryButton(btnNewPatient);
        AppColors.StyleSuccessButton(btnRestock);
        btnRestock.TextAlign = ContentAlignment.MiddleCenter;

        bool isStaff = string.Equals(_currentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase);
        bool isNurse = string.Equals(_currentUser?.Role, "Nurse", StringComparison.OrdinalIgnoreCase);

        if (isStaff)
        {
            btnNewConsult.Visible = false;
            btnNewPatient.Visible = false;
            btnRestock.Visible = false;
        }
        else if (isNurse)
        {
            // Nurse: can register patients + manage stock, but NOT open a full Consultation form independently
            btnNewConsult.Visible = false;  // Initial Diagnosis reserved for Doctor/Admin
            btnNewPatient.Visible = true;
            btnRestock.Visible = true;
        }

        btnNewConsult.Click += (s, e) =>
        {
            if (_service == null) return;
            using var dlg = new NewVisitForm(_service, _currentUser);
            if (dlg.ShowDialog() == DialogResult.OK) LoadDashboard();
        };

        btnNewPatient.Click += (s, e) =>
        {
            if (_service == null) return;
            using var dlg = new PatientDetailForm(_service);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                LoadDashboard();
                if (dlg.RecordVisitRequested && dlg.SavedPatient != null)
                {
                    using var visitDlg = new NewVisitForm(_service, _currentUser, dlg.SavedPatient.Id);
                    if (visitDlg.ShowDialog() == DialogResult.OK)
                    {
                        LoadDashboard();
                    }
                }
            }
        };

        btnRestock.Click += (s, e) => _navigateCallback?.Invoke("Inventory");

        // Cards paint
        pnlRecentCard.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlRecentCard.Width - 1, pnlRecentCard.Height - 1);
        };

        pnlStockCard.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlStockCard.Width - 1, pnlStockCard.Height - 1);
        };

        lblRecentHeader.Font = AppColors.SubHeaderFont;
        lblRecentHeader.ForeColor = AppColors.TextMain;
        lblRecentHint.Font = AppColors.SmallFont;
        lblRecentHint.ForeColor = AppColors.TextMuted;

        lblStockHeader.Font = AppColors.SubHeaderFont;
        lblStockHeader.ForeColor = AppColors.Danger;

        AppColors.StyleGrid(gridRecentVisits);
        AppColors.StyleGrid(gridLowStock);

        gridRecentVisits.DoubleClick += (s, e) =>
        {
            if (_service == null) return;
            if (gridRecentVisits.SelectedRows.Count > 0 && gridRecentVisits.SelectedRows[0].Tag is ClinicVisit v)
            {
                using var slip = new ClinicSlipForm(v, _service, _currentUser);
                slip.ShowDialog();
                LoadDashboard();
            }
        };

        pnlCards.SendToBack();
        pnlActions.SendToBack();
        tblCards.BringToFront();

        pnlHeader.SendToBack();
        pnlBody.BringToFront();
    }

    private void SetupKpiPaint(Panel pnl, Color accent)
    {
        pnl.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            using var brush = new SolidBrush(accent);
            e.Graphics.FillRectangle(brush, 0, 0, 4, pnl.Height);
        };
    }

    public void LoadDashboard()
    {
        if (_service == null) return;

        try
        {
            var stats = _service.GetDashboardStats();
            lblTotalPatients.Text = stats.TotalPatients.ToString();
            lblVisitsToday.Text = stats.VisitsToday.ToString();
            lblResting.Text = stats.ActiveRestingPatients.ToString();
            lblLowStock.Text = (stats.LowStockCount + stats.ExpiredOrNearExpiryCount).ToString();

            gridRecentVisits.Rows.Clear();
            foreach (var v in stats.RecentVisits)
            {
                int idx = gridRecentVisits.Rows.Add(v.VisitCode, v.PatientName, v.ChiefComplaint, v.Disposition, v.TimeIn);
                gridRecentVisits.Rows[idx].Tag = v;
            }

            gridLowStock.Rows.Clear();
            foreach (var m in stats.LowStockMedicines)
            {
                string stockDisplay = $"{m.CurrentStock} {m.Unit}";
                string reorderDisplay = $"{m.ReorderLevel} {m.Unit}";

                if (m.IsExpired)
                {
                    reorderDisplay += " (Expired)";
                }
                else if (m.IsExpiringSoon)
                {
                    int daysLeft = m.DaysUntilExpiry ?? 0;
                    string expiryAlert = daysLeft == 0 ? "Expiring today!" : $"Expires in {daysLeft}d";
                    reorderDisplay += $" ({expiryAlert})";
                }

                int idx = gridLowStock.Rows.Add(m.BrandName, stockDisplay, reorderDisplay);
                if (m.CurrentStock <= 0 || m.IsExpired)
                {
                    gridLowStock.Rows[idx].DefaultCellStyle.BackColor = AppColors.DangerLight;
                }
                else
                {
                    gridLowStock.Rows[idx].DefaultCellStyle.BackColor = AppColors.WarningLight;
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load dashboard: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
