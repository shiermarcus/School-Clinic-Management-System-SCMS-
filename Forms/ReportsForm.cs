using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class ReportsForm : UserControl
{
    private readonly ClinicService _service;
    private Label lblVisitsCount = null!;
    private Label lblPatientsCount = null!;
    private Label lblMedsCount = null!;
    private Label lblRestingCount = null!;
    private Button btnExportVisits = null!;
    private Button btnExportInventory = null!;

    public ReportsForm(ClinicService service)
    {
        _service = service;
        InitializeComponent();
        LoadReportData();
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
            Text = "Clinic Analytics & Data Export Reports",
            Font = AppColors.HeaderFont,
            ForeColor = AppColors.TextMain,
            Location = new Point(0, 4),
            AutoSize = true
        };

        var lblSub = new Label
        {
            Text = "Download official CSV reports and review overall healthcare facility statistics",
            Font = AppColors.SmallFont,
            ForeColor = AppColors.TextMuted,
            Location = new Point(2, 34),
            AutoSize = true
        };

        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);

        // 2. SCROLLABLE CONTENT BODY
        var pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = AppColors.BgMain
        };

        // Summary Section Header
        var lblSec1 = new Label
        {
            Text = "FACILITY PERFORMANCE SUMMARY",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = AppColors.Primary,
            Location = new Point(0, 10),
            AutoSize = true
        };
        pnlBody.Controls.Add(lblSec1);

        // 4 Summary Metric Cards
        var pnlCards = new FlowLayoutPanel
        {
            Location = new Point(0, 38),
            Size = new Size(pnlBody.ClientSize.Width > 0 ? pnlBody.ClientSize.Width : 1060, 115),
            WrapContents = true,
            BackColor = AppColors.BgMain
        };

        pnlCards.Controls.Add(CreateStatCard("TOTAL PATIENTS", "0", out lblPatientsCount, AppColors.Primary));
        pnlCards.Controls.Add(CreateStatCard("CONSULTATIONS LOGGED", "0", out lblVisitsCount, Color.FromArgb(59, 130, 246)));
        pnlCards.Controls.Add(CreateStatCard("PHARMACY ITEMS", "0", out lblMedsCount, AppColors.Success));
        pnlCards.Controls.Add(CreateStatCard("RESTING CASES TODAY", "0", out lblRestingCount, AppColors.Warning));

        pnlBody.Controls.Add(pnlCards);

        // Export Section Header
        var lblSec2 = new Label
        {
            Text = "OFFICIAL DATA EXPORT (EXCEL / CSV FORMAT)",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = AppColors.Primary,
            Location = new Point(0, 175),
            AutoSize = true
        };
        pnlBody.Controls.Add(lblSec2);

        // Export Cards Container
        var pnlExports = new FlowLayoutPanel
        {
            Location = new Point(0, 205),
            Size = new Size(pnlBody.ClientSize.Width > 0 ? pnlBody.ClientSize.Width : 1060, 260),
            WrapContents = true,
            BackColor = AppColors.BgMain
        };

        // Card 1: Consultations Export
        var cardVisits = new Panel
        {
            Size = new Size(500, 220),
            BackColor = Color.White,
            Margin = new Padding(0, 0, 20, 20),
            Padding = new Padding(24)
        };
        cardVisits.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, cardVisits.Width - 1, cardVisits.Height - 1);
            using var accentBrush = new SolidBrush(AppColors.Primary);
            e.Graphics.FillRectangle(accentBrush, 0, 0, cardVisits.Width, 4);
        };

        var lblVisitsTitle = new Label { Text = "📋  Clinic Consultations Log Export", Font = AppColors.SubHeaderFont, ForeColor = AppColors.TextMain, Location = new Point(20, 20), AutoSize = true };
        var lblVisitsDesc = new Label { Text = "Generates complete log of all patient visits including vitals, chief complaints, dispensed medications, outcomes, and attending nurse signatures.", ForeColor = AppColors.TextMuted, Location = new Point(20, 52), Size = new Size(460, 60), Font = AppColors.BodyFont, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        btnExportVisits = new Button { Text = "⬇️ Download Consultations CSV", Location = new Point(20, 140), Size = new Size(260, 40) };
        AppColors.StylePrimaryButton(btnExportVisits);
        btnExportVisits.Click += BtnExportVisits_Click;

        cardVisits.Controls.Add(lblVisitsTitle);
        cardVisits.Controls.Add(lblVisitsDesc);
        cardVisits.Controls.Add(btnExportVisits);
        pnlExports.Controls.Add(cardVisits);

        // Card 2: Inventory Export
        var cardInv = new Panel
        {
            Size = new Size(500, 220),
            BackColor = Color.White,
            Margin = new Padding(0, 0, 20, 20),
            Padding = new Padding(24)
        };
        cardInv.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, cardInv.Width - 1, cardInv.Height - 1);
            using var accentBrush = new SolidBrush(AppColors.Success);
            e.Graphics.FillRectangle(accentBrush, 0, 0, cardInv.Width, 4);
        };

        var lblInvTitle = new Label { Text = "💊  Pharmacy & Supplies Inventory Export", Font = AppColors.SubHeaderFont, ForeColor = AppColors.TextMain, Location = new Point(20, 20), AutoSize = true };
        var lblInvDesc = new Label { Text = "Generates current stock balances, reorder alert levels, lot/batch numbers, expiration dates, suppliers, and shelf locations for audit and compliance.", ForeColor = AppColors.TextMuted, Location = new Point(20, 52), Size = new Size(460, 60), Font = AppColors.BodyFont, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        btnExportInventory = new Button { Text = "⬇️ Download Inventory CSV", Location = new Point(20, 140), Size = new Size(260, 40) };
        AppColors.StyleSuccessButton(btnExportInventory);
        btnExportInventory.Click += BtnExportInventory_Click;

        cardInv.Controls.Add(lblInvTitle);
        cardInv.Controls.Add(lblInvDesc);
        cardInv.Controls.Add(btnExportInventory);
        pnlExports.Controls.Add(cardInv);

        pnlBody.Controls.Add(pnlExports);

        // Responsive relayout
        void RelayoutReports()
        {
            int availWidth = Math.Max(pnlBody.ClientSize.Width - 10, 800);
            pnlCards.Width = availWidth;
            pnlExports.Width = availWidth;

            int cardGap = 16;
            int statCardWidth = Math.Max((availWidth - (cardGap * 3)) / 4, 230);
            foreach (Control c in pnlCards.Controls)
            {
                c.Width = statCardWidth;
            }

            int exportCardWidth = availWidth >= 900 ? (availWidth - 24) / 2 : availWidth;
            cardVisits.Width = exportCardWidth;
            cardInv.Width = exportCardWidth;
        }

        pnlBody.Resize += (s, e) => RelayoutReports();
        this.Resize += (s, e) => RelayoutReports();
        this.Load += (s, e) => RelayoutReports();

        // CRITICAL DOCKING SEQUENCE
        this.Controls.Add(pnlBody);
        this.Controls.Add(pnlHeader);

        pnlHeader.SendToBack();
        pnlBody.BringToFront();
    }

    private Panel CreateStatCard(string title, string initialVal, out Label lblVal, Color accent)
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
            Text = initialVal,
            Font = new Font("Segoe UI", 26f, FontStyle.Bold),
            ForeColor = AppColors.TextMain,
            Location = new Point(16, 38),
            AutoSize = true
        };

        pnl.Controls.Add(lblT);
        pnl.Controls.Add(lblVal);
        return pnl;
    }

    public void LoadReportData()
    {
        try
        {
            var stats = _service.GetDashboardStats();
            lblPatientsCount.Text = stats.TotalPatients.ToString();
            lblVisitsCount.Text = stats.VisitsToday.ToString();
            lblMedsCount.Text = stats.TotalMedicines.ToString();
            lblRestingCount.Text = stats.ActiveRestingPatients.ToString();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load report summary: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnExportVisits_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "CSV File (*.csv)|*.csv",
            FileName = $"Clinic_Visits_Report_{DateTime.Now:yyyyMMdd}.csv"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                byte[] bytes = _service.ExportVisitsCsv();
                File.WriteAllBytes(sfd.FileName, bytes);
                MessageBox.Show($"Visits report successfully exported to:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnExportInventory_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "CSV File (*.csv)|*.csv",
            FileName = $"Clinic_Inventory_Report_{DateTime.Now:yyyyMMdd}.csv"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                byte[] bytes = _service.ExportInventoryCsv();
                File.WriteAllBytes(sfd.FileName, bytes);
                MessageBox.Show($"Inventory report successfully exported to:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
