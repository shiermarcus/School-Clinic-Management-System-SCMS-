using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class RestockForm : Form
{
    private readonly ClinicService _service;
    private readonly Medicine _medicine;

    private NumericUpDown numQuantity = null!;
    private TextBox txtBatchNumber = null!;
    private DateTimePicker dtpExpiry = null!;
    private TextBox txtNotes = null!;
    private TextBox txtPerformedBy = null!;
    private Button btnRestock = null!;
    private Button btnCancel = null!;

    public RestockForm(ClinicService service, Medicine medicine)
    {
        _service = service;
        _medicine = medicine;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = $"Restock Medicine - {_medicine.BrandName}";
        this.Size = new Size(540, 530);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = AppColors.BgMain;
        this.Font = AppColors.BodyFont;
        AppColors.ApplyAppIcon(this);

        // 1. TOP HEADER
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 70,
            BackColor = AppColors.SidebarBg,
            Padding = new Padding(20, 12, 20, 12)
        };

        var pnlIcon = new Panel
        {
            Size = new Size(42, 42),
            Location = new Point(18, 14),
            BackColor = AppColors.Success
        };
        pnlIcon.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var f = new Font("Segoe UI", 16f, FontStyle.Bold);
            using var b = new SolidBrush(Color.White);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString("📦", f, b, new RectangleF(0, 0, pnlIcon.Width, pnlIcon.Height), sf);
        };

        var lblTitle = new Label
        {
            Text = $"Restock: {_medicine.BrandName}",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(68, 14),
            AutoSize = true,
            UseMnemonic = false
        };

        var lblSub = new Label
        {
            Text = $"{_medicine.GenericName} ({_medicine.Dosage}) • Current Stock: {_medicine.CurrentStock} {_medicine.Unit}",
            Font = AppColors.SmallFont,
            ForeColor = AppColors.SidebarTextMuted,
            Location = new Point(70, 38),
            AutoSize = true,
            UseMnemonic = false
        };

        pnlHeader.Controls.Add(pnlIcon);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);

        // 2. BOTTOM FOOTER
        var pnlFooter = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 65,
            BackColor = Color.White,
            Padding = new Padding(20, 12, 20, 12)
        };
        pnlFooter.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
        };

        btnRestock = new Button
        {
            Text = "📦 Confirm Restock",
            Size = new Size(160, 38),
            Location = new Point(pnlFooter.Width - 280, 13),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            UseMnemonic = false
        };
        AppColors.StyleSuccessButton(btnRestock);
        btnRestock.Click += BtnRestock_Click;

        btnCancel = new Button
        {
            Text = "Cancel",
            Size = new Size(100, 38),
            Location = new Point(pnlFooter.Width - 110, 13),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            UseMnemonic = false
        };
        AppColors.StyleSecondaryButton(btnCancel);
        btnCancel.Click += (s, e) => this.Close();

        pnlFooter.Controls.Add(btnRestock);
        pnlFooter.Controls.Add(btnCancel);

        // 3. BODY PANEL (CARD)
        var pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = AppColors.BgMain,
            Padding = new Padding(20, 15, 20, 15)
        };

        var card = new Panel
        {
            Size = new Size(480, 315),
            Location = new Point(20, 15),
            BackColor = Color.White,
            Padding = new Padding(15)
        };
        card.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        int y = 15;
        card.Controls.Add(new Label { Text = $"Quantity to Add ({_medicine.Unit}) *", Location = new Point(15, y), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        y += 22;
        numQuantity = new NumericUpDown { Location = new Point(15, y), Size = new Size(450, 28), Minimum = 1, Maximum = 100000, Value = 50, Font = new Font("Segoe UI", 9.5f) };
        card.Controls.Add(numQuantity);
        y += 36;

        card.Controls.Add(new Label { Text = "New Batch / Lot Number (Optional)", Location = new Point(15, y), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        y += 22;
        txtBatchNumber = new TextBox { Location = new Point(15, y), Size = new Size(450, 28), Text = _medicine.BatchNumber, Font = new Font("Segoe UI", 9.5f) };
        card.Controls.Add(txtBatchNumber);
        y += 36;

        card.Controls.Add(new Label { Text = "New Expiration Date", Location = new Point(15, y), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        y += 22;
        dtpExpiry = new DateTimePicker { Location = new Point(15, y), Size = new Size(450, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddYears(1), Font = new Font("Segoe UI", 9.5f) };
        if (DateTime.TryParse(_medicine.ExpiryDate, out var exp))
            dtpExpiry.Value = exp;
        card.Controls.Add(dtpExpiry);
        y += 36;

        card.Controls.Add(new Label { Text = "Notes / Delivery Receipt / Supplier Invoice", Location = new Point(15, y), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        y += 22;
        txtNotes = new TextBox { Location = new Point(15, y), Size = new Size(450, 28), Text = "Monthly Clinic Delivery", Font = new Font("Segoe UI", 9.5f) };
        card.Controls.Add(txtNotes);
        y += 36;

        card.Controls.Add(new Label { Text = "Received & Authorized By", Location = new Point(15, y), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        y += 22;
        txtPerformedBy = new TextBox { Location = new Point(15, y), Size = new Size(450, 28), Text = "Nurse Joyce Alcantara, RN", Font = new Font("Segoe UI", 9.5f) };
        card.Controls.Add(txtPerformedBy);

        pnlBody.Controls.Add(card);

        // CRITICAL DOCKING SEQUENCE
        this.Controls.Add(pnlBody);
        this.Controls.Add(pnlFooter);
        this.Controls.Add(pnlHeader);

        pnlHeader.SendToBack();
        pnlFooter.SendToBack();
        pnlBody.BringToFront();
    }

    private void BtnRestock_Click(object? sender, EventArgs e)
    {
        int qty = (int)numQuantity.Value;
        if (qty <= 0)
        {
            MessageBox.Show("Please enter a valid restock quantity greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            MessageBox.Show($"Successfully restocked {qty} {_medicine.Unit} of {_medicine.BrandName}!\n\nNew stock balance: {_medicine.CurrentStock + qty} {_medicine.Unit}", "Restock Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to restock: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
