using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class MedicineDetailForm : Form
{
    private readonly ClinicService? _service;
    private readonly Medicine? _existingMed;

    public MedicineDetailForm() : this(null!, null)
    {
    }

    public MedicineDetailForm(ClinicService service, Medicine? existing = null)
    {
        _service = service;
        _existingMed = existing;
        InitializeComponent();
        ConfigureRuntimeElements();
        if (_service != null)
        {
            LoadData();
        }
    }

    private void ConfigureRuntimeElements()
    {
        bool isEdit = _existingMed != null;
        this.Text = isEdit ? "Edit Medicine Details" : "Add New Medicine / Supply";
        lblTitle.Text = isEdit ? $"Edit: {_existingMed!.BrandName} ({_existingMed.GenericName})" : "Add New Pharmacy / Inventory Item";
        lblSub.Text = isEdit ? "Update stock parameters, storage location, and batch details" : "Register a new medicine or medical supply item into clinic inventory";
        btnSave.Text = isEdit ? "💾 Update Medicine" : "💾 Save Medicine";

        AppColors.ApplyAppIcon(this);
    }

    private void PnlIcon_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var f = new Font("Segoe UI", 16f, FontStyle.Bold);
        using var b = new SolidBrush(Color.White);
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        e.Graphics.DrawString("💊", f, b, new RectangleF(0, 0, pnlIcon.Width, pnlIcon.Height), sf);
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
        if (_service == null) return;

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

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}
