using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;
//asdasd
public class MedicineDetailForm : Form
{
    private readonly ClinicService _service;
    private readonly Medicine? _existingMed;

    private TextBox txtItemCode = null!;
    private TextBox txtBrandName = null!;
    private TextBox txtGenericName = null!;
    private ComboBox cmbCategory = null!;
    private TextBox txtDosage = null!;
    private ComboBox cmbDosageForm = null!;
    private ComboBox cmbUnit = null!;
    private NumericUpDown numStock = null!;
    private NumericUpDown numReorder = null!;
    private TextBox txtBatch = null!;
    private DateTimePicker dtpExpiry = null!;
    private TextBox txtSupplier = null!;
    private TextBox txtLocation = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

    public MedicineDetailForm(ClinicService service, Medicine? existing = null)
    {
        _service = service;
        _existingMed = existing;
        InitializeComponent();
        LoadData();
    }

    private void InitializeComponent()
    {
        bool isEdit = _existingMed != null;
        this.Text = isEdit ? "Edit Medicine Details" : "Add New Medicine / Supply";
        this.Size = new Size(740, 760);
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
            e.Graphics.DrawString("💊", f, b, new RectangleF(0, 0, pnlIcon.Width, pnlIcon.Height), sf);
        };

        var lblTitle = new Label
        {
            Text = isEdit ? $"Edit: {_existingMed!.BrandName} ({_existingMed.GenericName})" : "Add New Pharmacy / Inventory Item",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(72, 14),
            AutoSize = true,
            UseMnemonic = false
        };

