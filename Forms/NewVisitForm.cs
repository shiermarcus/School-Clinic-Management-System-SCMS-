using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class NewVisitForm : Form
{
    private readonly ClinicService _service;
    private readonly string _nurseName;
    private readonly int? _preselectedPatientId;

    public ClinicVisit? CreatedVisit { get; private set; }

    public NewVisitForm(ClinicService service, UserAccount? currentUser = null, int? preselectedPatientId = null)
    {
        _service = service;
        var user = currentUser ?? ClinicSession.CurrentUser;
        _nurseName = !string.IsNullOrWhiteSpace(user?.FullName) ? user.FullName : (user?.Username ?? "Nurse Joyce Alcantara, RN");
        _preselectedPatientId = preselectedPatientId;
        InitializeComponent();
        ConfigureRuntimeElements();
        LoadPatientsAndMedicines();
    }

    private void ConfigureRuntimeElements()
    {
        // Attending Nurse — always auto-filled and locked
        txtNurse.Text = _nurseName;
        txtNurse.ReadOnly = true;
        txtNurse.BackColor = Color.FromArgb(241, 245, 249);
        txtNurse.TabStop = false;

        // Time In — blank by default; only stamp if opened from a workflow context
        txtTimeIn.Text = string.Empty;
        txtTimeIn.PlaceholderText = "e.g. 09:30 AM";

        // Wire KeyPress validators
        txtTimeIn.KeyPress  += TxtTimeInOut_KeyPress;
        txtTimeOut.KeyPress += TxtTimeInOut_KeyPress;
        txtBP.KeyPress      += TxtBP_KeyPress;

        // Nurse RBAC: Physical Assessment / Medical Diagnosis is reserved for Doctor (Admin)
        bool isNurse = string.Equals(ClinicSession.CurrentUser?.Role, "Nurse", StringComparison.OrdinalIgnoreCase);
        if (isNurse)
        {
            txtPhysicalAssessment.ReadOnly = true;
            txtPhysicalAssessment.BackColor = SystemColors.Control;
            txtPhysicalAssessment.TabStop = false;
            txtPhysicalAssessment.PlaceholderText = "Doctor Only — Pending Doctor Review";
        }

        AppColors.ApplyAppIcon(this);
    }

    // Allow: digits, ':', space, 'A','P','M' (am/pm), control chars
    private void TxtTimeInOut_KeyPress(object? sender, KeyPressEventArgs e)
    {
        char c = char.ToUpperInvariant(e.KeyChar);
        bool allowed = char.IsControl(e.KeyChar)
                    || char.IsDigit(e.KeyChar)
                    || c == ':'
                    || c == ' '
                    || c == 'A'
                    || c == 'P'
                    || c == 'M';
        if (!allowed) e.Handled = true;
    }

    // Allow: digits, '/', control chars  (e.g. 120/80)
    private void TxtBP_KeyPress(object? sender, KeyPressEventArgs e)
    {
        bool allowed = char.IsControl(e.KeyChar)
                    || char.IsDigit(e.KeyChar)
                    || e.KeyChar == '/';
        if (!allowed) e.Handled = true;
    }

    private void PnlIcon_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var f = new Font("Segoe UI", 16f, FontStyle.Bold);
        using var b = new SolidBrush(Color.White);
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        e.Graphics.DrawString("🩺", f, b, new RectangleF(0, 0, pnlIcon.Width, pnlIcon.Height), sf);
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

    private void LoadPatientsAndMedicines()
    {
        var patients = _service.GetAllPatients();
        cmbPatients.DisplayMember = "DisplayName";
        cmbPatients.ValueMember = "Id";

        var patientItems = patients.Select(p => new {
            Id = p.Id,
            DisplayName = $"{p.FullName} ({p.PatientCode} - {p.GradeLevel} {p.Section})"
        }).ToList();

        // Suppress automatic selection of first item — bind via DataSource
        cmbPatients.DataSource = null;
        cmbPatients.DataSource = patientItems;

        if (_preselectedPatientId.HasValue && patientItems.Any(p => p.Id == _preselectedPatientId.Value))
        {
            // A specific patient was passed in (from "Record Visit" or "Register & Record Visit")
            cmbPatients.SelectedValue = _preselectedPatientId.Value;

            // Auto-stamp Time In only when a patient is pre-selected (workflow context)
            txtTimeIn.Text = DateTime.Now.ToString("hh:mm tt");
        }
        else
        {
            // No preselected patient — leave combo and time blank for manual entry
            cmbPatients.SelectedIndex = -1;
        }

        // Medicine dropdown
        var meds = _service.GetAllMedicines();
        var medItems = new System.Collections.Generic.List<object>();
        medItems.Add(new { Id = 0, DisplayName = "-- No Medicine Given --", Stock = 0 });
        foreach (var m in meds)
        {
            medItems.Add(new { Id = m.Id, DisplayName = $"{m.BrandName} ({m.GenericName} {m.Dosage}) - Stock: {m.CurrentStock} {m.Unit}", Stock = m.CurrentStock });
        }
        cmbMedicine.DisplayMember = "DisplayName";
        cmbMedicine.ValueMember = "Id";
        cmbMedicine.DataSource = medItems;
    }

    private void BtnNewPatientQuick_Click(object? sender, EventArgs e)
    {
        using var dlg = new PatientDetailForm(_service);
        if (dlg.ShowDialog() == DialogResult.OK && dlg.SavedPatient != null)
        {
            // Reload the patients dropdown and automatically select the newly created patient
            var patients = _service.GetAllPatients();
            var patientItems = patients.Select(p => new {
                Id = p.Id,
                DisplayName = $"{p.FullName} ({p.PatientCode} - {p.GradeLevel} {p.Section})"
            }).ToList();

            cmbPatients.DataSource = patientItems;
            cmbPatients.SelectedValue = dlg.SavedPatient.Id;
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (cmbPatients.SelectedValue == null || cmbPatients.SelectedIndex < 0)
        {
            ClinicMessage.Show("Please select a patient.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            cmbPatients.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtChiefComplaint.Text))
        {
            ClinicMessage.Show("Please enter the chief complaint / reason for visit.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtChiefComplaint.Focus();
            return;
        }

        // Auto-stamp Time In if the user left it blank
        if (string.IsNullOrWhiteSpace(txtTimeIn.Text))
            txtTimeIn.Text = DateTime.Now.ToString("hh:mm tt");

        int patientId = (int)cmbPatients.SelectedValue;
        int? medId = null;
        int medQty = (int)numMedQty.Value;

        if (cmbMedicine.SelectedValue is int selectedMedId && selectedMedId > 0)
        {
            medId = selectedMedId;
            if (medQty <= 0)
            {
                ClinicMessage.Show("Please enter the quantity of medicine dispensed (must be greater than 0).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numMedQty.Focus();
                return;
            }
        }

        var dto = new CreateVisitDto
        {
            PatientId = patientId,
            TimeIn = txtTimeIn.Text.Trim(),
            TimeOut = txtTimeOut.Text.Trim(),
            ChiefComplaint = txtChiefComplaint.Text.Trim(),
            TemperatureCelsius = (double)numTemp.Value,
            BloodPressure = txtBP.Text.Trim(),
            PulseRate = (int)numPulse.Value,
            RespiratoryRate = (int)numRR.Value,
            OxygenSaturation = (int)numO2.Value,
            PhysicalAssessment = txtPhysicalAssessment.Text.Trim(),
            TreatmentGiven = txtTreatment.Text.Trim(),
            MedicineId = medId,
            MedicineQuantity = medQty,
            Disposition = cmbDisposition.SelectedItem?.ToString() ?? "Returned to Class",
            AttendingNurse = txtNurse.Text.Trim(),
            Remarks = txtRemarks.Text.Trim()
        };

        try
        {
            CreatedVisit = _service.CreateVisit(dto);
            var res = ClinicMessage.Show(
                $"Consultation recorded successfully!\nVisit Code: {CreatedVisit.VisitCode}\n\nWould you like to view and print the Official Clinic Pass / Excuse Slip now?",
                "Consultation Saved",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                using var slip = new ClinicSlipForm(CreatedVisit, _service, new UserAccount { FullName = _nurseName });
                slip.ShowDialog();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            ClinicMessage.Show($"Failed to record visit: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}
