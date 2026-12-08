using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class UpdateDispositionForm : Form
{
    private readonly ClinicService _service;
    private readonly ClinicVisit _visit;

    public UpdateDispositionForm() : this(null!, new ClinicVisit())
    {
    }

    public UpdateDispositionForm(ClinicService service, ClinicVisit visit)
    {
        _service = service;
        _visit = visit;
        InitializeComponent();
        ConfigureRuntimeElements();
    }

    private void ConfigureRuntimeElements()
    {
        this.Text = $"Update Status - {_visit.VisitCode}";
        lblTitle.Text = $"Update Visit: {_visit.PatientName}";
        lblSub.Text = $"Pass Code: {_visit.VisitCode} • Time In: {_visit.TimeIn}";

        txtTimeOut.Text = DateTime.Now.ToString("hh:mm tt");
        cmbDisposition.SelectedItem = _visit.Disposition;
        if (cmbDisposition.SelectedIndex == -1) cmbDisposition.SelectedIndex = 0;

        if (_visit.Disposition == "Resting in Clinic")
        {
            txtTimeOut.Text = "";
        }

        cmbDisposition.SelectedIndexChanged += (s, e) =>
        {
            string sel = cmbDisposition.SelectedItem?.ToString() ?? "";
            if (sel == "Resting in Clinic")
            {
                txtTimeOut.Text = "";
            }
            else if (string.IsNullOrWhiteSpace(txtTimeOut.Text))
            {
                txtTimeOut.Text = DateTime.Now.ToString("hh:mm tt");
            }
        };

        AppColors.ApplyAppIcon(this);
    }

    private void PnlIcon_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var f = new Font("Segoe UI", 16f, FontStyle.Bold);
        using var b = new SolidBrush(Color.White);
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        e.Graphics.DrawString("⏱️", f, b, new RectangleF(0, 0, pnlIcon.Width, pnlIcon.Height), sf);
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

    private void BtnUpdate_Click(object? sender, EventArgs e)
    {
        string tOut = txtTimeOut.Text.Trim();
        string disp = cmbDisposition.SelectedItem?.ToString() ?? "Returned to Class";

        try
        {
            _service.UpdateVisitTimeout(_visit.Id, tOut, disp);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            ClinicMessage.Show($"Failed to update visit: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        this.Close();
    }
}
