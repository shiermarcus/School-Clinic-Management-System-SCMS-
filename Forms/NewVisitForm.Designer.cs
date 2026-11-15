namespace SCMS_WinForms.Forms;

partial class NewVisitForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlHeader = new System.Windows.Forms.Panel();
        pnlIcon = new System.Windows.Forms.Panel();
        lblTitle = new System.Windows.Forms.Label();
        lblSub = new System.Windows.Forms.Label();
        pnlFooter = new System.Windows.Forms.Panel();
        btnSave = new System.Windows.Forms.Button();
        btnCancel = new System.Windows.Forms.Button();
        pnlBody = new System.Windows.Forms.Panel();
        card1 = new System.Windows.Forms.Panel();
        lblSec1 = new System.Windows.Forms.Label();
        lblSelectPatient = new System.Windows.Forms.Label();
        cmbPatients = new System.Windows.Forms.ComboBox();
        btnNewPatientQuick = new System.Windows.Forms.Button();
        lblTimeIn = new System.Windows.Forms.Label();
        txtTimeIn = new System.Windows.Forms.TextBox();
        lblTimeOut = new System.Windows.Forms.Label();
        txtTimeOut = new System.Windows.Forms.TextBox();
        card2 = new System.Windows.Forms.Panel();
        lblSec2 = new System.Windows.Forms.Label();
        lblTemp = new System.Windows.Forms.Label();
        numTemp = new System.Windows.Forms.NumericUpDown();
        lblBP = new System.Windows.Forms.Label();
        txtBP = new System.Windows.Forms.TextBox();
        lblPulse = new System.Windows.Forms.Label();
        numPulse = new System.Windows.Forms.NumericUpDown();
        lblRR = new System.Windows.Forms.Label();
        numRR = new System.Windows.Forms.NumericUpDown();
        lblO2 = new System.Windows.Forms.Label();
        numO2 = new System.Windows.Forms.NumericUpDown();
        card3 = new System.Windows.Forms.Panel();
        lblSec3 = new System.Windows.Forms.Label();
        lblChiefComplaint = new System.Windows.Forms.Label();
        txtChiefComplaint = new System.Windows.Forms.TextBox();
        lblPhysicalAssessment = new System.Windows.Forms.Label();
        txtPhysicalAssessment = new System.Windows.Forms.TextBox();
        lblTreatment = new System.Windows.Forms.Label();
        txtTreatment = new System.Windows.Forms.TextBox();
        card4 = new System.Windows.Forms.Panel();
        lblSec4 = new System.Windows.Forms.Label();
        lblDispenseMed = new System.Windows.Forms.Label();
        cmbMedicine = new System.Windows.Forms.ComboBox();
        lblMedQty = new System.Windows.Forms.Label();
        numMedQty = new System.Windows.Forms.NumericUpDown();
        card5 = new System.Windows.Forms.Panel();
        lblSec5 = new System.Windows.Forms.Label();
        lblDisposition = new System.Windows.Forms.Label();
        cmbDisposition = new System.Windows.Forms.ComboBox();
        lblNurse = new System.Windows.Forms.Label();
        txtNurse = new System.Windows.Forms.TextBox();
        lblRemarks = new System.Windows.Forms.Label();
        txtRemarks = new System.Windows.Forms.TextBox();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        pnlBody.SuspendLayout();
        card1.SuspendLayout();
        card2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numTemp).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numPulse).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numRR).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numO2).BeginInit();
        card3.SuspendLayout();
        card4.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numMedQty).BeginInit();
        card5.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(36, 12, 18);
        pnlHeader.Controls.Add(pnlIcon);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
        pnlHeader.Size = new System.Drawing.Size(920, 70);
        pnlHeader.TabIndex = 0;
        // 
        // pnlIcon
        // 
        pnlIcon.BackColor = System.Drawing.Color.FromArgb(136, 14, 30);
        pnlIcon.Location = new System.Drawing.Point(20, 14);
        pnlIcon.Name = "pnlIcon";
        pnlIcon.Size = new System.Drawing.Size(42, 42);
        pnlIcon.TabIndex = 0;
        pnlIcon.Paint += PnlIcon_Paint;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.White;
        lblTitle.Location = new System.Drawing.Point(72, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new System.Drawing.Size(305, 25);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "New Patient Consultation Record";
        lblTitle.UseMnemonic = false;
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(200, 170, 178);
        lblSub.Location = new System.Drawing.Point(74, 38);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(535, 15);
        lblSub.TabIndex = 2;
        lblSub.Text = "Record patient vital signs, clinical complaints, nursing interventions, and medicine dispensing";
        lblSub.UseMnemonic = false;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = System.Drawing.Color.White;
        pnlFooter.Controls.Add(btnSave);
        pnlFooter.Controls.Add(btnCancel);
        pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlFooter.Location = new System.Drawing.Point(0, 736);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
        pnlFooter.Size = new System.Drawing.Size(920, 65);
        pnlFooter.TabIndex = 1;
        pnlFooter.Paint += PnlFooter_Paint;
        // 
        // btnSave
        // 
        btnSave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnSave.BackColor = System.Drawing.Color.FromArgb(136, 14, 30);
        btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnSave.ForeColor = System.Drawing.Color.White;
        btnSave.Location = new System.Drawing.Point(610, 13);
        btnSave.Name = "btnSave";
        btnSave.Size = new System.Drawing.Size(185, 38);
        btnSave.TabIndex = 0;
        btnSave.Text = "💾 Save Consultation";
        btnSave.UseMnemonic = false;
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += BtnSave_Click;
        // 
        // btnCancel
        // 
        btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnCancel.BackColor = System.Drawing.Color.White;
        btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 225, 228);
        btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnCancel.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        btnCancel.Location = new System.Drawing.Point(805, 13);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new System.Drawing.Size(100, 38);
        btnCancel.TabIndex = 1;
        btnCancel.Text = "Cancel";
        btnCancel.UseMnemonic = false;
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Click += BtnCancel_Click;
        // 
        // pnlBody
        // 
        pnlBody.AutoScroll = true;
        pnlBody.BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        pnlBody.Controls.Add(card1);
        pnlBody.Controls.Add(card2);
        pnlBody.Controls.Add(card3);
        pnlBody.Controls.Add(card4);
        pnlBody.Controls.Add(card5);
        pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlBody.Location = new System.Drawing.Point(0, 70);
        pnlBody.Name = "pnlBody";
        pnlBody.Padding = new System.Windows.Forms.Padding(24, 20, 24, 25);
        pnlBody.Size = new System.Drawing.Size(920, 666);
        pnlBody.TabIndex = 2;
        // 
        // card1
        // 
        card1.BackColor = System.Drawing.Color.White;
        card1.Controls.Add(lblSec1);
        card1.Controls.Add(lblSelectPatient);
        card1.Controls.Add(cmbPatients);
        card1.Controls.Add(btnNewPatientQuick);
        card1.Controls.Add(lblTimeIn);
        card1.Controls.Add(txtTimeIn);
        card1.Controls.Add(lblTimeOut);
        card1.Controls.Add(txtTimeOut);
        card1.Location = new System.Drawing.Point(20, 15);
        card1.Name = "card1";
        card1.Padding = new System.Windows.Forms.Padding(15);
        card1.Size = new System.Drawing.Size(861, 140);
        card1.TabIndex = 0;
        card1.Paint += Card_Paint;
        // 
        // lblSec1
        // 
        lblSec1.AutoSize = true;
        lblSec1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblSec1.ForeColor = System.Drawing.Color.FromArgb(136, 14, 30);
        lblSec1.Location = new System.Drawing.Point(18, 14);
        lblSec1.Name = "lblSec1";
        lblSec1.Size = new System.Drawing.Size(262, 17);
        lblSec1.TabIndex = 0;
        lblSec1.Text = "👤  PATIENT SELECTION & VISIT TIMING";
        lblSec1.UseMnemonic = false;
        // 
        // lblSelectPatient
        // 
        lblSelectPatient.AutoSize = true;
        lblSelectPatient.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblSelectPatient.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblSelectPatient.Location = new System.Drawing.Point(18, 40);
        lblSelectPatient.Name = "lblSelectPatient";
        lblSelectPatient.Size = new System.Drawing.Size(155, 17);
        lblSelectPatient.TabIndex = 1;
        lblSelectPatient.Text = "Select Patient Profile *";
        lblSelectPatient.UseMnemonic = false;
        // 
        // cmbPatients
        // 
        cmbPatients.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbPatients.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbPatients.FormattingEnabled = true;
        cmbPatients.Location = new System.Drawing.Point(18, 60);
        cmbPatients.Name = "cmbPatients";
        cmbPatients.Size = new System.Drawing.Size(666, 24);
        cmbPatients.TabIndex = 2;
        // 
        // btnNewPatientQuick
        // 
        btnNewPatientQuick.BackColor = System.Drawing.Color.FromArgb(136, 14, 30);
        btnNewPatientQuick.Cursor = System.Windows.Forms.Cursors.Hand;
        btnNewPatientQuick.FlatAppearance.BorderSize = 0;
        btnNewPatientQuick.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnNewPatientQuick.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnNewPatientQuick.ForeColor = System.Drawing.Color.White;
        btnNewPatientQuick.Location = new System.Drawing.Point(691, 59);
        btnNewPatientQuick.Name = "btnNewPatientQuick";
        btnNewPatientQuick.Size = new System.Drawing.Size(150, 26);
        btnNewPatientQuick.TabIndex = 3;
        btnNewPatientQuick.Text = "➕ New Patient";
        btnNewPatientQuick.UseMnemonic = false;
        btnNewPatientQuick.UseVisualStyleBackColor = false;
        btnNewPatientQuick.Click += BtnNewPatientQuick_Click;
        // 
        // lblTimeIn
        // 
        lblTimeIn.AutoSize = true;
        lblTimeIn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblTimeIn.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblTimeIn.Location = new System.Drawing.Point(18, 96);
        lblTimeIn.Name = "lblTimeIn";
        lblTimeIn.Size = new System.Drawing.Size(65, 17);
        lblTimeIn.TabIndex = 3;
        lblTimeIn.Text = "Time In *";
        lblTimeIn.UseMnemonic = false;
        // 
        // txtTimeIn
        // 
        txtTimeIn.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtTimeIn.Location = new System.Drawing.Point(18, 116);
        txtTimeIn.Name = "txtTimeIn";
        txtTimeIn.Size = new System.Drawing.Size(305, 24);
        txtTimeIn.TabIndex = 4;
        // 
        // lblTimeOut
        // 
        lblTimeOut.AutoSize = true;
        lblTimeOut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblTimeOut.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblTimeOut.Location = new System.Drawing.Point(345, 96);
        lblTimeOut.Name = "lblTimeOut";
        lblTimeOut.Size = new System.Drawing.Size(262, 17);
        lblTimeOut.TabIndex = 5;
        lblTimeOut.Text = "Time Out (Leave blank if currently resting)";
        lblTimeOut.UseMnemonic = false;
        // 
        // txtTimeOut
        // 
        txtTimeOut.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtTimeOut.Location = new System.Drawing.Point(345, 116);
        txtTimeOut.Name = "txtTimeOut";
        txtTimeOut.Size = new System.Drawing.Size(321, 24);
        txtTimeOut.TabIndex = 6;
        // 
        // card2
        // 
        card2.BackColor = System.Drawing.Color.White;
        card2.Controls.Add(lblSec2);
        card2.Controls.Add(lblTemp);
        card2.Controls.Add(numTemp);
        card2.Controls.Add(lblBP);
        card2.Controls.Add(txtBP);
        card2.Controls.Add(lblPulse);
        card2.Controls.Add(numPulse);
        card2.Controls.Add(lblRR);
        card2.Controls.Add(numRR);
        card2.Controls.Add(lblO2);
        card2.Controls.Add(numO2);
        card2.Location = new System.Drawing.Point(20, 170);
        card2.Name = "card2";
        card2.Padding = new System.Windows.Forms.Padding(15);
        card2.Size = new System.Drawing.Size(861, 115);
        card2.TabIndex = 1;
        card2.Paint += Card_Paint;
        // 
        // lblSec2
        // 
        lblSec2.AutoSize = true;
        lblSec2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblSec2.ForeColor = System.Drawing.Color.FromArgb(136, 14, 30);
        lblSec2.Location = new System.Drawing.Point(18, 14);
        lblSec2.Name = "lblSec2";
        lblSec2.Size = new System.Drawing.Size(109, 17);
        lblSec2.TabIndex = 0;
        lblSec2.Text = "💓  VITAL SIGNS";
        lblSec2.UseMnemonic = false;
        // 
        // lblTemp
        // 
        lblTemp.AutoSize = true;
        lblTemp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblTemp.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblTemp.Location = new System.Drawing.Point(18, 40);
        lblTemp.Name = "lblTemp";
        lblTemp.Size = new System.Drawing.Size(69, 17);
        lblTemp.TabIndex = 1;
        lblTemp.Text = "Temp (°C)";
        lblTemp.UseMnemonic = false;
        // 
        // numTemp
        // 
        numTemp.DecimalPlaces = 1;
        numTemp.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numTemp.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        numTemp.Location = new System.Drawing.Point(18, 60);
        numTemp.Maximum = new decimal(new int[] { 45, 0, 0, 0 });
        numTemp.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numTemp.Name = "numTemp";
        numTemp.Size = new System.Drawing.Size(118, 24);
        numTemp.TabIndex = 2;
        numTemp.Value = new decimal(new int[] { 0, 0, 0, 0 });
        // 
        // lblBP
        // 
        lblBP.AutoSize = true;
        lblBP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblBP.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblBP.Location = new System.Drawing.Point(150, 40);
        lblBP.Name = "lblBP";
        lblBP.Size = new System.Drawing.Size(73, 17);
        lblBP.TabIndex = 3;
        lblBP.Text = "BP (mmHg)";
        lblBP.UseMnemonic = false;
        // 
        // txtBP
        // 
        txtBP.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtBP.Location = new System.Drawing.Point(150, 60);
        txtBP.Name = "txtBP";
        txtBP.Size = new System.Drawing.Size(118, 24);
        txtBP.TabIndex = 4;
        txtBP.Text = "";
        // 
        // lblPulse
        // 
        lblPulse.AutoSize = true;
        lblPulse.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblPulse.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblPulse.Location = new System.Drawing.Point(282, 40);
        lblPulse.Name = "lblPulse";
        lblPulse.Size = new System.Drawing.Size(81, 17);
        lblPulse.TabIndex = 5;
        lblPulse.Text = "Pulse (bpm)";
        lblPulse.UseMnemonic = false;
        // 
        // numPulse
        // 
        numPulse.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numPulse.Location = new System.Drawing.Point(282, 60);
        numPulse.Maximum = new decimal(new int[] { 220, 0, 0, 0 });
        numPulse.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numPulse.Name = "numPulse";
        numPulse.Size = new System.Drawing.Size(118, 24);
        numPulse.TabIndex = 6;
        numPulse.Value = new decimal(new int[] { 0, 0, 0, 0 });
        // 
        // lblRR
        // 
        lblRR.AutoSize = true;
        lblRR.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblRR.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblRR.Location = new System.Drawing.Point(414, 40);
        lblRR.Name = "lblRR";
        lblRR.Size = new System.Drawing.Size(75, 17);
        lblRR.TabIndex = 7;
        lblRR.Text = "Resp (cpm)";
        lblRR.UseMnemonic = false;
        // 
        // numRR
        // 
        numRR.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numRR.Location = new System.Drawing.Point(414, 60);
        numRR.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
        numRR.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numRR.Name = "numRR";
        numRR.Size = new System.Drawing.Size(118, 24);
        numRR.TabIndex = 8;
        numRR.Value = new decimal(new int[] { 0, 0, 0, 0 });
        // 
        // lblO2
        // 
        lblO2.AutoSize = true;
        lblO2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblO2.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblO2.Location = new System.Drawing.Point(546, 40);
        lblO2.Name = "lblO2";
        lblO2.Size = new System.Drawing.Size(65, 17);
        lblO2.TabIndex = 9;
        lblO2.Text = "SpO2 (%)";
        lblO2.UseMnemonic = false;
        // 
        // numO2
        // 
        numO2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numO2.Location = new System.Drawing.Point(546, 60);
        numO2.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numO2.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        numO2.Name = "numO2";
        numO2.Size = new System.Drawing.Size(118, 24);
        numO2.TabIndex = 10;
        numO2.Value = new decimal(new int[] { 0, 0, 0, 0 });
        // 
        // card3
        // 
        card3.BackColor = System.Drawing.Color.White;
        card3.Controls.Add(lblSec3);
        card3.Controls.Add(lblChiefComplaint);
        card3.Controls.Add(txtChiefComplaint);
        card3.Controls.Add(lblPhysicalAssessment);
        card3.Controls.Add(txtPhysicalAssessment);
        card3.Controls.Add(lblTreatment);
        card3.Controls.Add(txtTreatment);
        card3.Location = new System.Drawing.Point(20, 300);
        card3.Name = "card3";
        card3.Padding = new System.Windows.Forms.Padding(15);
        card3.Size = new System.Drawing.Size(861, 310);
        card3.TabIndex = 2;
        card3.Paint += Card_Paint;
        // 
        // lblSec3
        // 
        lblSec3.AutoSize = true;
        lblSec3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblSec3.ForeColor = System.Drawing.Color.FromArgb(136, 14, 30);
        lblSec3.Location = new System.Drawing.Point(18, 14);
        lblSec3.Name = "lblSec3";
        lblSec3.Size = new System.Drawing.Size(370, 17);
        lblSec3.TabIndex = 0;
        lblSec3.Text = "📋  CLINICAL ASSESSMENT & NURSING INTERVENTIONS";
        lblSec3.UseMnemonic = false;
        // 
        // lblChiefComplaint
        // 
        lblChiefComplaint.AutoSize = true;
        lblChiefComplaint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblChiefComplaint.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblChiefComplaint.Location = new System.Drawing.Point(18, 40);
        lblChiefComplaint.Name = "lblChiefComplaint";
        lblChiefComplaint.Size = new System.Drawing.Size(288, 17);
        lblChiefComplaint.TabIndex = 1;
        lblChiefComplaint.Text = "Chief Complaint / Reason for Consultation *";
        lblChiefComplaint.UseMnemonic = false;
        // 
        // txtChiefComplaint
        // 
        txtChiefComplaint.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtChiefComplaint.Location = new System.Drawing.Point(18, 60);
        txtChiefComplaint.Name = "txtChiefComplaint";
        txtChiefComplaint.Size = new System.Drawing.Size(824, 24);
        txtChiefComplaint.TabIndex = 2;
        // 
        // lblPhysicalAssessment
        // 
        lblPhysicalAssessment.AutoSize = true;
        lblPhysicalAssessment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblPhysicalAssessment.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblPhysicalAssessment.Location = new System.Drawing.Point(18, 96);
        lblPhysicalAssessment.Name = "lblPhysicalAssessment";
        lblPhysicalAssessment.Size = new System.Drawing.Size(193, 17);
        lblPhysicalAssessment.TabIndex = 3;
        lblPhysicalAssessment.Text = "Physical Assessment / Findings";
        lblPhysicalAssessment.UseMnemonic = false;
        // 
        // txtPhysicalAssessment
        // 
        txtPhysicalAssessment.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtPhysicalAssessment.Location = new System.Drawing.Point(18, 116);
        txtPhysicalAssessment.Multiline = true;
        txtPhysicalAssessment.Name = "txtPhysicalAssessment";
        txtPhysicalAssessment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        txtPhysicalAssessment.Size = new System.Drawing.Size(824, 80);
        txtPhysicalAssessment.TabIndex = 4;
        // 
        // lblTreatment
        // 
        lblTreatment.AutoSize = true;
        lblTreatment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblTreatment.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblTreatment.Location = new System.Drawing.Point(18, 204);
        lblTreatment.Name = "lblTreatment";
        lblTreatment.Size = new System.Drawing.Size(195, 17);
        lblTreatment.TabIndex = 5;
        lblTreatment.Text = "Treatment / Intervention Given";
        lblTreatment.UseMnemonic = false;
        // 
        // txtTreatment
        // 
        txtTreatment.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtTreatment.Location = new System.Drawing.Point(18, 224);
        txtTreatment.Multiline = true;
        txtTreatment.Name = "txtTreatment";
        txtTreatment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        txtTreatment.Size = new System.Drawing.Size(824, 80);
        txtTreatment.TabIndex = 6;
        // 
        // card4
        // 
        card4.BackColor = System.Drawing.Color.White;
        card4.Controls.Add(lblSec4);
        card4.Controls.Add(lblDispenseMed);
        card4.Controls.Add(cmbMedicine);
        card4.Controls.Add(lblMedQty);
        card4.Controls.Add(numMedQty);
        card4.Location = new System.Drawing.Point(20, 625);
        card4.Name = "card4";
        card4.Padding = new System.Windows.Forms.Padding(15);
        card4.Size = new System.Drawing.Size(861, 115);
        card4.TabIndex = 3;
        card4.Paint += Card_Paint;
        // 
        // lblSec4
        // 
        lblSec4.AutoSize = true;
        lblSec4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblSec4.ForeColor = System.Drawing.Color.FromArgb(136, 14, 30);
        lblSec4.Location = new System.Drawing.Point(18, 14);
        lblSec4.Name = "lblSec4";
        lblSec4.Size = new System.Drawing.Size(374, 17);
        lblSec4.TabIndex = 0;
        lblSec4.Text = "💊  MEDICINE DISPENSING (ATOMIC STOCK DEDUCTION)";
        lblSec4.UseMnemonic = false;
        // 
        // lblDispenseMed
        // 
        lblDispenseMed.AutoSize = true;
        lblDispenseMed.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblDispenseMed.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblDispenseMed.Location = new System.Drawing.Point(18, 40);
        lblDispenseMed.Name = "lblDispenseMed";
        lblDispenseMed.Size = new System.Drawing.Size(125, 17);
        lblDispenseMed.TabIndex = 1;
        lblDispenseMed.Text = "Dispense Medicine";
        lblDispenseMed.UseMnemonic = false;
        // 
        // cmbMedicine
        // 
        cmbMedicine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbMedicine.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbMedicine.FormattingEnabled = true;
        cmbMedicine.Location = new System.Drawing.Point(18, 60);
        cmbMedicine.Name = "cmbMedicine";
        cmbMedicine.Size = new System.Drawing.Size(621, 24);
        cmbMedicine.TabIndex = 2;
        // 
        // lblMedQty
        // 
        lblMedQty.AutoSize = true;
        lblMedQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblMedQty.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblMedQty.Location = new System.Drawing.Point(656, 40);
        lblMedQty.Name = "lblMedQty";
        lblMedQty.Size = new System.Drawing.Size(127, 17);
        lblMedQty.TabIndex = 3;
        lblMedQty.Text = "Quantity Dispensed";
        lblMedQty.UseMnemonic = false;
        // 
        // numMedQty
        // 
        numMedQty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numMedQty.Location = new System.Drawing.Point(656, 60);
        numMedQty.Name = "numMedQty";
        numMedQty.Size = new System.Drawing.Size(185, 24);
        numMedQty.TabIndex = 4;
        // 
        // card5
        // 
        card5.BackColor = System.Drawing.Color.White;
        card5.Controls.Add(lblSec5);
        card5.Controls.Add(lblDisposition);
        card5.Controls.Add(cmbDisposition);
        card5.Controls.Add(lblNurse);
        card5.Controls.Add(txtNurse);
        card5.Controls.Add(lblRemarks);
        card5.Controls.Add(txtRemarks);
        card5.Location = new System.Drawing.Point(20, 755);
        card5.Name = "card5";
        card5.Padding = new System.Windows.Forms.Padding(15);
        card5.Size = new System.Drawing.Size(861, 160);
        card5.TabIndex = 4;
        card5.Paint += Card_Paint;
        // 
        // lblSec5
        // 
        lblSec5.AutoSize = true;
        lblSec5.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblSec5.ForeColor = System.Drawing.Color.FromArgb(136, 14, 30);
        lblSec5.Location = new System.Drawing.Point(18, 14);
        lblSec5.Name = "lblSec5";
        lblSec5.Size = new System.Drawing.Size(262, 17);
        lblSec5.TabIndex = 0;
        lblSec5.Text = "🚪  DISPOSITION & ATTENDING STAFF";
        lblSec5.UseMnemonic = false;
        // 
        // lblDisposition
        // 
        lblDisposition.AutoSize = true;
        lblDisposition.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblDisposition.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblDisposition.Location = new System.Drawing.Point(18, 40);
        lblDisposition.Name = "lblDisposition";
        lblDisposition.Size = new System.Drawing.Size(135, 17);
        lblDisposition.TabIndex = 1;
        lblDisposition.Text = "Patient Disposition *";
        lblDisposition.UseMnemonic = false;
        // 
        // cmbDisposition
        // 
        cmbDisposition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbDisposition.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbDisposition.FormattingEnabled = true;
        cmbDisposition.Items.AddRange(new object[] { "Returned to Class", "Sent Home", "Resting in Clinic", "Referred to Hospital", "Observation" });
        cmbDisposition.Location = new System.Drawing.Point(18, 60);
        cmbDisposition.Name = "cmbDisposition";
        cmbDisposition.Size = new System.Drawing.Size(481, 24);
        cmbDisposition.TabIndex = 2;
        // 
        // lblNurse
        // 
        lblNurse.AutoSize = true;
        lblNurse.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblNurse.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblNurse.Location = new System.Drawing.Point(521, 40);
        lblNurse.Name = "lblNurse";
        lblNurse.Size = new System.Drawing.Size(120, 17);
        lblNurse.TabIndex = 3;
        lblNurse.Text = "Attending Nurse *";
        lblNurse.UseMnemonic = false;
        // 
        // txtNurse
        // 
        txtNurse.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        txtNurse.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtNurse.Location = new System.Drawing.Point(521, 60);
        txtNurse.Name = "txtNurse";
        txtNurse.ReadOnly = true;
        txtNurse.Size = new System.Drawing.Size(321, 24);
        txtNurse.TabIndex = 4;
        txtNurse.TabStop = false;
        // 
        // lblRemarks
        // 
        lblRemarks.AutoSize = true;
        lblRemarks.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblRemarks.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblRemarks.Location = new System.Drawing.Point(18, 96);
        lblRemarks.Name = "lblRemarks";
        lblRemarks.Size = new System.Drawing.Size(217, 17);
        lblRemarks.TabIndex = 5;
        lblRemarks.Text = "Remarks / Follow-up Instructions";
        lblRemarks.UseMnemonic = false;
        // 
        // txtRemarks
        // 
        txtRemarks.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtRemarks.Location = new System.Drawing.Point(18, 116);
        txtRemarks.Name = "txtRemarks";
        txtRemarks.Size = new System.Drawing.Size(824, 24);
        txtRemarks.TabIndex = 6;
        // 
        // NewVisitForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        ClientSize = new System.Drawing.Size(920, 801);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "NewVisitForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Record Consultation";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        card1.ResumeLayout(false);
        card1.PerformLayout();
        card2.ResumeLayout(false);
        card2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numTemp).EndInit();
        ((System.ComponentModel.ISupportInitialize)numPulse).EndInit();
        ((System.ComponentModel.ISupportInitialize)numRR).EndInit();
        ((System.ComponentModel.ISupportInitialize)numO2).EndInit();
        card3.ResumeLayout(false);
        card3.PerformLayout();
        card4.ResumeLayout(false);
        card4.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numMedQty).EndInit();
        card5.ResumeLayout(false);
        card5.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Panel pnlIcon;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Panel pnlFooter;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Panel pnlBody;
    private System.Windows.Forms.Panel card1;
    private System.Windows.Forms.Label lblSec1;
    private System.Windows.Forms.Label lblSelectPatient;
    private System.Windows.Forms.ComboBox cmbPatients;
    private System.Windows.Forms.Button btnNewPatientQuick;
    private System.Windows.Forms.Label lblTimeIn;
    private System.Windows.Forms.TextBox txtTimeIn;
    private System.Windows.Forms.Label lblTimeOut;
    private System.Windows.Forms.TextBox txtTimeOut;
    private System.Windows.Forms.Panel card2;
    private System.Windows.Forms.Label lblSec2;
    private System.Windows.Forms.Label lblTemp;
    private System.Windows.Forms.NumericUpDown numTemp;
    private System.Windows.Forms.Label lblBP;
    private System.Windows.Forms.TextBox txtBP;
    private System.Windows.Forms.Label lblPulse;
    private System.Windows.Forms.NumericUpDown numPulse;
    private System.Windows.Forms.Label lblRR;
    private System.Windows.Forms.NumericUpDown numRR;
    private System.Windows.Forms.Label lblO2;
    private System.Windows.Forms.NumericUpDown numO2;
    private System.Windows.Forms.Panel card3;
    private System.Windows.Forms.Label lblSec3;
    private System.Windows.Forms.Label lblChiefComplaint;
    private System.Windows.Forms.TextBox txtChiefComplaint;
    private System.Windows.Forms.Label lblPhysicalAssessment;
    private System.Windows.Forms.TextBox txtPhysicalAssessment;
    private System.Windows.Forms.Label lblTreatment;
    private System.Windows.Forms.TextBox txtTreatment;
    private System.Windows.Forms.Panel card4;
    private System.Windows.Forms.Label lblSec4;
    private System.Windows.Forms.Label lblDispenseMed;
    private System.Windows.Forms.ComboBox cmbMedicine;
    private System.Windows.Forms.Label lblMedQty;
    private System.Windows.Forms.NumericUpDown numMedQty;
    private System.Windows.Forms.Panel card5;
    private System.Windows.Forms.Label lblSec5;
    private System.Windows.Forms.Label lblDisposition;
    private System.Windows.Forms.ComboBox cmbDisposition;
    private System.Windows.Forms.Label lblNurse;
    private System.Windows.Forms.TextBox txtNurse;
    private System.Windows.Forms.Label lblRemarks;
    private System.Windows.Forms.TextBox txtRemarks;
}
