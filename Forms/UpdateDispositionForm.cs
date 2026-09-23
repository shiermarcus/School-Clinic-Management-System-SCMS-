using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class UpdateDispositionForm : Form
{
    private readonly ClinicService _service;
    private readonly ClinicVisit _visit;
    private TextBox txtTimeOut = null!;
    private ComboBox cmbDisposition = null!;
    private Button btnUpdate = null!;
    private Button btnCancel = null!;

    public UpdateDispositionForm(ClinicService service, ClinicVisit visit)
    {
        _service = service;
        _visit = visit;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = $"Update Status - {_visit.VisitCode}";
        this.Size = new Size(520, 390);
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
            BackColor = AppColors.Primary
        };
        pnlIcon.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var f = new Font("Segoe UI", 16f, FontStyle.Bold);
            using var b = new SolidBrush(Color.White);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString("⏱️", f, b, new RectangleF(0, 0, pnlIcon.Width, pnlIcon.Height), sf);
        };

        var lblTitle = new Label
        {
            Text = $"Update Visit: {_visit.PatientName}",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(68, 14),
            AutoSize = true,
            UseMnemonic = false
        };

        var lblSub = new Label
        {
            Text = $"Pass Code: {_visit.VisitCode} • Time In: {_visit.TimeIn}",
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

        btnUpdate = new Button
        {
            Text = "⏱️ Update Consultation",
            Size = new Size(180, 38),
            Location = new Point(pnlFooter.Width - 300, 13),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            UseMnemonic = false
        };
        AppColors.StylePrimaryButton(btnUpdate);
        btnUpdate.Click += BtnUpdate_Click;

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

        pnlFooter.Controls.Add(btnUpdate);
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
            Size = new Size(460, 190),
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
        card.Controls.Add(new Label { Text = "Time Out / Discharge Time", Location = new Point(15, y), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        y += 22;
        txtTimeOut = new TextBox { Location = new Point(15, y), Size = new Size(430, 28), Text = DateTime.Now.ToString("hh:mm tt"), Font = new Font("Segoe UI", 9.5f) };
        card.Controls.Add(txtTimeOut);
        y += 36;

        card.Controls.Add(new Label { Text = "Updated Outcome / Disposition", Location = new Point(15, y), AutoSize = true, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, UseMnemonic = false });
        y += 22;
        cmbDisposition = new ComboBox { Location = new Point(15, y), Size = new Size(430, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
        cmbDisposition.Items.AddRange(new object[] { "Returned to Class", "Sent Home", "Referred to Hospital", "Resting in Clinic", "Observation" });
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

        card.Controls.Add(cmbDisposition);

        pnlBody.Controls.Add(card);

        // CRITICAL DOCKING SEQUENCE
        this.Controls.Add(pnlBody);
        this.Controls.Add(pnlFooter);
        this.Controls.Add(pnlHeader);

        pnlHeader.SendToBack();
        pnlFooter.SendToBack();
        pnlBody.BringToFront();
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
            MessageBox.Show($"Failed to update visit: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
