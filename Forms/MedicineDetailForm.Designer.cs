namespace SCMS_WinForms.Forms;

partial class MedicineDetailForm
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
        lblItemCode = new System.Windows.Forms.Label();
        txtItemCode = new System.Windows.Forms.TextBox();
        lblBrandName = new System.Windows.Forms.Label();
        txtBrandName = new System.Windows.Forms.TextBox();
        lblGenericName = new System.Windows.Forms.Label();
        txtGenericName = new System.Windows.Forms.TextBox();
        lblCategory = new System.Windows.Forms.Label();
        cmbCategory = new System.Windows.Forms.ComboBox();
        lblDosage = new System.Windows.Forms.Label();
        txtDosage = new System.Windows.Forms.TextBox();
        lblDosageForm = new System.Windows.Forms.Label();
        cmbDosageForm = new System.Windows.Forms.ComboBox();
        card2 = new System.Windows.Forms.Panel();
        lblSec2 = new System.Windows.Forms.Label();
        lblStock = new System.Windows.Forms.Label();
        numStock = new System.Windows.Forms.NumericUpDown();
        lblReorder = new System.Windows.Forms.Label();
        numReorder = new System.Windows.Forms.NumericUpDown();
        lblUnit = new System.Windows.Forms.Label();
        cmbUnit = new System.Windows.Forms.ComboBox();
        card3 = new System.Windows.Forms.Panel();
        lblSec3 = new System.Windows.Forms.Label();
        lblBatch = new System.Windows.Forms.Label();
        txtBatch = new System.Windows.Forms.TextBox();
        lblExpiry = new System.Windows.Forms.Label();
        dtpExpiry = new System.Windows.Forms.DateTimePicker();
        lblSupplier = new System.Windows.Forms.Label();
        txtSupplier = new System.Windows.Forms.TextBox();
        lblLocation = new System.Windows.Forms.Label();
        txtLocation = new System.Windows.Forms.TextBox();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        pnlBody.SuspendLayout();
        card1.SuspendLayout();
        card2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numReorder).BeginInit();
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
        lblTitle.Size = new System.Drawing.Size(260, 25);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Add New Medicine / Supply";
        lblTitle.UseMnemonic = false;
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(200, 170, 178);
        lblSub.Location = new System.Drawing.Point(74, 38);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(370, 15);
        lblSub.TabIndex = 2;
        lblSub.Text = "Register a new medicine or medical supply item into clinic inventory";
        lblSub.UseMnemonic = false;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = System.Drawing.Color.White;
        pnlFooter.Controls.Add(btnSave);
        pnlFooter.Controls.Add(btnCancel);
        pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlFooter.Location = new System.Drawing.Point(0, 656);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
        pnlFooter.Size = new System.Drawing.Size(724, 65);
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
        btnSave.Location = new System.Drawing.Point(439, 13);
        btnSave.Name = "btnSave";
        btnSave.Size = new System.Drawing.Size(160, 38);
        btnSave.TabIndex = 0;
        btnSave.Text = "💾 Save Medicine";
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
        btnCancel.Location = new System.Drawing.Point(609, 13);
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
        pnlBody.Size = new System.Drawing.Size(724, 586);
        pnlBody.TabIndex = 2;
        // 
        // card1
        // 
        card1.BackColor = System.Drawing.Color.White;
        card1.Controls.Add(lblSec1);
        card1.Controls.Add(lblItemCode);
        card1.Controls.Add(txtItemCode);
        card1.Controls.Add(lblBrandName);
        card1.Controls.Add(txtBrandName);
        card1.Controls.Add(lblGenericName);
        card1.Controls.Add(txtGenericName);
        card1.Controls.Add(lblCategory);
        card1.Controls.Add(cmbCategory);
        card1.Controls.Add(lblDosage);
        card1.Controls.Add(txtDosage);
        card1.Controls.Add(lblDosageForm);
        card1.Controls.Add(cmbDosageForm);
        card1.Location = new System.Drawing.Point(20, 15);
        card1.Name = "card1";
        card1.Padding = new System.Windows.Forms.Padding(15);
        card1.Size = new System.Drawing.Size(670, 205);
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
        lblSec1.Size = new System.Drawing.Size(350, 17);
        lblSec1.TabIndex = 0;
        lblSec1.Text = "📦  PRODUCT & PHARMACEUTICAL INFORMATION";
        lblSec1.UseMnemonic = false;
        // 
        // lblItemCode
        // 
        lblItemCode.AutoSize = true;
        lblItemCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblItemCode.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblItemCode.Location = new System.Drawing.Point(18, 42);
        lblItemCode.Name = "lblItemCode";
        lblItemCode.Size = new System.Drawing.Size(126, 17);
        lblItemCode.TabIndex = 1;
        lblItemCode.Text = "Item Code / SKU *";
        lblItemCode.UseMnemonic = false;
        // 
        // txtItemCode
        // 
        txtItemCode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtItemCode.Location = new System.Drawing.Point(18, 62);
        txtItemCode.Name = "txtItemCode";
        txtItemCode.Size = new System.Drawing.Size(305, 24);
        txtItemCode.TabIndex = 2;
        // 
        // lblBrandName
        // 
        lblBrandName.AutoSize = true;
        lblBrandName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblBrandName.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblBrandName.Location = new System.Drawing.Point(345, 42);
        lblBrandName.Name = "lblBrandName";
        lblBrandName.Size = new System.Drawing.Size(148, 17);
        lblBrandName.TabIndex = 3;
        lblBrandName.Text = "Brand / Trade Name *";
        lblBrandName.UseMnemonic = false;
        // 
        // txtBrandName
        // 
        txtBrandName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtBrandName.Location = new System.Drawing.Point(345, 62);
        txtBrandName.Name = "txtBrandName";
        txtBrandName.Size = new System.Drawing.Size(305, 24);
        txtBrandName.TabIndex = 4;
        // 
        // lblGenericName
        // 
        lblGenericName.AutoSize = true;
        lblGenericName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblGenericName.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblGenericName.Location = new System.Drawing.Point(18, 98);
        lblGenericName.Name = "lblGenericName";
        lblGenericName.Size = new System.Drawing.Size(107, 17);
        lblGenericName.TabIndex = 5;
        lblGenericName.Text = "Generic Name *";
        lblGenericName.UseMnemonic = false;
        // 
        // txtGenericName
        // 
        txtGenericName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtGenericName.Location = new System.Drawing.Point(18, 118);
        txtGenericName.Name = "txtGenericName";
        txtGenericName.Size = new System.Drawing.Size(305, 24);
        txtGenericName.TabIndex = 6;
        // 
        // lblCategory
        // 
        lblCategory.AutoSize = true;
        lblCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblCategory.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblCategory.Location = new System.Drawing.Point(345, 98);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new System.Drawing.Size(133, 17);
        lblCategory.TabIndex = 7;
        lblCategory.Text = "Therapeutic Class *";
        lblCategory.UseMnemonic = false;
        // 
        // cmbCategory
        // 
        cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Items.AddRange(new object[] { "Analgesic/Antipyretic", "Antihistamine", "Antacid", "Antispasmodic", "First Aid/Antiseptic", "Ointment", "Electrolytes", "Others" });
        cmbCategory.Location = new System.Drawing.Point(345, 118);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new System.Drawing.Size(305, 24);
        cmbCategory.TabIndex = 8;
        // 
        // lblDosage
        // 
        lblDosage.AutoSize = true;
        lblDosage.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblDosage.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblDosage.Location = new System.Drawing.Point(18, 154);
        lblDosage.Name = "lblDosage";
        lblDosage.Size = new System.Drawing.Size(209, 17);
        lblDosage.TabIndex = 9;
        lblDosage.Text = "Dosage / Strength (e.g. 500mg)";
        lblDosage.UseMnemonic = false;
        // 
        // txtDosage
        // 
        txtDosage.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtDosage.Location = new System.Drawing.Point(18, 174);
        txtDosage.Name = "txtDosage";
        txtDosage.Size = new System.Drawing.Size(305, 24);
        txtDosage.TabIndex = 10;
        // 
        // lblDosageForm
        // 
        lblDosageForm.AutoSize = true;
        lblDosageForm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblDosageForm.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblDosageForm.Location = new System.Drawing.Point(345, 154);
        lblDosageForm.Name = "lblDosageForm";
        lblDosageForm.Size = new System.Drawing.Size(90, 17);
        lblDosageForm.TabIndex = 11;
        lblDosageForm.Text = "Dosage Form";
        lblDosageForm.UseMnemonic = false;
        // 
        // cmbDosageForm
        // 
        cmbDosageForm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbDosageForm.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbDosageForm.FormattingEnabled = true;
        cmbDosageForm.Items.AddRange(new object[] { "Tablet", "Capsule", "Syrup", "Suspension", "Cream/Ointment", "Liquid/Solution", "Spray", "Sachet" });
        cmbDosageForm.Location = new System.Drawing.Point(345, 174);
        cmbDosageForm.Name = "cmbDosageForm";
        cmbDosageForm.Size = new System.Drawing.Size(305, 24);
        cmbDosageForm.TabIndex = 12;
        // 
        // card2
        // 
        card2.BackColor = System.Drawing.Color.White;
        card2.Controls.Add(lblSec2);
        card2.Controls.Add(lblStock);
        card2.Controls.Add(numStock);
        card2.Controls.Add(lblReorder);
        card2.Controls.Add(numReorder);
        card2.Controls.Add(lblUnit);
        card2.Controls.Add(cmbUnit);
        card2.Location = new System.Drawing.Point(20, 235);
        card2.Name = "card2";
        card2.Padding = new System.Windows.Forms.Padding(15);
        card2.Size = new System.Drawing.Size(670, 125);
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
        lblSec2.Size = new System.Drawing.Size(268, 17);
        lblSec2.TabIndex = 0;
        lblSec2.Text = "📊  STOCK QUANTITIES & PACKAGING";
        lblSec2.UseMnemonic = false;
        // 
        // lblStock
        // 
        lblStock.AutoSize = true;
        lblStock.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblStock.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblStock.Location = new System.Drawing.Point(18, 42);
        lblStock.Name = "lblStock";
        lblStock.Size = new System.Drawing.Size(155, 17);
        lblStock.TabIndex = 1;
        lblStock.Text = "Current Stock Quantity";
        lblStock.UseMnemonic = false;
        // 
        // numStock
        // 
        numStock.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numStock.Location = new System.Drawing.Point(18, 62);
        numStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numStock.Name = "numStock";
        numStock.Size = new System.Drawing.Size(205, 24);
        numStock.TabIndex = 2;
        numStock.Value = new decimal(new int[] { 50, 0, 0, 0 });
        // 
        // lblReorder
        // 
        lblReorder.AutoSize = true;
        lblReorder.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblReorder.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblReorder.Location = new System.Drawing.Point(240, 42);
        lblReorder.Name = "lblReorder";
        lblReorder.Size = new System.Drawing.Size(130, 17);
        lblReorder.TabIndex = 3;
        lblReorder.Text = "Reorder Alert Level";
        lblReorder.UseMnemonic = false;
        // 
        // numReorder
        // 
        numReorder.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numReorder.Location = new System.Drawing.Point(240, 62);
        numReorder.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numReorder.Name = "numReorder";
        numReorder.Size = new System.Drawing.Size(205, 24);
        numReorder.TabIndex = 4;
        numReorder.Value = new decimal(new int[] { 15, 0, 0, 0 });
        // 
        // lblUnit
        // 
        lblUnit.AutoSize = true;
        lblUnit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblUnit.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblUnit.Location = new System.Drawing.Point(460, 42);
        lblUnit.Name = "lblUnit";
        lblUnit.Size = new System.Drawing.Size(113, 17);
        lblUnit.TabIndex = 5;
        lblUnit.Text = "Unit of Measure";
        lblUnit.UseMnemonic = false;
        // 
        // cmbUnit
        // 
        cmbUnit.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbUnit.FormattingEnabled = true;
        cmbUnit.Items.AddRange(new object[] { "tablets", "capsules", "bottles", "tubes", "sachets", "pieces", "packs" });
        cmbUnit.Location = new System.Drawing.Point(460, 62);
        cmbUnit.Name = "cmbUnit";
        cmbUnit.Size = new System.Drawing.Size(190, 24);
        cmbUnit.TabIndex = 6;
        // 
        // card3
        // 
        card3.BackColor = System.Drawing.Color.White;
        card3.Controls.Add(lblSec3);
        card3.Controls.Add(lblBatch);
        card3.Controls.Add(txtBatch);
        card3.Controls.Add(lblExpiry);
        card3.Controls.Add(dtpExpiry);
        card3.Controls.Add(lblSupplier);
        card3.Controls.Add(txtSupplier);
        card3.Controls.Add(lblLocation);
        card3.Controls.Add(txtLocation);
        card3.Location = new System.Drawing.Point(20, 375);
        card3.Name = "card3";
        card3.Padding = new System.Windows.Forms.Padding(15);
        card3.Size = new System.Drawing.Size(670, 160);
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
        lblSec3.Size = new System.Drawing.Size(306, 17);
        lblSec3.TabIndex = 0;
        lblSec3.Text = "🗓️  BATCH, EXPIRY & STORAGE LOCATION";
        lblSec3.UseMnemonic = false;
        // 
        // lblBatch
        // 
        lblBatch.AutoSize = true;
        lblBatch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblBatch.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblBatch.Location = new System.Drawing.Point(18, 42);
        lblBatch.Name = "lblBatch";
        lblBatch.Size = new System.Drawing.Size(133, 17);
        lblBatch.TabIndex = 1;
        lblBatch.Text = "Batch / Lot Number";
        lblBatch.UseMnemonic = false;
        // 
        // txtBatch
        // 
        txtBatch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtBatch.Location = new System.Drawing.Point(18, 62);
        txtBatch.Name = "txtBatch";
        txtBatch.Size = new System.Drawing.Size(305, 24);
        txtBatch.TabIndex = 2;
        // 
        // lblExpiry
        // 
        lblExpiry.AutoSize = true;
        lblExpiry.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblExpiry.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblExpiry.Location = new System.Drawing.Point(345, 42);
        lblExpiry.Name = "lblExpiry";
        lblExpiry.Size = new System.Drawing.Size(78, 17);
        lblExpiry.TabIndex = 3;
        lblExpiry.Text = "Expiry Date";
        lblExpiry.UseMnemonic = false;
        // 
        // dtpExpiry
        // 
        dtpExpiry.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dtpExpiry.Location = new System.Drawing.Point(345, 62);
        dtpExpiry.Name = "dtpExpiry";
        dtpExpiry.Size = new System.Drawing.Size(305, 24);
        dtpExpiry.TabIndex = 4;
        // 
        // lblSupplier
        // 
        lblSupplier.AutoSize = true;
        lblSupplier.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblSupplier.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblSupplier.Location = new System.Drawing.Point(18, 98);
        lblSupplier.Name = "lblSupplier";
        lblSupplier.Size = new System.Drawing.Size(199, 17);
        lblSupplier.TabIndex = 5;
        lblSupplier.Text = "Supplier / Procurement Source";
        lblSupplier.UseMnemonic = false;
        // 
        // txtSupplier
        // 
        txtSupplier.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtSupplier.Location = new System.Drawing.Point(18, 118);
        txtSupplier.Name = "txtSupplier";
        txtSupplier.Size = new System.Drawing.Size(305, 24);
        txtSupplier.TabIndex = 6;
        txtSupplier.Text = "DepEd Central / Clinic Supply";
        // 
        // lblLocation
        // 
        lblLocation.AutoSize = true;
        lblLocation.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblLocation.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblLocation.Location = new System.Drawing.Point(345, 98);
        lblLocation.Name = "lblLocation";
        lblLocation.Size = new System.Drawing.Size(225, 17);
        lblLocation.TabIndex = 7;
        lblLocation.Text = "Storage Location (Shelf / Cabinet)";
        lblLocation.UseMnemonic = false;
        // 
        // txtLocation
        // 
        txtLocation.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtLocation.Location = new System.Drawing.Point(345, 118);
        txtLocation.Name = "txtLocation";
        txtLocation.Size = new System.Drawing.Size(305, 24);
        txtLocation.TabIndex = 8;
        txtLocation.Text = "Cabinet A - Shelf 1";
        // 
        // MedicineDetailForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        ClientSize = new System.Drawing.Size(724, 721);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "MedicineDetailForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Medicine Details";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        card1.ResumeLayout(false);
        card1.PerformLayout();
        card2.ResumeLayout(false);
        card2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
        ((System.ComponentModel.ISupportInitialize)numReorder).EndInit();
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
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Panel pnlBody;
    private System.Windows.Forms.Panel card1;
    private System.Windows.Forms.Label lblSec1;
    private System.Windows.Forms.Label lblItemCode;
    private System.Windows.Forms.TextBox txtItemCode;
    private System.Windows.Forms.Label lblBrandName;
    private System.Windows.Forms.TextBox txtBrandName;
    private System.Windows.Forms.Label lblGenericName;
    private System.Windows.Forms.TextBox txtGenericName;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.Label lblDosage;
    private System.Windows.Forms.TextBox txtDosage;
    private System.Windows.Forms.Label lblDosageForm;
    private System.Windows.Forms.ComboBox cmbDosageForm;
    private System.Windows.Forms.Panel card2;
    private System.Windows.Forms.Label lblSec2;
    private System.Windows.Forms.Label lblStock;
    private System.Windows.Forms.NumericUpDown numStock;
    private System.Windows.Forms.Label lblReorder;
    private System.Windows.Forms.NumericUpDown numReorder;
    private System.Windows.Forms.Label lblUnit;
    private System.Windows.Forms.ComboBox cmbUnit;
    private System.Windows.Forms.Panel card3;
    private System.Windows.Forms.Label lblSec3;
    private System.Windows.Forms.Label lblBatch;
    private System.Windows.Forms.TextBox txtBatch;
    private System.Windows.Forms.Label lblExpiry;
    private System.Windows.Forms.DateTimePicker dtpExpiry;
    private System.Windows.Forms.Label lblSupplier;
    private System.Windows.Forms.TextBox txtSupplier;
    private System.Windows.Forms.Label lblLocation;
    private System.Windows.Forms.TextBox txtLocation;
}
