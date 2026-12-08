using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class ClinicSlipForm : Form
{
    private readonly ClinicVisit _visit;
    private readonly ClinicService? _service;
    private readonly string _nurseName;
    private PrintDocument printDoc = null!;

    private CheckBox chkCleared = null!;
    private CheckBox chkRest = null!;
    private CheckBox chkHome = null!;

    public ClinicSlipForm() : this(new ClinicVisit(), null, null)
    {
    }

    public ClinicSlipForm(ClinicVisit visit, ClinicService? service = null, UserAccount? currentUser = null)
    {
        _visit = visit;
        _service = service;

        var activeUser = currentUser ?? ClinicSession.CurrentUser;
        if (activeUser != null && !string.IsNullOrWhiteSpace(activeUser.FullName))
        {
            _nurseName = activeUser.FullName;
        }
        else if (!string.IsNullOrWhiteSpace(visit.AttendingNurse))
        {
            _nurseName = visit.AttendingNurse;
        }
        else
        {
            _nurseName = "Attending School Nurse";
        }

        InitializeComponent();
        ConfigureRuntimeElements();
    }

    private void ConfigureRuntimeElements()
    {
        AppColors.ApplyAppIcon(this);

        BuildSlipCardContent(pnlSlipCard);

        pnlScroll.Resize += (s, e) =>
        {
            pnlSlipCard.Left = Math.Max(20, (pnlScroll.ClientSize.Width - pnlSlipCard.Width) / 2);
        };
        pnlSlipCard.Left = Math.Max(20, (this.ClientSize.Width - pnlSlipCard.Width) / 2);

        printDoc = new PrintDocument();
        printDoc.DocumentName = $"Clinic_Pass_{_visit.VisitCode}";
        printDoc.PrintPage += PrintDoc_PrintPage;
    }

    private void BtnClose_Click(object? sender, EventArgs e)
    {
        this.Close();
    }

    private void PnlTop_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppColors.CardBorder, 1);
        e.Graphics.DrawLine(pen, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1);
    }

    private void PnlFooter_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppColors.CardBorder, 1);
        e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
    }

    private void PnlSlipCard_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Color.FromArgb(15, 23, 42), 2);
        e.Graphics.DrawRectangle(pen, 1, 1, pnlSlipCard.Width - 3, pnlSlipCard.Height - 3);
    }

    private void BuildSlipCardContent(Panel card)
    {
        int y = 20;

        var lblSchool = new Label
        {
            Text = "CITY COLLEGE OF TAGAYTAY CLINIC",
            Font = new Font("Segoe UI", 14.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, y),
            Size = new Size(card.Width, 26),
            UseMnemonic = false
        };
        card.Controls.Add(lblSchool);
        y += 26;

        var lblSub = new Label
        {
            Text = "College Health Services Center • Tagaytay City, Cavite",
            Font = new Font("Segoe UI", 9f, FontStyle.Regular),
            ForeColor = Color.FromArgb(71, 85, 105),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, y),
            Size = new Size(card.Width, 20),
            UseMnemonic = false
        };
        card.Controls.Add(lblSub);
        y += 24;

        var pnlBadge = new Panel
        {
            Size = new Size(340, 28),
            Location = new Point((card.Width - 340) / 2, y),
            BackColor = Color.FromArgb(15, 23, 42)
        };
        var lblBadgeText = new Label
        {
            Text = "OFFICIAL CLINIC PASS / EXCUSE SLIP",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            UseMnemonic = false
        };
        pnlBadge.Controls.Add(lblBadgeText);
        card.Controls.Add(pnlBadge);
        y += 38;

        var pnlDiv = new Panel { Size = new Size(640, 2), Location = new Point(40, y), BackColor = Color.FromArgb(20, 20, 20) };
        card.Controls.Add(pnlDiv);
        y += 10;

        int leftColX = 45;
        int rightColX = 380;
        int rowH = 26;

        string passDateStr = _visit.VisitDate.ToString("dddd, MMMM dd, yyyy");
        string tOutStr = string.IsNullOrWhiteSpace(_visit.TimeOut) ? "Ongoing in Clinic" : _visit.TimeOut;

        AddGridRow(card, leftColX, rightColX, y, "Pass Code:", _visit.VisitCode, "Date:", passDateStr);
        y += rowH;

        AddGridRow(card, leftColX, rightColX, y, "Patient Name:", _visit.PatientName, "ID Number:", _visit.PatientCode);
        y += rowH;

        string gradeDept = $"{_visit.PatientType} - {_visit.GradeAndSection}".Trim(' ', '-');
        AddGridRow(card, leftColX, rightColX, y, "Grade / Dept:", gradeDept, "Time In:", $"{_visit.TimeIn}  |  Time Out: {tOutStr}");
        y += rowH + 6;

        var box1 = new Panel
        {
            Location = new Point(40, y),
            Size = new Size(640, 68),
            BackColor = Color.White
        };
        box1.Paint += (s, e) => {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, box1.Width - 1, box1.Height - 1);
        };
        var lblB1Title = new Label { Text = "CLINICAL ASSESSMENT & CHIEF COMPLAINT", Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(12, 6), AutoSize = true, UseMnemonic = false };
        var lblComplaint = new Label { Text = $"Chief Complaint: {_visit.ChiefComplaint}", Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, Location = new Point(12, 24), Size = new Size(615, 18), UseMnemonic = false };
        string assessText = string.IsNullOrWhiteSpace(_visit.PhysicalAssessment) ? "Patient evaluated by attending nurse." : _visit.PhysicalAssessment;
        var lblAssessment = new Label { Text = $"Assessment / Findings: {assessText}", Font = AppColors.BodyFont, ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(12, 43), Size = new Size(615, 20), UseMnemonic = false };

        box1.Controls.Add(lblB1Title);
        box1.Controls.Add(lblComplaint);
        box1.Controls.Add(lblAssessment);
        card.Controls.Add(box1);
        y += 76;

        var box2 = new Panel
        {
            Location = new Point(40, y),
            Size = new Size(640, 68),
            BackColor = Color.White
        };
        box2.Paint += (s, e) => {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, box2.Width - 1, box2.Height - 1);
        };
        var lblB2Title = new Label { Text = "TREATMENT & NURSING INTERVENTIONS ADMINISTERED", Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(12, 6), AutoSize = true, UseMnemonic = false };
        string treatText = string.IsNullOrWhiteSpace(_visit.TreatmentGiven) ? "Rest and first aid evaluation administered." : _visit.TreatmentGiven;
        var lblTreatment = new Label { Text = $"Action Taken: {treatText}", Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, Location = new Point(12, 24), Size = new Size(615, 18), UseMnemonic = false };
        string medText = string.IsNullOrWhiteSpace(_visit.MedicineName) ? "None (First Aid / Assessment Only)" : $"{_visit.MedicineQuantity}x {_visit.MedicineName}";
        var lblMed = new Label { Text = $"Medication Dispensed: {medText}", Font = AppColors.BodyFont, ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(12, 43), Size = new Size(615, 20), UseMnemonic = false };

        box2.Controls.Add(lblB2Title);
        box2.Controls.Add(lblTreatment);
        box2.Controls.Add(lblMed);
        card.Controls.Add(box2);
        y += 82;

        bool isCleared = _visit.Disposition.Contains("Returned to Class");
        bool isBedRest = _visit.Disposition.Contains("Resting") || _visit.Disposition.Contains("Bed Rest");
        bool isSentHome = _visit.Disposition.Contains("Sent Home") || _visit.Disposition.Contains("Hospital");

        if (!isCleared && !isBedRest && !isSentHome) isCleared = true;

        chkCleared = new CheckBox
        {
            Text = "Cleared to Return to Class",
            Checked = isCleared,
            Location = new Point(45, y),
            Size = new Size(195, 26),
            Font = new Font("Segoe UI", 9.25f, FontStyle.Regular),
            Cursor = Cursors.Hand,
            UseMnemonic = false
        };

        chkRest = new CheckBox
        {
            Text = "Excused for Bed Rest",
            Checked = isBedRest,
            Location = new Point(250, y),
            Size = new Size(175, 26),
            Font = new Font("Segoe UI", 9.25f, FontStyle.Regular),
            Cursor = Cursors.Hand,
            UseMnemonic = false
        };

        chkHome = new CheckBox
        {
            Text = "Sent Home for Medical Attention",
            Checked = isSentHome,
            Location = new Point(435, y),
            Size = new Size(245, 26),
            Font = new Font("Segoe UI", 9.25f, FontStyle.Regular),
            Cursor = Cursors.Hand,
            UseMnemonic = false
        };

        chkCleared.Click += (s, e) => SelectOption("Returned to Class");
        chkRest.Click += (s, e) => SelectOption("Resting in Clinic");
        chkHome.Click += (s, e) => SelectOption("Sent Home");

        card.Controls.Add(chkCleared);
        card.Controls.Add(chkRest);
        card.Controls.Add(chkHome);
        y += 50;

        int sigY = y;
        var lblSig1Name = new Label
        {
            Text = _nurseName,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = AppColors.TextMain,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(40, sigY),
            Size = new Size(270, 20),
            UseMnemonic = false
        };
        var line1 = new Panel { Size = new Size(270, 1), Location = new Point(40, sigY + 22), BackColor = Color.FromArgb(15, 23, 42) };
        var lblSig1Sub = new Label
        {
            Text = "Attending School Nurse Signature",
            Font = new Font("Segoe UI", 8.25f, FontStyle.Regular),
            ForeColor = Color.FromArgb(71, 85, 105),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(40, sigY + 25),
            Size = new Size(270, 18),
            UseMnemonic = false
        };

        card.Controls.Add(lblSig1Name);
        card.Controls.Add(line1);
        card.Controls.Add(lblSig1Sub);

        var lblSig2Name = new Label { Text = " ", Font = new Font("Segoe UI", 10f, FontStyle.Bold), Location = new Point(390, sigY), Size = new Size(270, 20), UseMnemonic = false };
        var line2 = new Panel { Size = new Size(270, 1), Location = new Point(390, sigY + 22), BackColor = Color.FromArgb(15, 23, 42) };
        var lblSig2Sub = new Label
        {
            Text = "Subject Teacher / Adviser Acknowledgment",
            Font = new Font("Segoe UI", 8.25f, FontStyle.Regular),
            ForeColor = Color.FromArgb(71, 85, 105),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(390, sigY + 25),
            Size = new Size(270, 18),
            UseMnemonic = false
        };

        card.Controls.Add(lblSig2Name);
        card.Controls.Add(line2);
        card.Controls.Add(lblSig2Sub);
    }

    private void SelectOption(string option)
    {
        chkCleared.Checked = (option == "Returned to Class");
        chkRest.Checked = (option == "Resting in Clinic" || option == "Bed Rest in Clinic");
        chkHome.Checked = (option == "Sent Home" || option == "Referred to Hospital");

        _visit.Disposition = option;
        if (option == "Resting in Clinic")
        {
            _visit.TimeOut = "";
        }
        else if (string.IsNullOrWhiteSpace(_visit.TimeOut))
        {
            _visit.TimeOut = DateTime.Now.ToString("hh:mm tt");
        }

        if (_service != null && _visit.Id > 0)
        {
            try
            {
                _service.UpdateVisitTimeout(_visit.Id, _visit.TimeOut, option);
            }
            catch { /* non-blocking */ }
        }
    }

    private void AddGridRow(Panel parent, int x1, int x2, int y, string label1, string val1, string label2, string val2)
    {
        var lbl1 = new Label { Text = label1, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, Location = new Point(x1, y), AutoSize = true, UseMnemonic = false };
        var valL1 = new Label { Text = val1, Font = AppColors.BodyFont, ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(x1 + 100, y), Size = new Size(215, 20), UseMnemonic = false };

        var lbl2 = new Label { Text = label2, Font = AppColors.BodyBoldFont, ForeColor = AppColors.TextMain, Location = new Point(x2, y), AutoSize = true, UseMnemonic = false };
        var valL2 = new Label { Text = val2, Font = AppColors.BodyFont, ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(x2 + 80, y), Size = new Size(245, 20), UseMnemonic = false };

        var dotLine = new Panel { Size = new Size(640, 1), Location = new Point(40, y + 22), BackColor = Color.FromArgb(241, 245, 249) };

        parent.Controls.Add(lbl1);
        parent.Controls.Add(valL1);
        parent.Controls.Add(lbl2);
        parent.Controls.Add(valL2);
        parent.Controls.Add(dotLine);
    }

    private void BtnPrint_Click(object? sender, EventArgs e)
    {
        using var dlg = new PrintDialog();
        dlg.Document = printDoc;
        dlg.UseEXDialog = true;

        if (dlg.ShowDialog() == DialogResult.OK)
        {
            try
            {
                printDoc.Print();
            }
            catch (Exception ex)
            {
                ClinicMessage.Show($"Failed to print: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
    {
        var g = e.Graphics;
        if (g == null) return;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int marginX = 50;
        int marginY = 50;
        int docW = e.MarginBounds.Width > 0 ? e.MarginBounds.Width : 700;
        int curY = marginY;

        using var borderPen = new Pen(Color.FromArgb(15, 23, 42), 2);
        g.DrawRectangle(borderPen, marginX, marginY, docW, 680);

        using var titleFont = new Font("Arial", 15f, FontStyle.Bold);
        using var centerFormat = new StringFormat { Alignment = StringAlignment.Center };
        curY += 24;
        g.DrawString("CITY COLLEGE OF TAGAYTAY CLINIC", titleFont, Brushes.Black, new RectangleF(marginX, curY, docW, 26), centerFormat);
        curY += 26;

        using var subFont = new Font("Arial", 9f, FontStyle.Regular);
        g.DrawString("College Health Services Center • Tagaytay City, Cavite", subFont, Brushes.DimGray, new RectangleF(marginX, curY, docW, 18), centerFormat);
        curY += 24;

        int badgeW = 340;
        int badgeH = 26;
        int badgeX = marginX + (docW - badgeW) / 2;
        using var badgeBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
        g.FillRectangle(badgeBrush, badgeX, curY, badgeW, badgeH);
        using var badgeFont = new Font("Arial", 9f, FontStyle.Bold);
        g.DrawString("OFFICIAL CLINIC PASS / EXCUSE SLIP", badgeFont, Brushes.White, new RectangleF(badgeX, curY + 3, badgeW, badgeH), centerFormat);
    }
}
