using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class PatientDetailForm : Form
{
    private readonly ClinicService? _service;
    private readonly Patient? _existingPatient;
    private bool _isUpdatingDate;

    public Patient? SavedPatient { get; private set; }
    public bool RecordVisitRequested { get; private set; }

    public PatientDetailForm() : this(null!, null)
    {
    }

    public PatientDetailForm(ClinicService service, Patient? existing = null)
    {
        _service = service;
        _existingPatient = existing;
        InitializeComponent();
        ConfigureRuntimeElements();
        if (_service != null)
        {
            LoadData();
        }
    }

    private void ConfigureRuntimeElements()
    {
        bool isEdit = _existingPatient != null;
        this.Text = isEdit ? "Edit Patient Information" : "Register New Patient";
        lblTitle.Text = isEdit ? $"Edit: {_existingPatient!.FullName} ({_existingPatient.PatientCode})" : "Register New Patient Record";
        lblSub.Text = isEdit ? "Update personal details, academic program, medical history, and emergency contacts" : "Create a medical record file for a student, faculty member, or staff";
        btnSave.Text = isEdit ? "💾 Update Patient" : "💾 Register Patient";
        btnSaveAndVisit.Visible = !isEdit;

        AppColors.ApplyAppIcon(this);
    }

    private void PnlIcon_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var f = new Font("Segoe UI", 16f, FontStyle.Bold);
        using var b = new SolidBrush(Color.White);
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        e.Graphics.DrawString("👤", f, b, new RectangleF(0, 0, pnlIcon.Width, pnlIcon.Height), sf);
    }

    private void PnlFooter_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppColors.CardBorder, 1);
        e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
    }

    private void Card_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is Panel pnl)
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
        }
    }

    private void LoadData()
    {
        if (_existingPatient != null)
        {
            txtFullName.Text = _existingPatient.FullName;
            txtPatientCode.Text = _existingPatient.PatientCode;
            cmbPatientType.SelectedItem = _existingPatient.PatientType;
            if (cmbGradeLevel.Items.Contains(_existingPatient.GradeLevel))
            {
                cmbGradeLevel.SelectedItem = _existingPatient.GradeLevel;
            }
            else
            {
                // Try fuzzy/acronym match (e.g. "BSIT", "SCS - BSIT")
                var match = cmbGradeLevel.Items.Cast<string>().FirstOrDefault(i =>
                    i.IndexOf(_existingPatient.GradeLevel, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    _existingPatient.GradeLevel.IndexOf(i, StringComparison.OrdinalIgnoreCase) >= 0);
                if (match != null)
                {
                    cmbGradeLevel.SelectedItem = match;
                }
                else if (cmbGradeLevel.Items.Count > 0)
                {
                    cmbGradeLevel.Items.Add(_existingPatient.GradeLevel);
                    cmbGradeLevel.SelectedItem = _existingPatient.GradeLevel;
                }
            }
            txtSection.Text = _existingPatient.Section;
            cmbGender.SelectedItem = _existingPatient.Gender;
            numAge.Value = Math.Max(1, _existingPatient.Age);
            if (DateTime.TryParse(_existingPatient.DateOfBirth, out var dob))
                dtpDob.Value = dob;
            cmbBloodType.SelectedItem = _existingPatient.BloodType;
            txtAllergies.Text = _existingPatient.KnownAllergies;
            txtMedicalNotes.Text = _existingPatient.MedicalNotes;
            txtContactName.Text = _existingPatient.EmergencyContactName;
            txtContactPhone.Text = _existingPatient.EmergencyContactPhone;
            txtContactRelation.Text = _existingPatient.EmergencyContactRelation;
        }
    }

    private void DtpDob_ValueChanged(object? sender, EventArgs e)
    {
        if (_isUpdatingDate) return;

        try
        {
            _isUpdatingDate = true;
            var birthDate = dtpDob.Value;
            var today = DateTime.Today;
            int calculatedAge = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-calculatedAge))
            {
                calculatedAge--;
            }

            calculatedAge = Math.Clamp(calculatedAge, (int)numAge.Minimum, (int)numAge.Maximum);
            numAge.Value = calculatedAge;
        }
        finally
        {
            _isUpdatingDate = false;
        }
    }

    private void NumAge_ValueChanged(object? sender, EventArgs e)
    {
        if (_isUpdatingDate) return;

        try
        {
            _isUpdatingDate = true;
            int targetAge = (int)numAge.Value;
            int currentYear = DateTime.Today.Year;
            int calculatedBirthYear = currentYear - targetAge;

            int day = Math.Min(dtpDob.Value.Day, DateTime.DaysInMonth(calculatedBirthYear, dtpDob.Value.Month));
            var newDate = new DateTime(calculatedBirthYear, dtpDob.Value.Month, day);

            if (newDate > dtpDob.MaxDate) newDate = dtpDob.MaxDate;
            if (newDate < dtpDob.MinDate) newDate = dtpDob.MinDate;

            dtpDob.Value = newDate;
        }
        finally
        {
            _isUpdatingDate = false;
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;

        if (string.IsNullOrWhiteSpace(txtFullName.Text))
        {
            MessageBox.Show("Please enter the patient's full name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFullName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtPatientCode.Text))
        {
            MessageBox.Show("Please enter the patient code or ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPatientCode.Focus();
            return;
        }

        var patient = _existingPatient ?? new Patient();
        patient.FullName = txtFullName.Text.Trim();
        patient.PatientCode = txtPatientCode.Text.Trim();
        patient.PatientType = cmbPatientType.SelectedItem?.ToString() ?? "Student";
        patient.GradeLevel = cmbGradeLevel.Text.Trim();
        patient.Section = txtSection.Text.Trim();
        patient.Gender = cmbGender.SelectedItem?.ToString() ?? "Female";
        patient.Age = (int)numAge.Value;
        patient.DateOfBirth = dtpDob.Value.ToString("yyyy-MM-dd");
        patient.BloodType = cmbBloodType.SelectedItem?.ToString() ?? "Unknown";
        patient.KnownAllergies = string.IsNullOrWhiteSpace(txtAllergies.Text) ? "None" : txtAllergies.Text.Trim();
        patient.MedicalNotes = txtMedicalNotes.Text.Trim();
        patient.EmergencyContactName = txtContactName.Text.Trim();
        patient.EmergencyContactPhone = txtContactPhone.Text.Trim();
        patient.EmergencyContactRelation = txtContactRelation.Text.Trim();

        try
        {
            if (_existingPatient == null)
            {
                SavedPatient = _service.CreatePatient(patient);
            }
            else
            {
                _service.UpdatePatient(patient);
                SavedPatient = patient;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to save patient: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSaveAndVisit_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;

        if (string.IsNullOrWhiteSpace(txtFullName.Text))
        {
            MessageBox.Show("Please enter the patient's full name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFullName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtPatientCode.Text))
        {
            MessageBox.Show("Please enter the patient code or ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPatientCode.Focus();
            return;
        }

        var patient = _existingPatient ?? new Patient();
        patient.FullName = txtFullName.Text.Trim();
        patient.PatientCode = txtPatientCode.Text.Trim();
        patient.PatientType = cmbPatientType.SelectedItem?.ToString() ?? "Student";
        patient.GradeLevel = cmbGradeLevel.Text.Trim();
        patient.Section = txtSection.Text.Trim();
        patient.Gender = cmbGender.SelectedItem?.ToString() ?? "Female";
        patient.Age = (int)numAge.Value;
        patient.DateOfBirth = dtpDob.Value.ToString("yyyy-MM-dd");
        patient.BloodType = cmbBloodType.SelectedItem?.ToString() ?? "Unknown";
        patient.KnownAllergies = string.IsNullOrWhiteSpace(txtAllergies.Text) ? "None" : txtAllergies.Text.Trim();
        patient.MedicalNotes = txtMedicalNotes.Text.Trim();
        patient.EmergencyContactName = txtContactName.Text.Trim();
        patient.EmergencyContactPhone = txtContactPhone.Text.Trim();
        patient.EmergencyContactRelation = txtContactRelation.Text.Trim();

        try
        {
            SavedPatient = _service.CreatePatient(patient);
            RecordVisitRequested = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to save patient: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}
