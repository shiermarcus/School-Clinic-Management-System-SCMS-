using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class PatientsForm : UserControl
{
    private readonly ClinicService _service;
    private TextBox txtSearch = null!;
    private ComboBox cmbTypeFilter = null!;
    private DataGridView gridPatients = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnDelete = null!;
    private Button btnRefresh = null!;
    private Label lblCount = null!;

    public PatientsForm(ClinicService service)
    {
        _service = service;
        InitializeComponent();
        LoadPatients();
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
            Text = "Patients & Student Directory",
            Font = AppColors.HeaderFont,
            ForeColor = AppColors.TextMain,
            Location = new Point(0, 4),
            AutoSize = true
        };

        var lblSub = new Label
        {
            Text = "Manage student, faculty, and school staff medical profiles",
            Font = AppColors.SmallFont,
            ForeColor = AppColors.TextMuted,
            Location = new Point(2, 34),
            AutoSize = true
        };

        lblCount = new Label
        {
            Text = "Total: 0 patients",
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
            Size = new Size(220, 32),
            Font = new Font("Segoe UI", 10f),
            PlaceholderText = "🔍  Search patient..."
        };
        txtSearch.TextChanged += (s, e) => FilterData();

        cmbTypeFilter = new ComboBox
        {
            Location = new Point(230, 8),
            Size = new Size(135, 32),
            Font = new Font("Segoe UI", 9.5f),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbTypeFilter.Items.AddRange(new object[] { "All Types", "Student", "Faculty", "Staff", "Visitor" });
        cmbTypeFilter.SelectedIndex = 0;
        cmbTypeFilter.SelectedIndexChanged += (s, e) => FilterData();

        btnRefresh = new Button
        {
            Text = "🔄 Refresh",
            Location = new Point(375, 7),
            Size = new Size(88, 33)
        };
        AppColors.StyleSecondaryButton(btnRefresh);
        btnRefresh.Click += (s, e) => LoadPatients();

        pnlToolbar.Controls.Add(txtSearch);
        pnlToolbar.Controls.Add(cmbTypeFilter);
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

        btnDelete = new Button { Text = "🗑️ Delete", Size = new Size(88, 33), Margin = new Padding(4, 7, 0, 0) };
        AppColors.StyleDangerButton(btnDelete);
        btnDelete.Click += BtnDelete_Click;

        btnEdit = new Button { Text = "✏️ Edit", Size = new Size(80, 33), Margin = new Padding(4, 7, 0, 0) };
        AppColors.StyleSecondaryButton(btnEdit);
        btnEdit.Click += BtnEdit_Click;

        btnAdd = new Button { Text = "➕ Add Patient", Size = new Size(135, 33), Margin = new Padding(4, 7, 0, 0) };
        AppColors.StylePrimaryButton(btnAdd);
        btnAdd.Click += BtnAdd_Click;

        pnlActionsRight.Controls.Add(btnDelete);
        pnlActionsRight.Controls.Add(btnEdit);
        pnlActionsRight.Controls.Add(btnAdd);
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

        gridPatients = new DataGridView
        {
            Dock = DockStyle.Fill
        };
        AppColors.StyleGrid(gridPatients);
        gridPatients.DoubleClick += (s, e) => BtnEdit_Click(s, e);
        pnlGridCard.Controls.Add(gridPatients);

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
        gridPatients.Columns.Clear();
        gridPatients.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Visible = false });
        gridPatients.Columns.Add(new DataGridViewTextBoxColumn { Name = "Code", HeaderText = "Patient ID", FillWeight = 90, MinimumWidth = 90 });
        gridPatients.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Full Name", FillWeight = 160, MinimumWidth = 140 });
        gridPatients.Columns.Add(new DataGridViewTextBoxColumn { Name = "Type", HeaderText = "Classification", FillWeight = 95, MinimumWidth = 85 });
        gridPatients.Columns.Add(new DataGridViewTextBoxColumn { Name = "GradeSection", HeaderText = "Grade & Section", FillWeight = 120, MinimumWidth = 110 });
        gridPatients.Columns.Add(new DataGridViewTextBoxColumn { Name = "Gender", HeaderText = "Gender", FillWeight = 70, MinimumWidth = 65 });
        gridPatients.Columns.Add(new DataGridViewTextBoxColumn { Name = "Age", HeaderText = "Age", FillWeight = 55, MinimumWidth = 50 });
        gridPatients.Columns.Add(new DataGridViewTextBoxColumn { Name = "Allergies", HeaderText = "Known Allergies", FillWeight = 130, MinimumWidth = 110 });
        gridPatients.Columns.Add(new DataGridViewTextBoxColumn { Name = "EmergencyContact", HeaderText = "Emergency Contact", FillWeight = 160, MinimumWidth = 140 });

        gridPatients.AllowUserToResizeRows = false;
        gridPatients.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        gridPatients.RowTemplate.Height = 50;
    }

    public void LoadPatients()
    {
        try
        {
            var patients = _service.GetAllPatients();
            ApplyListToGrid(patients);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading patients: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FilterData()
    {
        string search = txtSearch.Text.Trim();
        string type = cmbTypeFilter.SelectedItem?.ToString() ?? "All Types";

        var list = _service.GetAllPatients(string.IsNullOrWhiteSpace(search) ? null : search);
        if (type != "All Types")
        {
            list = list.Where(p => string.Equals(p.PatientType, type, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        ApplyListToGrid(list);
    }

    private void ApplyListToGrid(System.Collections.Generic.List<Patient> list)
    {
        gridPatients.Rows.Clear();
        foreach (var p in list)
        {
            int idx = gridPatients.Rows.Add(
                p.Id,
                p.PatientCode,
                p.FullName,
                p.PatientType,
                $"{p.GradeLevel} - {p.Section}",
                p.Gender,
                p.Age,
                p.KnownAllergies,
                string.IsNullOrWhiteSpace(p.EmergencyContactName) ? "-" : $"{p.EmergencyContactName} ({p.EmergencyContactPhone})"
            );
            gridPatients.Rows[idx].Tag = p;
        }
        lblCount.Text = $"Total: {list.Count} patient(s)";
    }

    private Patient? GetSelectedPatient()
    {
        if (gridPatients.SelectedRows.Count == 0) return null;
        return gridPatients.SelectedRows[0].Tag as Patient;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var dlg = new PatientDetailForm(_service);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadPatients();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedPatient();
        if (selected == null)
        {
            MessageBox.Show("Please select a patient from the list to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new PatientDetailForm(_service, selected);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadPatients();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedPatient();
        if (selected == null)
        {
            MessageBox.Show("Please select a patient to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var res = MessageBox.Show(
            $"Are you sure you want to delete patient '{selected.FullName}' ({selected.PatientCode})?\n\nThis will also remove all their consultation records.",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (res == DialogResult.Yes)
        {
            try
            {
                _service.DeletePatient(selected.Id);
                LoadPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete patient: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
