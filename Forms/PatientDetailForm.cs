using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class PatientDetailForm : Form
{
    private readonly ClinicService _service;
    private readonly Patient? _existingPatient;

    private TextBox txtFullName = null!;
    private TextBox txtPatientCode = null!;
    private ComboBox cmbPatientType = null!;
    private ComboBox cmbGradeLevel = null!;
    private TextBox txtSection = null!;
    private ComboBox cmbGender = null!;
    private NumericUpDown numAge = null!;
    private DateTimePicker dtpDob = null!;
    private ComboBox cmbBloodType = null!;
    private TextBox txtAllergies = null!;
    private TextBox txtContactName = null!;
    private TextBox txtContactPhone = null!;
    private TextBox txtContactRelation = null!;
    private TextBox txtMedicalNotes = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;
    private bool _isUpdatingDate;

    public Patient? SavedPatient { get; private set; }

    public PatientDetailForm(ClinicService service, Patient? existing = null)
    {
        _service = service;
        _existingPatient = existing;
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        bool isEdit = _existingPatient != null;
        this.Text = isEdit ? "Edit Patient Information" : "Register New Patient";
        this.Size = new Size(740, 780);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = AppColors.BgMain;
        this.Font = AppColors.BodyFont;
        AppColors.ApplyAppIcon(this);

        // 1. TOP HEADER PANEL
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 70,
            BackColor = AppColors.SidebarBg,
            Padding = new Padding(24, 12, 24, 12)
        };

        var pnlIcon = new Panel
        {
            Size = new Size(42, 42),
            Location = new Point(20, 14),
            BackColor = AppColors.Primary
        };
        pnlIcon.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var f = new Font("Segoe UI", 16f, FontStyle.Bold);
            using var b = new SolidBrush(Color.White);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString(isEdit ? "✎" : "👤", f, b, new RectangleF(0, 0, pnlIcon.Width, pnlIcon.Height), sf);
        };

        var lblTitle = new Label
        {
            Text = isEdit ? $"Edit Patient: {_existingPatient!.FullName}" : "Register New Patient / Student",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(72, 14),
            AutoSize = true,
            UseMnemonic = false
        };

        var lblSub = new Label
        {
            Text = isEdit ? "Update personal information, medical history, and emergency contact" : "Add a new student, faculty member, or staff to the clinic health directory",
            Font = AppColors.SmallFont,
            ForeColor = AppColors.SidebarTextMuted,
            Location = new Point(74, 38),
            AutoSize = true,
            UseMnemonic = false
        };

        pnlHeader.Controls.Add(pnlIcon);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);

        // 2. BOTTOM FOOTER PANEL
        var pnlFooter = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 65,
            BackColor = Color.White,
            Padding = new Padding(24, 12, 24, 12)
        };
        pnlFooter.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
        };

        btnSave = new Button
        {
            Text = isEdit ? "💾 Update Patient" : "💾 Save Patient",
            Size = new Size(155, 38),
            Location = new Point(pnlFooter.Width - 280, 13),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            UseMnemonic = false
        };
        AppColors.StylePrimaryButton(btnSave);
        btnSave.Click += BtnSave_Click;

        btnCancel = new Button
        {
            Text = "Cancel",
            Size = new Size(100, 38),
            Location = new Point(pnlFooter.Width - 115, 13),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            UseMnemonic = false
        };
        AppColors.StyleSecondaryButton(btnCancel);
        btnCancel.Click += (s, e) => this.Close();

        pnlFooter.Controls.Add(btnSave);
        pnlFooter.Controls.Add(btnCancel);

        // 3. SCROLLABLE BODY PANEL
        var pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = AppColors.BgMain,
            Padding = new Padding(24, 20, 24, 25)
        };

        int cardW = 670;
        int curY = 15;

        // SECTION 1: Personal Information Card
        var card1 = CreateCard(cardW, 230);
        card1.Location = new Point(20, curY);

        var lblSec1 = new Label { Text = "👤  PERSONAL & ACADEMIC INFORMATION", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = AppColors.Primary, Location = new Point(18, 14), AutoSize = true, UseMnemonic = false };
        card1.Controls.Add(lblSec1);

        int cy = 42;
        // Full Name & Code
        card1.Controls.Add(new Label { Text = "Full Name *", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card1.Controls.Add(new Label { Text = "Patient / Student ID *", Location = new Point(345, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        txtFullName = new TextBox { Location = new Point(18, cy), Size = new Size(305, 28), Font = new Font("Segoe UI", 9.5f) };
        txtPatientCode = new TextBox { Location = new Point(345, cy), Size = new Size(305, 28), Font = new Font("Segoe UI", 9.5f) };
        card1.Controls.Add(txtFullName);
        card1.Controls.Add(txtPatientCode);
        cy += 36;

        // Type & Grade
        card1.Controls.Add(new Label { Text = "Patient Type *", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card1.Controls.Add(new Label { Text = "Grade Level / Department *", Location = new Point(345, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        cmbPatientType = new ComboBox { Location = new Point(18, cy), Size = new Size(305, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
        cmbPatientType.Items.AddRange(new object[] { "Student", "Faculty", "Staff", "Visitor" });
        cmbPatientType.SelectedIndex = 0;

        cmbGradeLevel = new ComboBox { Location = new Point(345, cy), Size = new Size(305, 28), Font = new Font("Segoe UI", 9.5f) };
        cmbGradeLevel.Items.AddRange(new object[] { "Grade 7", "Grade 8", "Grade 9", "Grade 10", "Grade 11", "Grade 12", "SCS - BSIT", "SCS - BSCS", "College of Education", "College of Business", "Faculty / Staff" });
        card1.Controls.Add(cmbPatientType);
        card1.Controls.Add(cmbGradeLevel);
        cy += 36;

        // Section, Gender, Age, DOB
        card1.Controls.Add(new Label { Text = "Section / Room", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card1.Controls.Add(new Label { Text = "Gender", Location = new Point(180, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card1.Controls.Add(new Label { Text = "Age", Location = new Point(345, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card1.Controls.Add(new Label { Text = "Date of Birth", Location = new Point(480, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        txtSection = new TextBox { Location = new Point(18, cy), Size = new Size(150, 28), Font = new Font("Segoe UI", 9.5f) };
        cmbGender = new ComboBox { Location = new Point(180, cy), Size = new Size(145, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
        cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
        cmbGender.SelectedIndex = 1;

        numAge = new NumericUpDown { Location = new Point(345, cy), Size = new Size(120, 28), Minimum = 1, Maximum = 120, Value = 15, Font = new Font("Segoe UI", 9.5f) };
        dtpDob = new DateTimePicker { Location = new Point(480, cy), Size = new Size(170, 28), Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 9.5f) };

        numAge.ValueChanged += (s, e) =>
        {
            if (_isUpdatingDate) return;
            try
            {
                _isUpdatingDate = true;
                int targetYear = DateTime.Today.Year - (int)numAge.Value;
                int currentMonth = dtpDob.Value.Month;
                int currentDay = dtpDob.Value.Day;
                int maxDaysInMonth = DateTime.DaysInMonth(targetYear, currentMonth);
                int validDay = Math.Min(currentDay, maxDaysInMonth);
                dtpDob.Value = new DateTime(targetYear, currentMonth, validDay);
            }
            catch
            {
                // Ignore any out-of-range date values
            }
            finally
            {
                _isUpdatingDate = false;
            }
        };

        card1.Controls.Add(txtSection);
        card1.Controls.Add(cmbGender);
        card1.Controls.Add(numAge);
        card1.Controls.Add(dtpDob);

        pnlBody.Controls.Add(card1);
        curY += 245;

        // SECTION 2: Medical Background Card
        var card2 = CreateCard(cardW, 255);
        card2.Location = new Point(20, curY);

        var lblSec2 = new Label { Text = "🩺  MEDICAL BACKGROUND & ALLERGIES", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = AppColors.Primary, Location = new Point(18, 14), AutoSize = true, UseMnemonic = false };
        card2.Controls.Add(lblSec2);

        cy = 42;
        card2.Controls.Add(new Label { Text = "Blood Type", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card2.Controls.Add(new Label { Text = "Known Allergies (Food, Meds, Environmental)", Location = new Point(240, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        cmbBloodType = new ComboBox { Location = new Point(18, cy), Size = new Size(205, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
        cmbBloodType.Items.AddRange(new object[] { "Unknown", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        cmbBloodType.SelectedIndex = 0;

        txtAllergies = new TextBox { Location = new Point(240, cy), Size = new Size(410, 28), Font = new Font("Segoe UI", 9.5f), Text = "None" };
        card2.Controls.Add(cmbBloodType);
        card2.Controls.Add(txtAllergies);
        cy += 36;

        card2.Controls.Add(new Label { Text = "Medical History / Pre-existing Conditions / Maintenance", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        txtMedicalNotes = new TextBox { Location = new Point(18, cy), Size = new Size(632, 120), Multiline = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Segoe UI", 9.5f) };
        card2.Controls.Add(txtMedicalNotes);

        pnlBody.Controls.Add(card2);
        curY += 270;

        // SECTION 3: Emergency Contact Card
        var card3 = CreateCard(cardW, 140);
        card3.Location = new Point(20, curY);

        var lblSec3 = new Label { Text = "📞  EMERGENCY CONTACT INFORMATION", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = AppColors.Primary, Location = new Point(18, 14), AutoSize = true, UseMnemonic = false };
        card3.Controls.Add(lblSec3);

        cy = 42;
        card3.Controls.Add(new Label { Text = "Guardian / Contact Name", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card3.Controls.Add(new Label { Text = "Relationship", Location = new Point(240, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card3.Controls.Add(new Label { Text = "Contact Phone Number", Location = new Point(445, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        txtContactName = new TextBox { Location = new Point(18, cy), Size = new Size(205, 28), Font = new Font("Segoe UI", 9.5f) };
        txtContactRelation = new TextBox { Location = new Point(240, cy), Size = new Size(185, 28), Font = new Font("Segoe UI", 9.5f), Text = "Parent" };
        txtContactPhone = new TextBox { Location = new Point(445, cy), Size = new Size(205, 28), Font = new Font("Segoe UI", 9.5f) };

        card3.Controls.Add(txtContactName);
        card3.Controls.Add(txtContactRelation);
        card3.Controls.Add(txtContactPhone);

        pnlBody.Controls.Add(card3);

        // CRITICAL WINFORMS DOCKING SEQUENCE
        this.Controls.Add(pnlBody);
        this.Controls.Add(pnlFooter);
        this.Controls.Add(pnlHeader);

        pnlHeader.SendToBack();
        pnlFooter.SendToBack();
        pnlBody.BringToFront();
    }

    private Panel CreateCard(int width, int height)
    {
        var pnl = new Panel
        {
            Size = new Size(width, height),
            BackColor = Color.White,
            Padding = new Padding(15)
        };
        pnl.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
        };
        return pnl;
    }

    private void LoadData()
    {
        if (_existingPatient != null)
        {
            _isUpdatingDate = true;
            try
            {
                txtFullName.Text = _existingPatient.FullName;
                txtPatientCode.Text = _existingPatient.PatientCode;
                cmbPatientType.SelectedItem = _existingPatient.PatientType;
                cmbGradeLevel.Text = _existingPatient.GradeLevel;
                txtSection.Text = _existingPatient.Section;
                cmbGender.SelectedItem = _existingPatient.Gender;
                numAge.Value = Math.Max(numAge.Minimum, Math.Min(numAge.Maximum, _existingPatient.Age));
                if (DateTime.TryParse(_existingPatient.DateOfBirth, out var dob))
                    dtpDob.Value = dob;
                cmbBloodType.SelectedItem = _existingPatient.BloodType;
                txtAllergies.Text = _existingPatient.KnownAllergies;
                txtMedicalNotes.Text = _existingPatient.MedicalNotes;
                txtContactName.Text = _existingPatient.EmergencyContactName;
                txtContactPhone.Text = _existingPatient.EmergencyContactPhone;
                txtContactRelation.Text = _existingPatient.EmergencyContactRelation;
            }
            finally
            {
                _isUpdatingDate = false;
            }
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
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
}
