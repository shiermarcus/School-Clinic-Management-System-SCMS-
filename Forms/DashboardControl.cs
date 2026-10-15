using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class DashboardControl : UserControl
{
    private readonly ClinicService _service;
    private readonly Action<string>? _navigateCallback;
    private readonly UserAccount? _currentUser;

    private Label lblTotalPatients = null!;
    private Label lblVisitsToday = null!;
    private Label lblResting = null!;
    private Label lblLowStock = null!;

    private DataGridView gridRecentVisits = null!;
    private DataGridView gridLowStock = null!;

    public DashboardControl(ClinicService service, Action<string>? navigateCallback = null, UserAccount? currentUser = null)
    {
        _service = service;
        _navigateCallback = navigateCallback;
        _currentUser = currentUser;
        InitializeComponent();
        LoadDashboard();
    }

    private void InitializeComponent()
    {
        this.Dock = DockStyle.Fill;
        this.BackColor = AppColors.BgMain;
        this.Font = AppColors.BodyFont;
        this.Padding = new Padding(28, 24, 28, 24);

        // 1. TOP HEADER PANEL
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 65,
            BackColor = AppColors.BgMain
        };

        var lblTitle = new Label
        {
            Text = "Clinic Dashboard & Overview",
            Font = AppColors.HeaderFont,
            ForeColor = AppColors.TextMain,
            Location = new Point(0, 4),
            AutoSize = true
        };

        var lblSub = new Label
        {
            Text = "Real-time summary of consultations, patients, and inventory alerts",
            Font = AppColors.SmallFont,
            ForeColor = AppColors.TextMuted,
            Location = new Point(2, 34),
            AutoSize = true
        };

        var btnRefresh = new Button
        {
            Text = "🔄 Refresh Dashboard",
            Size = new Size(160, 34),
            Location = new Point(pnlHeader.Width - 170, 12),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        AppColors.StyleSecondaryButton(btnRefresh);
        btnRefresh.Click += (s, e) => LoadDashboard();

        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Controls.Add(btnRefresh);

        // 2. MAIN BODY — fully docked, no AutoScroll, no absolute positions
        var pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = false,
            BackColor = AppColors.BgMain
        };

        // 2A. KPI STATS ROW — docked Top, wraps automatically
        var pnlCards = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 120,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            BackColor = AppColors.BgMain,
            Padding = new Padding(0, 5, 0, 8)
        };

        pnlCards.Controls.Add(CreateKpiCard("TOTAL REGISTERED PATIENTS", "0", out lblTotalPatients, AppColors.Primary));
        pnlCards.Controls.Add(CreateKpiCard("CONSULTATIONS TODAY", "0", out lblVisitsToday, Color.FromArgb(59, 130, 246)));
        pnlCards.Controls.Add(CreateKpiCard("RESTING IN CLINIC NOW", "0", out lblResting, AppColors.Warning));
        pnlCards.Controls.Add(CreateKpiCard("LOW STOCK & EXPIRED ALERTS", "0", out lblLowStock, AppColors.Danger));

        // Resize KPI cards proportionally when window width changes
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

        // 2B. QUICK ACTION BUTTONS ROW — docked Top
        var pnlActions = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 50,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = AppColors.BgMain,
            Padding = new Padding(0, 4, 0, 4)
        };

        var btnNewConsult = new Button { Text = "➕ Record Consultation", Size = new Size(190, 36), Margin = new Padding(0, 0, 10, 0) };
        AppColors.StylePrimaryButton(btnNewConsult);
        btnNewConsult.Click += (s, e) => {
            using var dlg = new NewVisitForm(_service, _currentUser);
            if (dlg.ShowDialog() == DialogResult.OK) LoadDashboard();
        };

        var btnNewPatient = new Button { Text = "👤 Register New Patient", Size = new Size(180, 36), Margin = new Padding(0, 0, 10, 0) };
        AppColors.StyleSecondaryButton(btnNewPatient);
        btnNewPatient.Click += (s, e) => {
            using var dlg = new PatientDetailForm(_service);
            if (dlg.ShowDialog() == DialogResult.OK) LoadDashboard();
        };

        var btnRestock = new Button { Text = "📦 Pharmacy & Restock", Size = new Size(175, 36), Margin = new Padding(0, 0, 10, 0) };
        AppColors.StyleSuccessButton(btnRestock);
        btnRestock.Click += (s, e) => _navigateCallback?.Invoke("Inventory");

        pnlActions.Controls.Add(btnNewConsult);
        pnlActions.Controls.Add(btnNewPatient);
        pnlActions.Controls.Add(btnRestock);

        // 2C. TWO-COLUMN TABLE AREA — 60/40 split via TableLayoutPanel (Fill)
        var tblCards = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = AppColors.BgMain,
            Padding = new Padding(0, 8, 0, 0),
            CellBorderStyle = TableLayoutPanelCellBorderStyle.None
        };
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
        tblCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        // Left Card: Recent Consultations
        var pnlRecentCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 8, 0)
        };
        pnlRecentCard.Paint += (s, e) => {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlRecentCard.Width - 1, pnlRecentCard.Height - 1);
        };

        var pnlRecentHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = Color.White,
            Padding = new Padding(18, 10, 18, 6)
        };
        var lblRecentHeader = new Label
        {
            Text = "Recent Consultations",
            Font = AppColors.SubHeaderFont,
            ForeColor = AppColors.TextMain,
            Dock = DockStyle.Left,
            AutoSize = true
        };
        var lblRecentHint = new Label
        {
            Text = "(Double-click to view / print slip)",
            Font = AppColors.SmallFont,
            ForeColor = AppColors.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0)
        };
        pnlRecentHeader.Controls.Add(lblRecentHint);
        pnlRecentHeader.Controls.Add(lblRecentHeader);

        gridRecentVisits = new DataGridView { Dock = DockStyle.Fill };
        AppColors.StyleGrid(gridRecentVisits);
        gridRecentVisits.DoubleClick += (s, e) =>
        {
            if (gridRecentVisits.SelectedRows.Count > 0 && gridRecentVisits.SelectedRows[0].Tag is ClinicVisit v)
            {
                using var slip = new ClinicSlipForm(v, _service, _currentUser);
                slip.ShowDialog();
                LoadDashboard();
            }
        };

        pnlRecentCard.Controls.Add(gridRecentVisits);
        pnlRecentCard.Controls.Add(pnlRecentHeader);

        // Right Card: Low Stock / Alerts
        var pnlStockCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(8, 0, 0, 0)
        };
        pnlStockCard.Paint += (s, e) => {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlStockCard.Width - 1, pnlStockCard.Height - 1);
        };

        var pnlStockHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = Color.White,
            Padding = new Padding(18, 10, 18, 6)
        };
        var lblStockHeader = new Label
        {
            Text = "⚠️  Low Stock Attention",
            Font = AppColors.SubHeaderFont,
            ForeColor = AppColors.Danger,
            Dock = DockStyle.Fill,
            AutoSize = true
        };
        pnlStockHeader.Controls.Add(lblStockHeader);

        gridLowStock = new DataGridView { Dock = DockStyle.Fill };
        AppColors.StyleGrid(gridLowStock);

        pnlStockCard.Controls.Add(gridLowStock);
        pnlStockCard.Controls.Add(pnlStockHeader);

        tblCards.Controls.Add(pnlRecentCard, 0, 0);
        tblCards.Controls.Add(pnlStockCard, 1, 0);

        // Build pnlBody in correct docking order (Fill last / BringToFront)
        pnlBody.Controls.Add(tblCards);   // Fill
        pnlBody.Controls.Add(pnlActions); // Top (added after so it docks above Fill)
        pnlBody.Controls.Add(pnlCards);   // Top
        pnlCards.SendToBack();
        pnlActions.SendToBack();
        tblCards.BringToFront();

        // CRITICAL DOCKING SEQUENCE
        this.Controls.Add(pnlBody);
        this.Controls.Add(pnlHeader);

        pnlHeader.SendToBack();
        pnlBody.BringToFront();

        SetupGrids();
    }

    private Panel CreateKpiCard(string title, string initVal, out Label lblVal, Color accent)
    {
        var pnl = new Panel
        {
            Size = new Size(250, 105),
            BackColor = Color.White,
            Margin = new Padding(0, 0, 16, 0)
        };
        pnl.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            using var brush = new SolidBrush(accent);
            e.Graphics.FillRectangle(brush, 0, 0, 4, pnl.Height);
        };

        var lblT = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 8.25f, FontStyle.Bold),
            ForeColor = AppColors.TextMuted,
            Location = new Point(18, 16),
            AutoSize = true
        };

        lblVal = new Label
        {
            Text = initVal,
            Font = new Font("Segoe UI", 26f, FontStyle.Bold),
            ForeColor = AppColors.TextMain,
            Location = new Point(16, 38),
            AutoSize = true
        };

        pnl.Controls.Add(lblT);
        pnl.Controls.Add(lblVal);
        return pnl;
    }

    private void SetupGrids()
    {
        gridRecentVisits.Columns.Clear();
        gridRecentVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Code", HeaderText = "Visit ID", FillWeight = 85, MinimumWidth = 75 });
        gridRecentVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Patient", HeaderText = "Patient Name", FillWeight = 160, MinimumWidth = 120 });
        gridRecentVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Complaint", HeaderText = "Chief Complaint", FillWeight = 180, MinimumWidth = 140 });
        gridRecentVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Disposition", HeaderText = "Disposition", FillWeight = 130, MinimumWidth = 110 });
        gridRecentVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Time", HeaderText = "Time", FillWeight = 85, MinimumWidth = 75 });

        gridRecentVisits.AllowUserToResizeRows = false;
        gridRecentVisits.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        gridRecentVisits.RowTemplate.Height = 50;

        gridLowStock.Columns.Clear();
        gridLowStock.Columns.Add(new DataGridViewTextBoxColumn { Name = "Brand", HeaderText = "Medicine Item", FillWeight = 180, MinimumWidth = 130 });
        gridLowStock.Columns.Add(new DataGridViewTextBoxColumn { Name = "Stock", HeaderText = "Stock", FillWeight = 90, MinimumWidth = 70 });
        gridLowStock.Columns.Add(new DataGridViewTextBoxColumn { Name = "Reorder", HeaderText = "Reorder Level", FillWeight = 100, MinimumWidth = 80 });

        gridLowStock.AllowUserToResizeRows = false;
        gridLowStock.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        gridLowStock.RowTemplate.Height = 50;
    }

    public void LoadDashboard()
    {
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


