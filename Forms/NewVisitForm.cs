using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class NewVisitForm : Form
{
    private readonly ClinicService _service;
    private readonly string _nurseName;
    private ComboBox cmbPatients = null!;
    private TextBox txtTimeIn = null!;
    private TextBox txtTimeOut = null!;
    private TextBox txtChiefComplaint = null!;
    private NumericUpDown numTemp = null!;
    private TextBox txtBP = null!;
    private NumericUpDown numPulse = null!;
    private NumericUpDown numRR = null!;
    private NumericUpDown numO2 = null!;
    private TextBox txtPhysicalAssessment = null!;
    private TextBox txtTreatment = null!;
    private ComboBox cmbMedicine = null!;
    private NumericUpDown numMedQty = null!;
    private ComboBox cmbDisposition = null!;
    private TextBox txtNurse = null!;
    private TextBox txtRemarks = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

    public ClinicVisit? CreatedVisit { get; private set; }

    public NewVisitForm(ClinicService service, UserAccount? currentUser = null)
    {
        _service = service;
        _nurseName = currentUser?.FullName ?? "Nurse Joyce Alcantara, RN";
        InitializeComponent();
        LoadPatientsAndMedicines();
    }

    private void InitializeComponent()
    {
        this.Text = "Record New Consultation / Clinic Visit";
        this.Size = new Size(760, 840);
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
            e.Graphics.DrawString("🩺", f, b, new RectangleF(0, 0, pnlIcon.Width, pnlIcon.Height), sf);
        };

        var lblTitle = new Label
        {
            Text = "New Patient Consultation Record",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(72, 14),
            AutoSize = true,
            UseMnemonic = false
        };

        var lblSub = new Label
        {
            Text = "Record patient vital signs, clinical complaints, nursing interventions, and medicine dispensing",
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
            Text = "💾 Save Consultation",
            Size = new Size(185, 38),
            Location = new Point(pnlFooter.Width - 310, 13),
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

        int cardW = 685;
        int curY = 15;

        // SECTION 1: Patient Selection & Timing
        var card1 = CreateCard(cardW, 140);
        card1.Location = new Point(20, curY);

        var lblSec1 = new Label { Text = "👤  PATIENT SELECTION & VISIT TIMING", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = AppColors.Primary, Location = new Point(18, 14), AutoSize = true, UseMnemonic = false };
        card1.Controls.Add(lblSec1);

        int cy = 40;
        card1.Controls.Add(new Label { Text = "Select Patient Profile *", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        cmbPatients = new ComboBox { Location = new Point(18, cy), Size = new Size(648, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
        card1.Controls.Add(cmbPatients);
        cy += 36;

        card1.Controls.Add(new Label { Text = "Time In *", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card1.Controls.Add(new Label { Text = "Time Out (Leave blank if currently resting)", Location = new Point(345, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        txtTimeIn = new TextBox { Location = new Point(18, cy), Size = new Size(305, 28), Text = DateTime.Now.ToString("hh:mm tt"), Font = new Font("Segoe UI", 9.5f) };
        txtTimeOut = new TextBox { Location = new Point(345, cy), Size = new Size(321, 28), Text = "", Font = new Font("Segoe UI", 9.5f) };
        card1.Controls.Add(txtTimeIn);
        card1.Controls.Add(txtTimeOut);

        pnlBody.Controls.Add(card1);
        curY += 155;

        // SECTION 2: Vital Signs
        var card2 = CreateCard(cardW, 115);
        card2.Location = new Point(20, curY);

        var lblSec2 = new Label { Text = "💓  VITAL SIGNS", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = AppColors.Primary, Location = new Point(18, 14), AutoSize = true, UseMnemonic = false };
        card2.Controls.Add(lblSec2);

        cy = 40;
        card2.Controls.Add(new Label { Text = "Temp (°C)", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card2.Controls.Add(new Label { Text = "BP (mmHg)", Location = new Point(150, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card2.Controls.Add(new Label { Text = "Pulse (bpm)", Location = new Point(282, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card2.Controls.Add(new Label { Text = "Resp (cpm)", Location = new Point(414, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card2.Controls.Add(new Label { Text = "SpO2 (%)", Location = new Point(546, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        numTemp = new NumericUpDown { Location = new Point(18, cy), Size = new Size(118, 28), DecimalPlaces = 1, Increment = 0.1m, Minimum = 30m, Maximum = 45m, Value = 36.6m, Font = new Font("Segoe UI", 9.5f) };
        txtBP = new TextBox { Location = new Point(150, cy), Size = new Size(118, 28), Text = "120/80", Font = new Font("Segoe UI", 9.5f) };
        numPulse = new NumericUpDown { Location = new Point(282, cy), Size = new Size(118, 28), Minimum = 0, Maximum = 220, Value = 75, Font = new Font("Segoe UI", 9.5f) };
        numRR = new NumericUpDown { Location = new Point(414, cy), Size = new Size(118, 28), Minimum = 0, Maximum = 60, Value = 18, Font = new Font("Segoe UI", 9.5f) };
        numO2 = new NumericUpDown { Location = new Point(546, cy), Size = new Size(118, 28), Minimum = 50, Maximum = 100, Value = 98, Font = new Font("Segoe UI", 9.5f) };

        card2.Controls.Add(numTemp);
        card2.Controls.Add(txtBP);
        card2.Controls.Add(numPulse);
        card2.Controls.Add(numRR);
        card2.Controls.Add(numO2);

        pnlBody.Controls.Add(card2);
        curY += 130;

        // SECTION 3: Clinical Findings & Interventions
        var card3 = CreateCard(cardW, 230);
        card3.Location = new Point(20, curY);

        var lblSec3 = new Label { Text = "📋  CLINICAL ASSESSMENT & NURSING INTERVENTIONS", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = AppColors.Primary, Location = new Point(18, 14), AutoSize = true, UseMnemonic = false };
        card3.Controls.Add(lblSec3);

        cy = 40;
        card3.Controls.Add(new Label { Text = "Chief Complaint / Reason for Consultation *", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;
        txtChiefComplaint = new TextBox { Location = new Point(18, cy), Size = new Size(648, 28), Font = new Font("Segoe UI", 9.5f) };
        card3.Controls.Add(txtChiefComplaint);
        cy += 36;

        card3.Controls.Add(new Label { Text = "Physical Assessment / Findings", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;
        txtPhysicalAssessment = new TextBox { Location = new Point(18, cy), Size = new Size(648, 42), Multiline = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Segoe UI", 9.5f) };
        card3.Controls.Add(txtPhysicalAssessment);
        cy += 50;

        card3.Controls.Add(new Label { Text = "Treatment / Intervention Given", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;
        txtTreatment = new TextBox { Location = new Point(18, cy), Size = new Size(648, 42), Multiline = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Segoe UI", 9.5f) };
        card3.Controls.Add(txtTreatment);

        pnlBody.Controls.Add(card3);
        curY += 245;

        // SECTION 4: Medicine Dispensing
        var card4 = CreateCard(cardW, 115);
        card4.Location = new Point(20, curY);

        var lblSec4 = new Label { Text = "💊  MEDICINE DISPENSING (ATOMIC STOCK DEDUCTION)", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = AppColors.Primary, Location = new Point(18, 14), AutoSize = true, UseMnemonic = false };
        card4.Controls.Add(lblSec4);

        cy = 40;
        card4.Controls.Add(new Label { Text = "Dispense Medicine", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card4.Controls.Add(new Label { Text = "Quantity Dispensed", Location = new Point(480, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        cmbMedicine = new ComboBox { Location = new Point(18, cy), Size = new Size(445, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
        numMedQty = new NumericUpDown { Location = new Point(480, cy), Size = new Size(185, 28), Minimum = 0, Maximum = 100, Value = 0, Font = new Font("Segoe UI", 9.5f) };

        card4.Controls.Add(cmbMedicine);
        card4.Controls.Add(numMedQty);

        pnlBody.Controls.Add(card4);
        curY += 130;

        // SECTION 5: Outcome & Personnel
        var card5 = CreateCard(cardW, 160);
        card5.Location = new Point(20, curY);

        var lblSec5 = new Label { Text = "🚪  DISPOSITION & ATTENDING STAFF", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = AppColors.Primary, Location = new Point(18, 14), AutoSize = true, UseMnemonic = false };
        card5.Controls.Add(lblSec5);

        cy = 40;
        card5.Controls.Add(new Label { Text = "Patient Disposition *", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card5.Controls.Add(new Label { Text = "Attending Nurse *", Location = new Point(345, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        cmbDisposition = new ComboBox { Location = new Point(18, cy), Size = new Size(305, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
        cmbDisposition.Items.AddRange(new object[] { "Returned to Class", "Sent Home", "Resting in Clinic", "Referred to Hospital", "Observation" });
        cmbDisposition.SelectedIndex = 0;

        txtNurse = new TextBox { Location = new Point(345, cy), Size = new Size(321, 28), Text = _nurseName, Font = new Font("Segoe UI", 9.5f) };
        card5.Controls.Add(cmbDisposition);
        card5.Controls.Add(txtNurse);
        cy += 36;

        card5.Controls.Add(new Label { Text = "Remarks / Follow-up Instructions", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;
        txtRemarks = new TextBox { Location = new Point(18, cy), Size = new Size(648, 28), Font = new Font("Segoe UI", 9.5f) };
        card5.Controls.Add(txtRemarks);

        pnlBody.Controls.Add(card5);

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

    private void LoadPatientsAndMedicines()
    {
        var patients = _service.GetAllPatients();
        cmbPatients.DisplayMember = "DisplayName";
        cmbPatients.ValueMember = "Id";

        var patientItems = patients.Select(p => new {
            Id = p.Id,
            DisplayName = $"{p.FullName} ({p.PatientCode} - {p.GradeLevel} {p.Section})"
        }).ToList();
        cmbPatients.DataSource = patientItems;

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

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (cmbPatients.SelectedValue == null)
        {
            MessageBox.Show("Please select a patient.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtChiefComplaint.Text))
        {
            MessageBox.Show("Please enter the chief complaint / reason for visit.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtChiefComplaint.Focus();
            return;
        }

        int patientId = (int)cmbPatients.SelectedValue;
        int? medId = null;
        int medQty = (int)numMedQty.Value;

        if (cmbMedicine.SelectedValue is int selectedMedId && selectedMedId > 0)
        {
            medId = selectedMedId;
            if (medQty <= 0)
            {
                MessageBox.Show("Please enter the quantity of medicine dispensed (must be greater than 0).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            var res = MessageBox.Show(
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
            MessageBox.Show($"Failed to record visit: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
