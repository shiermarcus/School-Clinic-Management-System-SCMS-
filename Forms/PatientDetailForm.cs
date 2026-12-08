using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class PatientDetailForm : Form
{
    private readonly ClinicService? _service;
    private readonly Patient? _existingPatient;

    // Prevents infinite loops between Age <-> DOB sync
    private bool _isSyncing;

    // Tracks whether the user has explicitly set an age (so we don't treat "0" as "not entered" on edit)
    private bool _ageHasBeenSet;

    // Set when the user enters an age; null means the DOB year is free to change
    private int? _lockedBirthYear;

    public Patient? SavedPatient { get; private set; }
    public bool RecordVisitRequested { get; private set; }

    public PatientDetailForm() : this(null!, null) { }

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

        // --- Blank initial state for NEW patient ---
        if (!isEdit)
        {
            _isSyncing = true;
            numAge.Minimum = 0;
            numAge.Value = 0;        // Blank appearance (shows "0" but treated as unset)
            dtpDob.ShowCheckBox = true;
            dtpDob.Checked = false;  // Hides/blanks the date
            _isSyncing = false;
        }

        // Wire KeyPress validators
        txtPatientCode.KeyPress += TxtDigitsOnly_KeyPress;
        txtContactPhone.KeyPress += TxtDigitsOnly_KeyPress;
        txtPatientCode.MaxLength = 11;
        txtContactPhone.MaxLength = 11;

        // Nurse RBAC: hide "Register & Record Visit" (Initial Consultation)
        bool isNurse = string.Equals(ClinicSession.CurrentUser?.Role, "Nurse", StringComparison.OrdinalIgnoreCase);
        if (isNurse)
        {
            btnSaveAndVisit.Visible = false;
        }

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
        if (_existingPatient == null) return;

        txtFullName.Text = _existingPatient.FullName;
        txtPatientCode.Text = _existingPatient.PatientCode;
        cmbPatientType.SelectedItem = _existingPatient.PatientType;

        // Program / GradeLevel
        if (cmbGradeLevel.Items.Contains(_existingPatient.GradeLevel))
        {
            cmbGradeLevel.SelectedItem = _existingPatient.GradeLevel;
        }
        else
        {
            var match = cmbGradeLevel.Items.Cast<string>().FirstOrDefault(i =>
                i.IndexOf(_existingPatient.GradeLevel, StringComparison.OrdinalIgnoreCase) >= 0 ||
                _existingPatient.GradeLevel.IndexOf(i, StringComparison.OrdinalIgnoreCase) >= 0);
            if (match != null)
                cmbGradeLevel.SelectedItem = match;
            else
            {
                cmbGradeLevel.Items.Add(_existingPatient.GradeLevel);
                cmbGradeLevel.SelectedItem = _existingPatient.GradeLevel;
            }
        }

        txtSection.Text = _existingPatient.Section;
        cmbGender.SelectedItem = _existingPatient.Gender;

        // Load age & DOB — suppress sync during load
        _isSyncing = true;
        try
        {
            int existingAge = Math.Max(0, _existingPatient.Age);
            numAge.Minimum = 0;
            numAge.Value = existingAge;
            _ageHasBeenSet = existingAge > 0;

            if (DateTime.TryParse(_existingPatient.DateOfBirth, out var dob))
            {
                dtpDob.ShowCheckBox = true;
                dtpDob.Value = dob;
                dtpDob.Checked = true;
            }
            else
            {
                dtpDob.ShowCheckBox = true;
                dtpDob.Checked = false;
            }
        }
        finally
        {
            _isSyncing = false;
        }

        cmbBloodType.SelectedItem = _existingPatient.BloodType;
        txtAllergies.Text = _existingPatient.KnownAllergies;
        txtMedicalNotes.Text = _existingPatient.MedicalNotes;
        txtContactName.Text = _existingPatient.EmergencyContactName;
        txtContactPhone.Text = _existingPatient.EmergencyContactPhone;
        txtContactRelation.Text = _existingPatient.EmergencyContactRelation;
    }

    // DOB picker changed → keep the locked year, then update Age
    private void DtpDob_ValueChanged(object? sender, EventArgs e)
    {
        if (_isSyncing || !dtpDob.Checked) return;

        _isSyncing = true;
        try
        {
            var birthDate = dtpDob.Value.Date;

            // Age was entered: undo any year change, keep the chosen month/day
            if (_lockedBirthYear is int year && birthDate.Year != year)
            {
                birthDate = BuildDate(year, birthDate.Month, birthDate.Day);
                dtpDob.Value = birthDate;
            }

            var today = DateTime.Today;
            int age = today.Year - birthDate.Year;
            if (birthDate > today.AddYears(-age)) age--;   // Birthday not yet this year

            numAge.Value = Math.Clamp(age, 0, (int)numAge.Maximum);
            _ageHasBeenSet = true;
        }
        finally
        {
            _isSyncing = false;
        }
    }

    // Age spinner changed → set DOB year and lock it
    private void NumAge_ValueChanged(object? sender, EventArgs e)
    {
        if (_isSyncing) return;

        int age = (int)numAge.Value;
        if (age <= 0)
        {
            _lockedBirthYear = null;   // Age cleared, so unlock the year
            return;
        }

        _isSyncing = true;
        try
        {
            var today = DateTime.Today;
            int month = dtpDob.Checked ? dtpDob.Value.Month : 1;
            int day = dtpDob.Checked ? dtpDob.Value.Day : 1;

            int year = today.Year - age;
            if (month > today.Month || (month == today.Month && day > today.Day))
                year--;   // Birthday not yet this year

            year = Math.Max(year, dtpDob.MinDate.Year);
            _lockedBirthYear = year;

            dtpDob.Value = BuildDate(year, month, day);
            dtpDob.Checked = true;
            _ageHasBeenSet = true;
        }
        finally
        {
            _isSyncing = false;
        }
    }

    // Handles Feb 29 in non-leap years
    private static DateTime BuildDate(int year, int month, int day) =>
        new DateTime(year, month, Math.Min(day, DateTime.DaysInMonth(year, month)));

    // --- Helper: collect patient fields from UI ---
    private Patient CollectPatientData()
    {
        var patient = _existingPatient ?? new Patient();
        patient.FullName = txtFullName.Text.Trim();
        patient.PatientCode = txtPatientCode.Text.Trim();
        patient.PatientType = cmbPatientType.SelectedItem?.ToString() ?? "Student";
        patient.GradeLevel = cmbGradeLevel.Text.Trim();
        patient.Section = txtSection.Text.Trim();
        patient.Gender = cmbGender.SelectedItem?.ToString() ?? "Female";
        patient.Age = (int)numAge.Value;
        patient.DateOfBirth = dtpDob.Checked ? dtpDob.Value.ToString("yyyy-MM-dd") : string.Empty;
        patient.BloodType = cmbBloodType.SelectedItem?.ToString() ?? "Unknown";
        patient.KnownAllergies = string.IsNullOrWhiteSpace(txtAllergies.Text) ? "None" : txtAllergies.Text.Trim();
        patient.MedicalNotes = txtMedicalNotes.Text.Trim();
        patient.EmergencyContactName = txtContactName.Text.Trim();
        patient.EmergencyContactPhone = txtContactPhone.Text.Trim();
        patient.EmergencyContactRelation = txtContactRelation.Text.Trim();
        return patient;
    }

    // --- KeyPress Handlers (digits only) ---
    private void TxtDigitsOnly_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            e.Handled = true;
    }

    // --- Validation ---
    private bool ValidateInputs()
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text))
        {
            ClinicMessage.Show("Please enter the patient's full name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFullName.Focus();
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtPatientCode.Text))
        {
            ClinicMessage.Show("Please enter the patient code or ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPatientCode.Focus();
            return false;
        }
        if (txtPatientCode.Text.Length > 0 && txtPatientCode.Text.Length != 11)
        {
            ClinicMessage.Show("Patient / Student ID must be exactly 11 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPatientCode.Focus();
            return false;
        }
        if (txtContactPhone.Text.Length > 0 && txtContactPhone.Text.Length != 11)
        {
            ClinicMessage.Show("Contact Phone Number must be exactly 11 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtContactPhone.Focus();
            return false;
        }
        return true;
    }

    // --- Confirmation shown only after the save succeeds ---
    private void ShowSavedMessage(string message) =>
        ClinicMessage.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        if (!ValidateInputs()) return;

        try
        {
            var patient = CollectPatientData();
            if (_existingPatient == null)
                SavedPatient = _service.CreatePatient(patient);
            else
            {
                _service.UpdatePatient(patient);
                SavedPatient = patient;
            }
            ShowSavedMessage(_existingPatient == null
                ? "Patient record has been saved successfully."
                : "Patient record has been updated successfully.");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            ClinicMessage.Show($"Failed to save patient: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSaveAndVisit_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;
        if (!ValidateInputs()) return;

        try
        {
            SavedPatient = _service.CreatePatient(CollectPatientData());
            ShowSavedMessage("Patient record has been saved successfully.");
            RecordVisitRequested = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            ClinicMessage.Show($"Failed to save patient: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnCancel_Click(object? sender, EventArgs e) => this.Close();
}
