using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class VisitsForm : UserControl
{
    private readonly ClinicService _service;
    private readonly UserAccount? _currentUser;
    private TextBox txtSearch = null!;
    private ComboBox cmbDispositionFilter = null!;
    private DataGridView gridVisits = null!;
    private Button btnNewVisit = null!;
    private Button btnUpdateStatus = null!;
    private Button btnRefresh = null!;
    private Label lblCount = null!;

    public VisitsForm(ClinicService service, UserAccount? currentUser = null)
    {
        _service = service;
        _currentUser = currentUser;
        InitializeComponent();
        LoadVisits();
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
            Text = "Clinic Consultations & Visits Log",
            Font = AppColors.HeaderFont,
            ForeColor = AppColors.TextMain,
            Location = new Point(0, 4),
            AutoSize = true
        };

        var lblSub = new Label
        {
            Text = "Track patient symptoms, vital signs, dispensed medicine, and clinic stays",
            Font = AppColors.SmallFont,
            ForeColor = AppColors.TextMuted,
            Location = new Point(2, 34),
            AutoSize = true
        };

        lblCount = new Label
        {
            Text = "Total: 0 visits",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = AppColors.Primary,
            BackColor = AppColors.PrimaryLight,
            Padding = new Padding(12, 6, 12, 6),
            Location = new Point(pnlHeader.Width - 160, 10),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            AutoSize = true
        };

        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Controls.Add(lblCount);

        // 2. ACTION & FILTER TOOLBAR PANEL
        var pnlToolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 54,
            BackColor = AppColors.BgMain,
            Padding = new Padding(0, 6, 0, 10)
        };

        txtSearch = new TextBox
        {
            Location = new Point(0, 8),
            Size = new Size(200, 32),
            Font = new Font("Segoe UI", 10f),
            PlaceholderText = "🔍  Search visit ID..."
        };
        txtSearch.TextChanged += (s, e) => FilterData();

        cmbDispositionFilter = new ComboBox
        {
            Location = new Point(210, 8),
            Size = new Size(150, 32),
            Font = new Font("Segoe UI", 9.5f),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbDispositionFilter.Items.AddRange(new object[] { "All Dispositions", "Returned to Class", "Sent Home", "Resting in Clinic", "Referred to Hospital", "Observation" });
        cmbDispositionFilter.SelectedIndex = 0;
        cmbDispositionFilter.SelectedIndexChanged += (s, e) => FilterData();

        btnRefresh = new Button
        {
            Text = "🔄 Refresh",
            Location = new Point(370, 7),
            Size = new Size(88, 33)
        };
        AppColors.StyleSecondaryButton(btnRefresh);
        btnRefresh.Click += (s, e) => LoadVisits();

        pnlToolbar.Controls.Add(txtSearch);
        pnlToolbar.Controls.Add(cmbDispositionFilter);
        pnlToolbar.Controls.Add(btnRefresh);

        // Right Action Buttons
        var pnlActionsRight = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Height = 44,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = AppColors.BgMain
        };

        var btnSlip = new Button { Text = "📄 Official Pass", Size = new Size(130, 33), Margin = new Padding(4, 7, 0, 0) };
        AppColors.StyleSuccessButton(btnSlip);
        btnSlip.Click += BtnSlip_Click;

        btnUpdateStatus = new Button { Text = "⏱️ Update Status", Size = new Size(140, 33), Margin = new Padding(4, 7, 0, 0) };
        AppColors.StyleSecondaryButton(btnUpdateStatus);
        btnUpdateStatus.Click += BtnUpdateStatus_Click;

        btnNewVisit = new Button { Text = "➕ Record Visit", Size = new Size(145, 33), Margin = new Padding(4, 7, 0, 0) };
        AppColors.StylePrimaryButton(btnNewVisit);
        btnNewVisit.Click += BtnNewVisit_Click;

        pnlActionsRight.Controls.Add(btnSlip);
        pnlActionsRight.Controls.Add(btnUpdateStatus);
        pnlActionsRight.Controls.Add(btnNewVisit);
        pnlToolbar.Controls.Add(pnlActionsRight);

        // 3. TABLE CARD CONTAINER
        var pnlGridCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(1)
        };
        pnlGridCard.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlGridCard.Width - 1, pnlGridCard.Height - 1);
        };

        gridVisits = new DataGridView
        {
            Dock = DockStyle.Fill
        };
        AppColors.StyleGrid(gridVisits);
        gridVisits.DoubleClick += (s, e) => BtnUpdateStatus_Click(s, e);
        gridVisits.CellPainting += GridVisits_CellPainting;

        pnlGridCard.Controls.Add(gridVisits);

        // CRITICAL DOCKING SEQUENCE
        this.Controls.Add(pnlGridCard);
        this.Controls.Add(pnlToolbar);
        this.Controls.Add(pnlHeader);

        pnlHeader.SendToBack();
        pnlToolbar.SendToBack();
        pnlGridCard.BringToFront();

        SetupColumns();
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
            e.PaintBackground(e.CellBounds, true);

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
                e.Graphics.FillRectangle(brush, pillX, pillY, pillW, pillH);

                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(disp, font, textBrush, new RectangleF(pillX, pillY, pillW, pillH), sf);
            }
            e.Handled = true;
        }
    }

    public void LoadVisits()
    {
        try
        {
            var visits = _service.GetAllVisits();
            ApplyListToGrid(visits);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading consultations: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FilterData()
    {
        string search = txtSearch.Text.Trim();
        if (search.StartsWith("🔍")) search = search.Replace("🔍", "").Trim();
        string disp = cmbDispositionFilter.SelectedItem?.ToString() ?? "All Dispositions";

        var list = _service.GetAllVisits(search: string.IsNullOrWhiteSpace(search) ? null : search);
        if (disp != "All Dispositions")
        {
            list = list.Where(v => string.Equals(v.Disposition, disp, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        ApplyListToGrid(list);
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

    private void BtnNewVisit_Click(object? sender, EventArgs e)
    {
        using var dlg = new NewVisitForm(_service, _currentUser);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadVisits();
        }
    }

    private void BtnUpdateStatus_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedVisit();
        if (selected == null)
        {
            MessageBox.Show("Please select a consultation record to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            MessageBox.Show("Please select a consultation visit from the table to view or print the official clinic pass.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new ClinicSlipForm(selected, _service, _currentUser);
        dlg.ShowDialog();
        LoadVisits();
    }
}

