namespace SCMS_WinForms.Forms;

partial class PatientDetailForm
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
        btnSaveAndVisit = new System.Windows.Forms.Button();
        pnlBody = new System.Windows.Forms.Panel();
        card1 = new System.Windows.Forms.Panel();
        lblSec1 = new System.Windows.Forms.Label();
        lblFullName = new System.Windows.Forms.Label();
        txtFullName = new System.Windows.Forms.TextBox();
        lblPatientCode = new System.Windows.Forms.Label();
        txtPatientCode = new System.Windows.Forms.TextBox();
        lblPatientType = new System.Windows.Forms.Label();
        cmbPatientType = new System.Windows.Forms.ComboBox();
        lblGradeLevel = new System.Windows.Forms.Label();
        cmbGradeLevel = new System.Windows.Forms.ComboBox();
        lblSection = new System.Windows.Forms.Label();
        txtSection = new System.Windows.Forms.TextBox();
        lblGender = new System.Windows.Forms.Label();
        cmbGender = new System.Windows.Forms.ComboBox();
        lblAge = new System.Windows.Forms.Label();
        numAge = new System.Windows.Forms.NumericUpDown();
        lblDob = new System.Windows.Forms.Label();
        dtpDob = new System.Windows.Forms.DateTimePicker();
        card2 = new System.Windows.Forms.Panel();
        lblSec2 = new System.Windows.Forms.Label();
        lblBloodType = new System.Windows.Forms.Label();
        cmbBloodType = new System.Windows.Forms.ComboBox();
        lblAllergies = new System.Windows.Forms.Label();
        txtAllergies = new System.Windows.Forms.TextBox();
        lblMedicalNotes = new System.Windows.Forms.Label();
        txtMedicalNotes = new System.Windows.Forms.TextBox();
        card3 = new System.Windows.Forms.Panel();
        lblSec3 = new System.Windows.Forms.Label();
        lblContactName = new System.Windows.Forms.Label();
        txtContactName = new System.Windows.Forms.TextBox();
        lblContactRelation = new System.Windows.Forms.Label();
        txtContactRelation = new System.Windows.Forms.TextBox();
        lblContactPhone = new System.Windows.Forms.Label();
        txtContactPhone = new System.Windows.Forms.TextBox();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        pnlBody.SuspendLayout();
        card1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
        card2.SuspendLayout();
        card3.SuspendLayout();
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
        pnlHeader.Size = new System.Drawing.Size(724, 70);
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
        lblTitle.Size = new System.Drawing.Size(265, 25);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Register New Patient / Student";
        lblTitle.UseMnemonic = false;
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(200, 170, 178);
        lblSub.Location = new System.Drawing.Point(74, 38);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(395, 15);
        lblSub.TabIndex = 2;
        lblSub.Text = "Add a new student, faculty member, or staff to the clinic health directory";
        lblSub.UseMnemonic = false;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = System.Drawing.Color.White;
        pnlFooter.Controls.Add(btnSave);
        pnlFooter.Controls.Add(btnCancel);
        pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlFooter.Location = new System.Drawing.Point(0, 676);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
        pnlFooter.Size = new System.Drawing.Size(920, 65);
        pnlFooter.TabIndex = 1;
        pnlFooter.Paint += PnlFooter_Paint;
        // 
        // btnSaveAndVisit
        // 
        btnSaveAndVisit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnSaveAndVisit.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
        btnSaveAndVisit.Cursor = System.Windows.Forms.Cursors.Hand;
        btnSaveAndVisit.FlatAppearance.BorderSize = 0;
        btnSaveAndVisit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnSaveAndVisit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnSaveAndVisit.ForeColor = System.Drawing.Color.White;
        btnSaveAndVisit.Location = new System.Drawing.Point(436, 13);
        btnSaveAndVisit.Name = "btnSaveAndVisit";
        btnSaveAndVisit.Size = new System.Drawing.Size(195, 38);
        btnSaveAndVisit.TabIndex = 2;
        btnSaveAndVisit.Text = "🩺 Register & Record Visit";
        btnSaveAndVisit.UseMnemonic = false;
        btnSaveAndVisit.UseVisualStyleBackColor = false;
        btnSaveAndVisit.Click += BtnSaveAndVisit_Click;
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
        btnSave.Location = new System.Drawing.Point(640, 13);
        btnSave.Name = "btnSave";
        btnSave.Size = new System.Drawing.Size(155, 38);
        btnSave.TabIndex = 0;
        btnSave.Text = "💾 Save Patient";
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
        pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlBody.Location = new System.Drawing.Point(0, 70);
        pnlBody.Name = "pnlBody";
        pnlBody.Padding = new System.Windows.Forms.Padding(24, 20, 24, 25);
        pnlBody.Size = new System.Drawing.Size(920, 606);
        pnlBody.TabIndex = 2;
        // 
        // card1
        // 
        card1.BackColor = System.Drawing.Color.White;
        card1.Controls.Add(lblSec1);
        card1.Controls.Add(lblFullName);
        card1.Controls.Add(txtFullName);
        card1.Controls.Add(lblPatientCode);
        card1.Controls.Add(txtPatientCode);
        card1.Controls.Add(lblPatientType);
        card1.Controls.Add(cmbPatientType);
        card1.Controls.Add(lblGradeLevel);
        card1.Controls.Add(cmbGradeLevel);
        card1.Controls.Add(lblSection);
        card1.Controls.Add(txtSection);
        card1.Controls.Add(lblGender);
        card1.Controls.Add(cmbGender);
        card1.Controls.Add(lblAge);
        card1.Controls.Add(numAge);
        card1.Controls.Add(lblDob);
        card1.Controls.Add(dtpDob);
        card1.Location = new System.Drawing.Point(20, 15);
        card1.Name = "card1";
        card1.Padding = new System.Windows.Forms.Padding(15);
        card1.Size = new System.Drawing.Size(866, 230);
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
        lblSec1.Size = new System.Drawing.Size(300, 17);
        lblSec1.TabIndex = 0;
        lblSec1.Text = "👤  PERSONAL & ACADEMIC INFORMATION";
        lblSec1.UseMnemonic = false;
        // 
        // lblFullName
        // 
        lblFullName.AutoSize = true;
        lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblFullName.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblFullName.Location = new System.Drawing.Point(18, 42);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new System.Drawing.Size(81, 17);
        lblFullName.TabIndex = 1;
        lblFullName.Text = "Full Name *";
        lblFullName.UseMnemonic = false;
        // 
        // txtFullName
        // 
        txtFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtFullName.Location = new System.Drawing.Point(18, 62);
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new System.Drawing.Size(305, 24);
        txtFullName.TabIndex = 2;
        // 
        // lblPatientCode
        // 
        lblPatientCode.AutoSize = true;
        lblPatientCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblPatientCode.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblPatientCode.Location = new System.Drawing.Point(345, 42);
        lblPatientCode.Name = "lblPatientCode";
        lblPatientCode.Size = new System.Drawing.Size(149, 17);
        lblPatientCode.TabIndex = 3;
        lblPatientCode.Text = "Patient / Student ID *";
        lblPatientCode.UseMnemonic = false;
        // 
        // txtPatientCode
        // 
        txtPatientCode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtPatientCode.Location = new System.Drawing.Point(345, 62);
        txtPatientCode.Name = "txtPatientCode";
        txtPatientCode.Size = new System.Drawing.Size(305, 24);
        txtPatientCode.TabIndex = 4;
        // 
        // lblPatientType
        // 
        lblPatientType.AutoSize = true;
        lblPatientType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblPatientType.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblPatientType.Location = new System.Drawing.Point(18, 98);
        lblPatientType.Name = "lblPatientType";
        lblPatientType.Size = new System.Drawing.Size(95, 17);
        lblPatientType.TabIndex = 5;
        lblPatientType.Text = "Patient Type *";
        lblPatientType.UseMnemonic = false;
        // 
        // cmbPatientType
        // 
        cmbPatientType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbPatientType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbPatientType.FormattingEnabled = true;
        cmbPatientType.Items.AddRange(new object[] { "Student", "Faculty", "Staff", "Visitor" });
        cmbPatientType.Location = new System.Drawing.Point(18, 118);
        cmbPatientType.Name = "cmbPatientType";
        cmbPatientType.Size = new System.Drawing.Size(305, 24);
        cmbPatientType.TabIndex = 6;
        // 
        // lblGradeLevel
        // 
        lblGradeLevel.AutoSize = true;
        lblGradeLevel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblGradeLevel.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblGradeLevel.Location = new System.Drawing.Point(345, 98);
        lblGradeLevel.Name = "lblGradeLevel";
        lblGradeLevel.Size = new System.Drawing.Size(74, 17);
        lblGradeLevel.TabIndex = 7;
        lblGradeLevel.Text = "Program *";
        lblGradeLevel.UseMnemonic = false;
        // 
        // cmbGradeLevel
        // 
        cmbGradeLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbGradeLevel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbGradeLevel.FormattingEnabled = true;
        cmbGradeLevel.Items.AddRange(new object[] {
            "Bachelor of Science in Information Technology (BSIT)",
            "Bachelor of Science in Computer Science (BSCS)",
            "Bachelor of Science in Business Administration (BSBA)",
            "Bachelor of Science in Office Administration (BSOA)",
            "Bachelor of Science in Hospitality Management (BSHM)",
            "Bachelor of Science in Tourism Management (BSTM)",
            "Bachelor of Secondary Education (BSE)"
        });
        cmbGradeLevel.Location = new System.Drawing.Point(345, 118);
        cmbGradeLevel.Name = "cmbGradeLevel";
        cmbGradeLevel.Size = new System.Drawing.Size(501, 24);
        cmbGradeLevel.TabIndex = 8;
        // 
        // lblSection
        // 
        lblSection.AutoSize = true;
        lblSection.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblSection.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblSection.Location = new System.Drawing.Point(18, 154);
        lblSection.Name = "lblSection";
        lblSection.Size = new System.Drawing.Size(100, 17);
        lblSection.TabIndex = 9;
        lblSection.Text = "Section / Room";
        lblSection.UseMnemonic = false;
        // 
        // txtSection
        // 
        txtSection.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtSection.Location = new System.Drawing.Point(18, 174);
        txtSection.Name = "txtSection";
        txtSection.Size = new System.Drawing.Size(150, 24);
        txtSection.TabIndex = 10;
        // 
        // lblGender
        // 
        lblGender.AutoSize = true;
        lblGender.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblGender.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblGender.Location = new System.Drawing.Point(180, 154);
        lblGender.Name = "lblGender";
        lblGender.Size = new System.Drawing.Size(52, 17);
        lblGender.TabIndex = 11;
        lblGender.Text = "Gender";
        lblGender.UseMnemonic = false;
        // 
        // cmbGender
        // 
        cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbGender.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbGender.FormattingEnabled = true;
        cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
        cmbGender.Location = new System.Drawing.Point(180, 174);
        cmbGender.Name = "cmbGender";
        cmbGender.Size = new System.Drawing.Size(145, 24);
        cmbGender.TabIndex = 12;
        // 
        // lblAge
        // 
        lblAge.AutoSize = true;
        lblAge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblAge.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblAge.Location = new System.Drawing.Point(345, 154);
        lblAge.Name = "lblAge";
        lblAge.Size = new System.Drawing.Size(32, 17);
        lblAge.TabIndex = 13;
        lblAge.Text = "Age";
        lblAge.UseMnemonic = false;
        // 
        // numAge
        // 
        numAge.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numAge.Location = new System.Drawing.Point(345, 174);
        numAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
        numAge.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
        numAge.Name = "numAge";
        numAge.Size = new System.Drawing.Size(120, 24);
        numAge.TabIndex = 14;
        numAge.Value = new decimal(new int[] { 0, 0, 0, 0 });
        numAge.ValueChanged += NumAge_ValueChanged;
        // 
        // lblDob
        // 
        lblDob.AutoSize = true;
        lblDob.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblDob.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblDob.Location = new System.Drawing.Point(480, 154);
        lblDob.Name = "lblDob";
        lblDob.Size = new System.Drawing.Size(88, 17);
        lblDob.TabIndex = 15;
        lblDob.Text = "Date of Birth";
        lblDob.UseMnemonic = false;
        // 
        // dtpDob
        // 
        dtpDob.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        dtpDob.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dtpDob.Location = new System.Drawing.Point(480, 174);
        dtpDob.Name = "dtpDob";
        dtpDob.ShowCheckBox = true;
        dtpDob.Checked = false;
        dtpDob.Size = new System.Drawing.Size(200, 24);
        dtpDob.TabIndex = 16;
        dtpDob.ValueChanged += DtpDob_ValueChanged;
        // 
        // card2
        // 
        card2.BackColor = System.Drawing.Color.White;
        card2.Controls.Add(lblSec2);
        card2.Controls.Add(lblBloodType);
        card2.Controls.Add(cmbBloodType);
        card2.Controls.Add(lblAllergies);
        card2.Controls.Add(txtAllergies);
        card2.Controls.Add(lblMedicalNotes);
        card2.Controls.Add(txtMedicalNotes);
        card2.Location = new System.Drawing.Point(20, 260);
        card2.Name = "card2";
        card2.Padding = new System.Windows.Forms.Padding(15);
        card2.Size = new System.Drawing.Size(866, 255);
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
        lblSec2.Size = new System.Drawing.Size(296, 17);
        lblSec2.TabIndex = 0;
        lblSec2.Text = "🩺  MEDICAL BACKGROUND & ALLERGIES";
        lblSec2.UseMnemonic = false;
        // 
        // lblBloodType
        // 
        lblBloodType.AutoSize = true;
        lblBloodType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblBloodType.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblBloodType.Location = new System.Drawing.Point(18, 42);
        lblBloodType.Name = "lblBloodType";
        lblBloodType.Size = new System.Drawing.Size(78, 17);
        lblBloodType.TabIndex = 1;
        lblBloodType.Text = "Blood Type";
        lblBloodType.UseMnemonic = false;
        // 
        // cmbBloodType
        // 
        cmbBloodType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbBloodType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbBloodType.FormattingEnabled = true;
        cmbBloodType.Items.AddRange(new object[] { "Unknown", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
        cmbBloodType.Location = new System.Drawing.Point(18, 62);
        cmbBloodType.Name = "cmbBloodType";
        cmbBloodType.Size = new System.Drawing.Size(205, 24);
        cmbBloodType.TabIndex = 2;
        // 
        // lblAllergies
        // 
        lblAllergies.AutoSize = true;
        lblAllergies.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblAllergies.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblAllergies.Location = new System.Drawing.Point(240, 42);
        lblAllergies.Name = "lblAllergies";
        lblAllergies.Size = new System.Drawing.Size(315, 17);
        lblAllergies.TabIndex = 3;
        lblAllergies.Text = "Known Allergies (Food, Meds, Environmental)";
        lblAllergies.UseMnemonic = false;
        // 
        // txtAllergies
        // 
        txtAllergies.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtAllergies.Location = new System.Drawing.Point(240, 62);
        txtAllergies.Name = "txtAllergies";
        txtAllergies.Size = new System.Drawing.Size(606, 24);
        txtAllergies.TabIndex = 4;
        txtAllergies.Text = "None";
        // 
        // lblMedicalNotes
        // 
        lblMedicalNotes.AutoSize = true;
        lblMedicalNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblMedicalNotes.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblMedicalNotes.Location = new System.Drawing.Point(18, 98);
        lblMedicalNotes.Name = "lblMedicalNotes";
        lblMedicalNotes.Size = new System.Drawing.Size(400, 17);
        lblMedicalNotes.TabIndex = 5;
        lblMedicalNotes.Text = "Medical History / Pre-existing Conditions / Maintenance";
        lblMedicalNotes.UseMnemonic = false;
        // 
        // txtMedicalNotes
        // 
        txtMedicalNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtMedicalNotes.Location = new System.Drawing.Point(18, 118);
        txtMedicalNotes.Multiline = true;
        txtMedicalNotes.Name = "txtMedicalNotes";
        txtMedicalNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        txtMedicalNotes.Size = new System.Drawing.Size(828, 120);
        txtMedicalNotes.TabIndex = 6;
        // 
        // card3
        // 
        card3.BackColor = System.Drawing.Color.White;
        card3.Controls.Add(lblSec3);
        card3.Controls.Add(lblContactName);
        card3.Controls.Add(txtContactName);
        card3.Controls.Add(lblContactRelation);
        card3.Controls.Add(txtContactRelation);
        card3.Controls.Add(lblContactPhone);
        card3.Controls.Add(txtContactPhone);
        card3.Location = new System.Drawing.Point(20, 530);
        card3.Name = "card3";
        card3.Padding = new System.Windows.Forms.Padding(15);
        card3.Size = new System.Drawing.Size(866, 140);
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
        lblSec3.Size = new System.Drawing.Size(298, 17);
        lblSec3.TabIndex = 0;
        lblSec3.Text = "📞  EMERGENCY CONTACT INFORMATION";
        lblSec3.UseMnemonic = false;
        // 
        // lblContactName
        // 
        lblContactName.AutoSize = true;
        lblContactName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblContactName.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblContactName.Location = new System.Drawing.Point(18, 42);
        lblContactName.Name = "lblContactName";
        lblContactName.Size = new System.Drawing.Size(176, 17);
        lblContactName.TabIndex = 1;
        lblContactName.Text = "Guardian / Contact Name";
        lblContactName.UseMnemonic = false;
        // 
        // txtContactName
        // 
        txtContactName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtContactName.Location = new System.Drawing.Point(18, 62);
        txtContactName.Name = "txtContactName";
        txtContactName.Size = new System.Drawing.Size(205, 24);
        txtContactName.TabIndex = 2;
        // 
        // lblContactRelation
        // 
        lblContactRelation.AutoSize = true;
        lblContactRelation.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblContactRelation.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblContactRelation.Location = new System.Drawing.Point(240, 42);
        lblContactRelation.Name = "lblContactRelation";
        lblContactRelation.Size = new System.Drawing.Size(89, 17);
        lblContactRelation.TabIndex = 3;
        lblContactRelation.Text = "Relationship";
        lblContactRelation.UseMnemonic = false;
        // 
        // txtContactRelation
        // 
        txtContactRelation.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtContactRelation.Location = new System.Drawing.Point(240, 62);
        txtContactRelation.Name = "txtContactRelation";
        txtContactRelation.Size = new System.Drawing.Size(185, 24);
        txtContactRelation.TabIndex = 4;
        txtContactRelation.Text = "Parent";
        // 
        // lblContactPhone
        // 
        lblContactPhone.AutoSize = true;
        lblContactPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblContactPhone.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblContactPhone.Location = new System.Drawing.Point(445, 42);
        lblContactPhone.Name = "lblContactPhone";
        lblContactPhone.Size = new System.Drawing.Size(155, 17);
        lblContactPhone.TabIndex = 5;
        lblContactPhone.Text = "Contact Phone Number";
        lblContactPhone.UseMnemonic = false;
        // 
        // txtContactPhone
        // 
        txtContactPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtContactPhone.Location = new System.Drawing.Point(445, 62);
        txtContactPhone.Name = "txtContactPhone";
        txtContactPhone.Size = new System.Drawing.Size(205, 24);
        txtContactPhone.TabIndex = 6;
        // 
        // PatientDetailForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        ClientSize = new System.Drawing.Size(920, 741);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PatientDetailForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Patient Information";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        card1.ResumeLayout(false);
        card1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
        card2.ResumeLayout(false);
        card2.PerformLayout();
        card3.ResumeLayout(false);
        card3.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Panel pnlIcon;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Panel pnlFooter;
    private System.Windows.Forms.Button btnSaveAndVisit;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Panel pnlBody;
    private System.Windows.Forms.Panel card1;
    private System.Windows.Forms.Label lblSec1;
    private System.Windows.Forms.Label lblFullName;
    private System.Windows.Forms.TextBox txtFullName;
    private System.Windows.Forms.Label lblPatientCode;
    private System.Windows.Forms.TextBox txtPatientCode;
    private System.Windows.Forms.Label lblPatientType;
    private System.Windows.Forms.ComboBox cmbPatientType;
    private System.Windows.Forms.Label lblGradeLevel;
    private System.Windows.Forms.ComboBox cmbGradeLevel;
    private System.Windows.Forms.Label lblSection;
    private System.Windows.Forms.TextBox txtSection;
    private System.Windows.Forms.Label lblGender;
    private System.Windows.Forms.ComboBox cmbGender;
    private System.Windows.Forms.Label lblAge;
    private System.Windows.Forms.NumericUpDown numAge;
    private System.Windows.Forms.Label lblDob;
    private System.Windows.Forms.DateTimePicker dtpDob;
    private System.Windows.Forms.Panel card2;
    private System.Windows.Forms.Label lblSec2;
    private System.Windows.Forms.Label lblBloodType;
    private System.Windows.Forms.ComboBox cmbBloodType;
    private System.Windows.Forms.Label lblAllergies;
    private System.Windows.Forms.TextBox txtAllergies;
    private System.Windows.Forms.Label lblMedicalNotes;
    private System.Windows.Forms.TextBox txtMedicalNotes;
    private System.Windows.Forms.Panel card3;
    private System.Windows.Forms.Label lblSec3;
    private System.Windows.Forms.Label lblContactName;
    private System.Windows.Forms.TextBox txtContactName;
    private System.Windows.Forms.Label lblContactRelation;
    private System.Windows.Forms.TextBox txtContactRelation;
    private System.Windows.Forms.Label lblContactPhone;
    private System.Windows.Forms.TextBox txtContactPhone;
}
