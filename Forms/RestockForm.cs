using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class RestockForm : Form
{
    private readonly ClinicService _service;
    private readonly Medicine _medicine;

    public RestockForm() : this(null!, new Medicine())
    {
    }

    public RestockForm(ClinicService service, Medicine medicine)
    {
        _service = service;
        _medicine = medicine;
        InitializeComponent();
        ConfigureRuntimeElements();
    }

    private void ConfigureRuntimeElements()
    {
        this.Text = $"Restock Medicine - {_medicine.BrandName}";
        lblTitle.Text = $"Restock: {_medicine.BrandName}";
        lblSub.Text = $"{_medicine.GenericName} ({_medicine.Dosage}) • Current Stock: {_medicine.CurrentStock} {_medicine.Unit}";
        lblQty.Text = $"Quantity to Add ({_medicine.Unit}) *";
        txtBatchNumber.Text = _medicine.BatchNumber;
        if (DateTime.TryParse(_medicine.ExpiryDate, out var exp))
            dtpExpiry.Value = exp;
        else
            dtpExpiry.Value = DateTime.Now.AddYears(1);

        AppColors.ApplyAppIcon(this);
    }

    private void PnlIcon_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var f = new Font("Segoe UI", 16f, FontStyle.Bold);
        using var b = new SolidBrush(Color.White);
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        e.Graphics.DrawString("📦", f, b, new RectangleF(0, 0, pnlIcon.Width, pnlIcon.Height), sf);
    }

    private void PnlFooter_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppColors.CardBorder, 1);
        e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
    }

    private void Card_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppColors.CardBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
    }

    private void BtnRestock_Click(object? sender, EventArgs e)
    {
        int qty = (int)numQuantity.Value;
        if (qty <= 0)
        {
            ClinicMessage.Show("Please enter a valid restock quantity greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var dto = new RestockDto
        {
            MedicineId = _medicine.Id,
            Quantity = qty,
            BatchNumber = txtBatchNumber.Text.Trim(),
            ExpiryDate = dtpExpiry.Value.ToString("yyyy-MM-dd"),
            Notes = txtNotes.Text.Trim(),
            PerformedBy = txtPerformedBy.Text.Trim()
        };

        try
        {
            _service.RestockMedicine(dto);
            ClinicMessage.Show($"Successfully restocked {qty} {_medicine.Unit} of {_medicine.BrandName}!\n\nNew stock balance: {_medicine.CurrentStock + qty} {_medicine.Unit}", "Restock Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            ClinicMessage.Show($"Failed to restock: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}
