using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class ReportsForm : UserControl
{
    private readonly ClinicService _service;
    private Label lblVisitsCount = null!;
    private Label lblPatientsCount = null!;
    private Label lblMedsCount = null!;
    private Label lblRestingCount = null!;

    public ReportsForm(ClinicService service)
    {
        _service = service;
        InitializeComponent();
        ConfigureRuntimeElements();
        LoadReportData();
    }

    private void ConfigureRuntimeElements()
    {
        pnlCards.Controls.Add(CreateStatCard("TOTAL PATIENTS", "0", out lblPatientsCount, AppColors.Primary));
        pnlCards.Controls.Add(CreateStatCard("CONSULTATIONS LOGGED", "0", out lblVisitsCount, Color.FromArgb(59, 130, 246)));
        pnlCards.Controls.Add(CreateStatCard("PHARMACY ITEMS", "0", out lblMedsCount, AppColors.Success));
        pnlCards.Controls.Add(CreateStatCard("RESTING CASES TODAY", "0", out lblRestingCount, AppColors.Warning));

        bool isStaff = string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase);
        if (isStaff)
        {
            btnExportVisits.Enabled = false;
            btnExportInventory.Enabled = false;
            btnExportVisits.Text = "🔒 Restricted (Staff)";
            btnExportInventory.Text = "🔒 Restricted (Staff)";
        }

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
    }

    private void CardVisits_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppColors.CardBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, cardVisits.Width - 1, cardVisits.Height - 1);
        using var accentBrush = new SolidBrush(AppColors.Primary);
        e.Graphics.FillRectangle(accentBrush, 0, 0, cardVisits.Width, 4);
    }

    private void CardInv_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppColors.CardBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, cardInv.Width - 1, cardInv.Height - 1);
        using var accentBrush = new SolidBrush(AppColors.Success);
        e.Graphics.FillRectangle(accentBrush, 0, 0, cardInv.Width, 4);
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
        if (string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Staff accounts do not have permission to export reports.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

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
        if (string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Staff accounts do not have permission to export reports.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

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
