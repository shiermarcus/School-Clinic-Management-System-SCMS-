using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class VisitsForm : UserControl
{
    private readonly ClinicService _service;
    private readonly UserAccount? _currentUser;
    private bool _isArchivedView = false;

    public VisitsForm(ClinicService service, UserAccount? currentUser = null)
    {
        _service = service;
        _currentUser = currentUser;
        InitializeComponent();
        ConfigureRuntimeElements();
        LoadVisits();
    }

    private void ConfigureRuntimeElements()
    {
        lblCount = RoundedLabel.Upgrade(lblCount);   // rounded "Total: N" badge, slightly larger text
        SetupColumns();
        StyleSearchBox();

        bool isStaff = string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase);

        AppColors.StyleGrid(gridVisits);
        if (!isStaff)
        {
            gridVisits.DoubleClick += (s, e) => BtnUpdateStatus_Click(s, e);
        }
        gridVisits.CellPainting += GridVisits_CellPainting;

        if (!isStaff && !cmbDispositionFilter.Items.Contains("Archived"))
            cmbDispositionFilter.Items.Add("Archived");

        if (cmbDispositionFilter.SelectedIndex < 0)
            cmbDispositionFilter.SelectedIndex = 0;

        txtSearch.TextChanged += (s, e) => FilterData();
        cmbDispositionFilter.SelectedIndexChanged += (s, e) =>
        {
            _isArchivedView = cmbDispositionFilter.SelectedItem?.ToString() == "Archived";
            UpdateButtonModes();
            FilterData();
        };

        ApplyRoleRestrictions();
    }

    // Search bar: same size/row as the dropdown, aligned with the table (see SearchBoxStyler)
    private void StyleSearchBox() =>
        SearchBoxStyler.Apply(txtSearch, cmbDispositionFilter, "Search consultation...", pnlGridCard);

    private void ApplyRoleRestrictions()
    {
        bool isStaff = string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase);
        if (isStaff)
        {
            btnUpdateStatus.Visible = false;
            btnArchive.Visible = false;
        }
    }

    private void UpdateButtonModes()
    {
        bool isStaff = string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase);
        if (isStaff)
        {
            btnUpdateStatus.Visible = false;
            btnArchive.Visible = false;
            return;
        }

        if (_isArchivedView)
        {
            btnArchive.Text = "♻️ Restore";
            btnArchive.BackColor = Color.FromArgb(37, 99, 235); // blue
            btnUpdateStatus.Enabled = false;
        }
        else
        {
            btnArchive.Text = "📁 Archive";
            btnArchive.BackColor = Color.FromArgb(220, 38, 38); // red
            btnUpdateStatus.Enabled = true;
        }
    }

    private void PnlGridCard_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppColors.CardBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, pnlGridCard.Width - 1, pnlGridCard.Height - 1);
    }

    private void SetupColumns()
    {
        gridVisits.Columns.Clear();
        gridVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Visible = false });
        gridVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Code", HeaderText = "Visit ID", FillWeight = 85, MinimumWidth = 85 });
        gridVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "Date & Timing", FillWeight = 110, MinimumWidth = 100 });
        gridVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Patient", HeaderText = "Patient Name", FillWeight = 140, MinimumWidth = 120 });
        gridVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "TypeGrade", HeaderText = "Level / Section", FillWeight = 110, MinimumWidth = 100 });
        gridVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Complaint", HeaderText = "Chief Complaint", FillWeight = 160, MinimumWidth = 130 });
        gridVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Vitals", HeaderText = "Vital Signs", FillWeight = 110, MinimumWidth = 100 });
        gridVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Medicine", HeaderText = "Medicine Given", FillWeight = 120, MinimumWidth = 110 });
        gridVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Disposition", HeaderText = "Disposition", FillWeight = 130, MinimumWidth = 110 });
        gridVisits.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nurse", HeaderText = "Attending Nurse", FillWeight = 130, MinimumWidth = 110 });

        gridVisits.AllowUserToResizeRows = false;
        gridVisits.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        gridVisits.RowTemplate.Height = 50;
    }

    private void GridVisits_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.Graphics != null && e.RowIndex >= 0 && e.ColumnIndex == gridVisits.Columns["Disposition"].Index)
        {
            AppColors.PaintRowBackground(gridVisits, e);   // Keeps the row rounded

            string? disp = e.Value?.ToString();
            if (!string.IsNullOrEmpty(disp))
            {
                Color bgPill = AppColors.PrimaryLight;
                Color textPill = AppColors.PrimaryDark;

                if (disp.Contains("Resting") || disp.Contains("Bed Rest"))
                {
                    bgPill = AppColors.WarningLight;
                    textPill = AppColors.WarningText;
                }
                else if (disp.Contains("Hospital") || disp.Contains("Sent Home"))
                {
                    bgPill = AppColors.DangerLight;
                    textPill = AppColors.DangerText;
                }
                else if (disp.Contains("Returned to Class"))
                {
                    bgPill = AppColors.SuccessLight;
                    textPill = AppColors.SuccessText;
                }

                int pillW = 120;
                int pillH = 24;
                int pillX = e.CellBounds.X + 6;
                int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2;

                using var brush = new SolidBrush(bgPill);
                using var textBrush = new SolidBrush(textPill);
                using var font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // Fully rounded ends
                using var pill = new GraphicsPath();
                pill.AddArc(pillX, pillY, pillH, pillH, 90, 180);
                pill.AddArc(pillX + pillW - pillH, pillY, pillH, pillH, 270, 180);
                pill.CloseFigure();
                e.Graphics.FillPath(brush, pill);

                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(disp, font, textBrush, new RectangleF(pillX, pillY, pillW, pillH), sf);
            }
            e.Handled = true;
        }
    }

    public void LoadVisits()
    {
        FilterData();
    }

    private void FilterData()
    {
        string search = txtSearch.Text.Trim();
        if (search.StartsWith("🔍")) search = search.Replace("🔍", "").Trim();
        string disp = cmbDispositionFilter.SelectedItem?.ToString() ?? "All Dispositions";
        bool archivedOnly = disp == "Archived";

        try
        {
            var list = _service.GetAllVisits(
                search: string.IsNullOrWhiteSpace(search) ? null : search,
                archivedOnly: archivedOnly
            );

            if (!archivedOnly && disp != "All Dispositions")
            {
                list = list.Where(v => string.Equals(v.Disposition, disp, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            ApplyListToGrid(list);
        }
        catch (Exception ex)
        {
            ClinicMessage.Show($"Error filtering consultations: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyListToGrid(System.Collections.Generic.List<ClinicVisit> list)
    {
        gridVisits.Rows.Clear();
        foreach (var v in list)
        {
            string timeRange = string.IsNullOrWhiteSpace(v.TimeOut) ? $"{v.TimeIn} (Active)" : $"{v.TimeIn} - {v.TimeOut}";
            string vitalsStr = $"{v.TemperatureCelsius}°C, BP: {v.BloodPressure}";
            string medStr = string.IsNullOrWhiteSpace(v.MedicineName) ? "-" : $"{v.MedicineName} (x{v.MedicineQuantity})";

            int idx = gridVisits.Rows.Add(
                v.Id,
                v.VisitCode,
                $"{v.VisitDate:yyyy-MM-dd} {timeRange}",
                v.PatientName,
                $"{v.PatientType} - {v.GradeAndSection}",
                v.ChiefComplaint,
                vitalsStr,
                medStr,
                v.Disposition,
                v.AttendingNurse
            );
            gridVisits.Rows[idx].Tag = v;
        }
        lblCount.Text = $"Total: {list.Count} consultation(s)";
    }

    private ClinicVisit? GetSelectedVisit()
    {
        if (gridVisits.SelectedRows.Count == 0) return null;
        return gridVisits.SelectedRows[0].Tag as ClinicVisit;
    }

    private void BtnUpdateStatus_Click(object? sender, EventArgs e)
    {
        if (string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            ClinicMessage.Show("Staff accounts do not have permission to update patient visit status.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selected = GetSelectedVisit();
        if (selected == null)
        {
            ClinicMessage.Show("Please select a consultation record to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new UpdateDispositionForm(_service, selected);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadVisits();
        }
    }

    private void BtnSlip_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedVisit();
        if (selected == null)
        {
            ClinicMessage.Show("Please select a consultation visit from the table to view or print the official clinic pass.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new ClinicSlipForm(selected, _service, _currentUser);
        dlg.ShowDialog();
        LoadVisits();
    }

    private void BtnArchive_Click(object? sender, EventArgs e)
    {
        if (string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            ClinicMessage.Show("Staff accounts do not have permission to archive or restore consultation records.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selected = GetSelectedVisit();

        // -- RESTORE mode --
        if (_isArchivedView)
        {
            if (selected == null)
            {
                ClinicMessage.Show("Please select an archived consultation visit to restore.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var res = ClinicMessage.Show(
                $"Restore consultation visit '{selected.VisitCode}' for {selected.PatientName} back to active records?",
                "Confirm Restore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                try
                {
                    _service.RestoreVisit(selected.Id);
                    FilterData();
                }
                catch (Exception ex)
                {
                    ClinicMessage.Show($"Failed to restore consultation visit: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return;
        }

        // -- ARCHIVE mode --
        if (selected == null)
        {
            ClinicMessage.Show("Please select a consultation visit to archive.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = ClinicMessage.Show(
            $"Archive consultation visit '{selected.VisitCode}' ({selected.PatientName})?\n\nIt will be hidden from the active log but can be restored later via the 'Archived' filter.",
            "Confirm Archive",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm == DialogResult.Yes)
        {
            try
            {
                _service.ArchiveVisit(selected.Id);
                FilterData();
            }
            catch (Exception ex)
            {
                ClinicMessage.Show($"Failed to archive consultation visit: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
