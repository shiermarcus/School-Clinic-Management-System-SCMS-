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

        // 2. SCROLLABLE BODY PANEL
        var pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = AppColors.BgMain
        };

        // 2A. 4 KPI STATS ROW
        var pnlCards = new FlowLayoutPanel
        {
            Location = new Point(0, 5),
            Size = new Size(1060, 115),
            WrapContents = false,
            BackColor = AppColors.BgMain
        };

        pnlCards.Controls.Add(CreateKpiCard("TOTAL REGISTERED PATIENTS", "0", out lblTotalPatients, AppColors.Primary));
        pnlCards.Controls.Add(CreateKpiCard("CONSULTATIONS TODAY", "0", out lblVisitsToday, Color.FromArgb(59, 130, 246)));
        pnlCards.Controls.Add(CreateKpiCard("RESTING IN CLINIC NOW", "0", out lblResting, AppColors.Warning));
        pnlCards.Controls.Add(CreateKpiCard("LOW STOCK & EXPIRED ALERTS", "0", out lblLowStock, AppColors.Danger));

        pnlBody.Controls.Add(pnlCards);

        // 2B. QUICK ACTION BUTTONS ROW
        int curY = 130;
        var pnlActions = new FlowLayoutPanel
        {
            Location = new Point(0, curY),
            Size = new Size(1060, 45),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = AppColors.BgMain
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
        pnlBody.Controls.Add(pnlActions);

        // 2C. TABLES ROW (Recent Consultations + Low Stock Attention)
        curY = 190;

        // Left Card: Recent Consultations
        var pnlRecentCard = new Panel
        {
            Location = new Point(0, curY),
            Size = new Size(620, 390),
            BackColor = Color.White
        };
        pnlRecentCard.Paint += (s, e) => {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlRecentCard.Width - 1, pnlRecentCard.Height - 1);
        };

        var lblRecentHeader = new Label
        {
            Text = "Recent Consultations",
            Font = AppColors.SubHeaderFont,
            ForeColor = AppColors.TextMain,
            Location = new Point(18, 14),
            AutoSize = true
        };
        var lblRecentHint = new Label
        {
            Text = "(Double-click to view / print slip)",
            Font = AppColors.SmallFont,
            ForeColor = AppColors.TextMuted,
            Location = new Point(190, 18),
            AutoSize = true
        };
        pnlRecentCard.Controls.Add(lblRecentHeader);
        pnlRecentCard.Controls.Add(lblRecentHint);

        gridRecentVisits = new DataGridView
        {
            Location = new Point(1, 48),
            Size = new Size(618, 340),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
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
        pnlBody.Controls.Add(pnlRecentCard);

        // Right Card: Low Stock
        var pnlStockCard = new Panel
        {
            Location = new Point(640, curY),
            Size = new Size(420, 390),
            BackColor = Color.White
        };
        pnlStockCard.Paint += (s, e) => {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlStockCard.Width - 1, pnlStockCard.Height - 1);
        };

        var lblStockHeader = new Label
        {
            Text = "⚠️  Low Stock Attention",
            Font = AppColors.SubHeaderFont,
            ForeColor = AppColors.Danger,
            Location = new Point(18, 14),
            AutoSize = true
        };
        pnlStockCard.Controls.Add(lblStockHeader);

        gridLowStock = new DataGridView
        {
            Location = new Point(1, 48),
            Size = new Size(418, 340),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
        };
        AppColors.StyleGrid(gridLowStock);
        pnlStockCard.Controls.Add(gridLowStock);
        pnlBody.Controls.Add(pnlStockCard);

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
        gridRecentVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Code", HeaderText = "Visit ID", Width = 85 });
        gridRecentVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Patient", HeaderText = "Patient Name", Width = 150 });
        gridRecentVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Complaint", HeaderText = "Chief Complaint", Width = 160 });
        gridRecentVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Disposition", HeaderText = "Disposition", Width = 120 });
        gridRecentVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Time", HeaderText = "Time", Width = 85 });

        gridLowStock.Columns.Clear();
        gridLowStock.Columns.Add(new DataGridViewTextBoxColumn { Name = "Brand", HeaderText = "Medicine Item", Width = 170 });
        gridLowStock.Columns.Add(new DataGridViewTextBoxColumn { Name = "Stock", HeaderText = "Stock", Width = 110 });
        gridLowStock.Columns.Add(new DataGridViewTextBoxColumn { Name = "Reorder", HeaderText = "Reorder Level", Width = 110 });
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
                int idx = gridLowStock.Rows.Add(m.BrandName, $"{m.CurrentStock} {m.Unit}", $"{m.ReorderLevel} {m.Unit}");
                if (m.CurrentStock <= 0)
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


