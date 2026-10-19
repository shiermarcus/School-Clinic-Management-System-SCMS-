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

    public PatientsForm(ClinicService service)
    {
        _service = service;
        InitializeComponent();
        ConfigureRuntimeElements();
        LoadPatients();
    }

    private void ConfigureRuntimeElements()
    {
        AppColors.StyleGrid(gridPatients);
        gridPatients.DoubleClick += (s, e) => BtnEdit_Click(s, e);
        txtSearch.TextChanged += (s, e) => FilterData();
        cmbTypeFilter.SelectedIndexChanged += (s, e) => FilterData();
        SetupColumns();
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