        var lblSub = new Label
        {
            Text = isEdit ? "Update stock parameters, storage location, and batch details" : "Register a new medicine or medical supply item into clinic inventory",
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
            Text = isEdit ? "💾 Update Medicine" : "💾 Save Medicine",
            Size = new Size(160, 38),
            Location = new Point(pnlFooter.Width - 285, 13),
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

        // SECTION 1: Product Information
        var card1 = CreateCard(cardW, 205);
        card1.Location = new Point(20, curY);

        var lblSec1 = new Label { Text = "📦  PRODUCT & PHARMACEUTICAL INFORMATION", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = AppColors.Primary, Location = new Point(18, 14), AutoSize = true, UseMnemonic = false };
        card1.Controls.Add(lblSec1);

        int cy = 42;
        card1.Controls.Add(new Label { Text = "Item Code / SKU *", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card1.Controls.Add(new Label { Text = "Brand / Trade Name *", Location = new Point(345, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        txtItemCode = new TextBox { Location = new Point(18, cy), Size = new Size(305, 28), Font = new Font("Segoe UI", 9.5f) };
        txtBrandName = new TextBox { Location = new Point(345, cy), Size = new Size(305, 28), Font = new Font("Segoe UI", 9.5f) };
        card1.Controls.Add(txtItemCode);
        card1.Controls.Add(txtBrandName);
        cy += 36;

        card1.Controls.Add(new Label { Text = "Generic Name *", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card1.Controls.Add(new Label { Text = "Therapeutic Class *", Location = new Point(345, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        txtGenericName = new TextBox { Location = new Point(18, cy), Size = new Size(305, 28), Font = new Font("Segoe UI", 9.5f) };
        cmbCategory = new ComboBox { Location = new Point(345, cy), Size = new Size(305, 28), Font = new Font("Segoe UI", 9.5f) };
        cmbCategory.Items.AddRange(new object[] { "Analgesic/Antipyretic", "Antihistamine", "Antacid", "Antispasmodic", "First Aid/Antiseptic", "Ointment", "Electrolytes", "Others" });
        cmbCategory.SelectedIndex = 0;
        card1.Controls.Add(txtGenericName);
        card1.Controls.Add(cmbCategory);
        cy += 36;

        card1.Controls.Add(new Label { Text = "Dosage / Strength (e.g. 500mg)", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card1.Controls.Add(new Label { Text = "Dosage Form", Location = new Point(345, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        txtDosage = new TextBox { Location = new Point(18, cy), Size = new Size(305, 28), Font = new Font("Segoe UI", 9.5f) };
        cmbDosageForm = new ComboBox { Location = new Point(345, cy), Size = new Size(305, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
        cmbDosageForm.Items.AddRange(new object[] { "Tablet", "Capsule", "Syrup", "Suspension", "Cream/Ointment", "Liquid/Solution", "Spray", "Sachet" });
        cmbDosageForm.SelectedIndex = 0;
        card1.Controls.Add(txtDosage);
        card1.Controls.Add(cmbDosageForm);

        pnlBody.Controls.Add(card1);
        curY += 220;

        // SECTION 2: Stock & Inventory
        var card2 = CreateCard(cardW, 125);
        card2.Location = new Point(20, curY);

        var lblSec2 = new Label { Text = "📊  STOCK QUANTITIES & PACKAGING", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = AppColors.Primary, Location = new Point(18, 14), AutoSize = true, UseMnemonic = false };
        card2.Controls.Add(lblSec2);

        cy = 42;
        card2.Controls.Add(new Label { Text = "Current Stock Quantity", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card2.Controls.Add(new Label { Text = "Reorder Alert Level", Location = new Point(240, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card2.Controls.Add(new Label { Text = "Unit of Measure", Location = new Point(460, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        numStock = new NumericUpDown { Location = new Point(18, cy), Size = new Size(205, 28), Maximum = 100000, Value = 50, Font = new Font("Segoe UI", 9.5f) };
        numReorder = new NumericUpDown { Location = new Point(240, cy), Size = new Size(205, 28), Maximum = 10000, Value = 15, Font = new Font("Segoe UI", 9.5f) };
        cmbUnit = new ComboBox { Location = new Point(460, cy), Size = new Size(190, 28), Font = new Font("Segoe UI", 9.5f) };
        cmbUnit.Items.AddRange(new object[] { "tablets", "capsules", "bottles", "tubes", "sachets", "pieces", "packs" });
        cmbUnit.SelectedIndex = 0;

        card2.Controls.Add(numStock);
        card2.Controls.Add(numReorder);
        card2.Controls.Add(cmbUnit);

        pnlBody.Controls.Add(card2);
        curY += 140;

        // SECTION 3: Batch, Expiry & Supplier
        var card3 = CreateCard(cardW, 160);
        card3.Location = new Point(20, curY);

        var lblSec3 = new Label { Text = "🗓️  BATCH, EXPIRY & STORAGE LOCATION", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = AppColors.Primary, Location = new Point(18, 14), AutoSize = true, UseMnemonic = false };
        card3.Controls.Add(lblSec3);

        cy = 42;
        card3.Controls.Add(new Label { Text = "Batch / Lot Number", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card3.Controls.Add(new Label { Text = "Expiry Date", Location = new Point(345, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        txtBatch = new TextBox { Location = new Point(18, cy), Size = new Size(305, 28), Font = new Font("Segoe UI", 9.5f) };
        dtpExpiry = new DateTimePicker { Location = new Point(345, cy), Size = new Size(305, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddYears(1), Font = new Font("Segoe UI", 9.5f) };
        card3.Controls.Add(txtBatch);
        card3.Controls.Add(dtpExpiry);
        cy += 36;

        card3.Controls.Add(new Label { Text = "Supplier / Procurement Source", Location = new Point(18, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        card3.Controls.Add(new Label { Text = "Storage Location (Shelf / Cabinet)", Location = new Point(345, cy), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        cy += 20;

        txtSupplier = new TextBox { Location = new Point(18, cy), Size = new Size(305, 28), Text = "DepEd Central / Clinic Supply", Font = new Font("Segoe UI", 9.5f) };
        txtLocation = new TextBox { Location = new Point(345, cy), Size = new Size(305, 28), Text = "Cabinet A - Shelf 1", Font = new Font("Segoe UI", 9.5f) };
        card3.Controls.Add(txtSupplier);
        card3.Controls.Add(txtLocation);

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
        if (_existingMed != null)
        {
            txtItemCode.Text = _existingMed.ItemCode;
            txtBrandName.Text = _existingMed.BrandName;
            txtGenericName.Text = _existingMed.GenericName;
            cmbCategory.Text = _existingMed.Category;
            txtDosage.Text = _existingMed.Dosage;
            cmbDosageForm.SelectedItem = _existingMed.DosageForm;
            cmbUnit.Text = _existingMed.Unit;
            numStock.Value = Math.Max(0, _existingMed.CurrentStock);
            numReorder.Value = Math.Max(0, _existingMed.ReorderLevel);
            txtBatch.Text = _existingMed.BatchNumber;
            if (DateTime.TryParse(_existingMed.ExpiryDate, out var exp))
                dtpExpiry.Value = exp;
            txtSupplier.Text = _existingMed.Supplier;
            txtLocation.Text = _existingMed.StorageLocation;
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtItemCode.Text))
        {
            MessageBox.Show("Please enter the Item Code / SKU.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtItemCode.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtBrandName.Text))
        {
            MessageBox.Show("Please enter the Brand Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBrandName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtGenericName.Text))
        {
            MessageBox.Show("Please enter the Generic Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtGenericName.Focus();
            return;
        }

        var med = _existingMed ?? new Medicine();
        med.ItemCode = txtItemCode.Text.Trim();
        med.BrandName = txtBrandName.Text.Trim();
        med.GenericName = txtGenericName.Text.Trim();
        med.Category = cmbCategory.Text.Trim();
        med.Dosage = txtDosage.Text.Trim();
        med.DosageForm = cmbDosageForm.SelectedItem?.ToString() ?? "Tablet";
        med.Unit = cmbUnit.Text.Trim();
        med.CurrentStock = (int)numStock.Value;
        med.ReorderLevel = (int)numReorder.Value;
        med.BatchNumber = txtBatch.Text.Trim();
        med.ExpiryDate = dtpExpiry.Value.ToString("yyyy-MM-dd");
        med.Supplier = txtSupplier.Text.Trim();
        med.StorageLocation = txtLocation.Text.Trim();

        try
        {
            if (_existingMed == null)
            {
                _service.CreateMedicine(med);
            }
            else
            {
                _service.UpdateMedicine(med);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to save medicine: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
