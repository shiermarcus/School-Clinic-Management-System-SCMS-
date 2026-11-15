using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class PatientsForm : UserControl
{
    private readonly ClinicService _service;
    private bool _isArchivedView = false;

    public PatientsForm(ClinicService service)
    {
        _service = service;
        InitializeComponent();
        ConfigureRuntimeElements();
        LoadPatients();
    }

    private void ConfigureRuntimeElements()
    {
        bool isStaff = string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase);

        AppColors.StyleGrid(gridPatients);
        if (!isStaff)
        {
            gridPatients.DoubleClick += (s, e) => BtnEdit_Click(s, e);
        }
        txtSearch.TextChanged += (s, e) => FilterData();
        cmbTypeFilter.SelectedIndexChanged += (s, e) =>
        {
            _isArchivedView = cmbTypeFilter.SelectedItem?.ToString() == "Archived";
            UpdateButtonModes();
            FilterData();
        };

        if (!isStaff && !cmbTypeFilter.Items.Contains("Archived"))
            cmbTypeFilter.Items.Add("Archived");

        SetupColumns();
        ApplyRoleRestrictions();
    }

    private void ApplyRoleRestrictions()
    {
        bool isStaff = string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase);
        if (isStaff)
        {
            btnRecordVisit.Visible = false;
            btnEdit.Visible = false;
            btnDelete.Visible = false;
        }
    }

    private void UpdateButtonModes()
    {
        bool isStaff = string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase);
        if (isStaff)
        {
            btnRecordVisit.Visible = false;
            btnEdit.Visible = false;
            btnDelete.Visible = false;
            return;
        }

        if (_isArchivedView)
        {
            btnDelete.Text = "♻️ Restore";
            btnDelete.BackColor = Color.FromArgb(37, 99, 235); // blue
            btnEdit.Enabled = false;
            btnRecordVisit.Enabled = false;
        }
        else
        {
            btnDelete.Text = "📁 Archive";
            btnDelete.BackColor = Color.FromArgb(220, 38, 38); // red
            btnEdit.Enabled = true;
            btnRecordVisit.Enabled = true;
        }
    }

    private void PnlGridCard_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppColors.CardBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, pnlGridCard.Width - 1, pnlGridCard.Height - 1);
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
            var patients = _service.GetAllPatients(archivedOnly: false);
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
        bool archivedOnly = type == "Archived";

        try
        {
            var list = _service.GetAllPatients(
                search: string.IsNullOrWhiteSpace(search) ? null : search,
                archivedOnly: archivedOnly
            );

            if (!archivedOnly && type != "All Types")
            {
                list = list.Where(p => string.Equals(p.PatientType, type, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            ApplyListToGrid(list);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error filtering patients: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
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

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Staff accounts do not have permission to edit patient profiles.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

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

    private void BtnRecordVisit_Click(object? sender, EventArgs e)
    {
        if (string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Staff accounts do not have permission to diagnose patients or record visits.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selected = GetSelectedPatient();
        if (selected == null)
        {
            MessageBox.Show("Please select a patient from the list to record a visit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new NewVisitForm(_service, ClinicSession.CurrentUser, selected.Id);
        dlg.ShowDialog();
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Staff accounts do not have permission to archive or restore patients.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selected = GetSelectedPatient();

        // -- RESTORE mode --
        if (_isArchivedView)
        {
            if (selected == null)
            {
                MessageBox.Show("Please select an archived patient to restore.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var res = MessageBox.Show(
                $"Restore patient '{selected.FullName}' ({selected.PatientCode}) back to active records?",
                "Confirm Restore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                try
                {
                    _service.RestorePatient(selected.Id);
                    FilterData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to restore patient: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return;
        }

        // -- ARCHIVE mode --
        if (selected == null)
        {
            MessageBox.Show("Please select a patient to archive.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show(
            $"Archive patient '{selected.FullName}' ({selected.PatientCode})?\n\nThey will be hidden from active lists but can be restored later via the 'Archived' filter.",
            "Confirm Archive",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm == DialogResult.Yes)
        {
            try
            {
                _service.ArchivePatient(selected.Id);
                FilterData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to archive patient: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
