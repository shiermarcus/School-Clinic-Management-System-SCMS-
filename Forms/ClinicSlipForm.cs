using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class ClinicSlipForm : Form
{
    private readonly ClinicVisit _visit;
    private readonly ClinicService? _service;
    private readonly string _nurseName;
    private PrintDocument printDoc = null!;

    private Panel pnlSlipCard = null!;
    private CheckBox chkCleared = null!;
    private CheckBox chkRest = null!;
    private CheckBox chkHome = null!;

    public ClinicSlipForm(ClinicVisit visit, ClinicService? service = null, UserAccount? currentUser = null)
    {
        _visit = visit;
        _service = service;

        // Use the currently logged-in user's name across the application session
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
    }

    private void InitializeComponent()
    {
        this.Text = "Official Clinic Visit Slip & Excuse Pass";
        this.Size = new Size(820, 750);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = Color.FromArgb(241, 245, 249);
        this.Font = AppColors.BodyFont;
        AppColors.ApplyAppIcon(this);

        // 1. TOP MODAL HEADER
        var pnlTop = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            BackColor = Color.White,
            Padding = new Padding(24, 12, 24, 12)
        };
        pnlTop.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawLine(pen, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1);
        };

        var lblHeaderTitle = new Label
        {
            Text = "Official Clinic Visit Slip & Excuse Pass",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = AppColors.TextMain,
            Location = new Point(20, 16),
            AutoSize = true,
            UseMnemonic = false
        };

        var btnTopPrint = new Button
        {
            Text = "🖨️  Print Slip",
            Size = new Size(135, 36),
            Location = new Point(pnlTop.Width - 160, 12),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            UseMnemonic = false
        };
        AppColors.StylePrimaryButton(btnTopPrint);
        btnTopPrint.Click += (s, e) => PrintSlip();


        pnlTop.Controls.Add(lblHeaderTitle);
        pnlTop.Controls.Add(btnTopPrint);

        // 2. BOTTOM FOOTER BAR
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

        var btnClose = new Button
        {
            Text = "Close",
            Size = new Size(100, 38),
            Location = new Point(pnlFooter.Width - 325, 13),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            UseMnemonic = false
        };
        AppColors.StyleSecondaryButton(btnClose);
        btnClose.Click += (s, e) => this.Close();

        var btnPrintBottom = new Button
        {
            Text = "🖨️  Print Official Slip",
            Size = new Size(195, 38),
            Location = new Point(pnlFooter.Width - 215, 13),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            UseMnemonic = false
        };
        AppColors.StylePrimaryButton(btnPrintBottom);
        btnPrintBottom.Click += (s, e) => PrintSlip();

        pnlFooter.Controls.Add(btnClose);
        pnlFooter.Controls.Add(btnPrintBottom);

        // 3. MAIN SCROLLABLE CONTAINER
        var pnlScroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.FromArgb(241, 245, 249),
            Padding = new Padding(20)
        };

        // 4. SLIP DOCUMENT CARD
        int cardW = 720;
        int cardH = 550;

        pnlSlipCard = new Panel
        {
            Size = new Size(cardW, cardH),
            Location = new Point(40, 20),
            BackColor = Color.White
        };
        pnlSlipCard.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(15, 23, 42), 2);
            e.Graphics.DrawRectangle(pen, 1, 1, pnlSlipCard.Width - 3, pnlSlipCard.Height - 3);
        };

        BuildSlipCardContent(pnlSlipCard);
        pnlScroll.Controls.Add(pnlSlipCard);

        // Auto-center card horizontally on resize
        pnlScroll.Resize += (s, e) =>
        {
            pnlSlipCard.Left = Math.Max(20, (pnlScroll.ClientSize.Width - pnlSlipCard.Width) / 2);
        };
        pnlSlipCard.Left = Math.Max(20, (820 - cardW) / 2);

        // CRITICAL DOCKING SEQUENCE
        this.Controls.Add(pnlScroll);
        this.Controls.Add(pnlFooter);
        this.Controls.Add(pnlTop);

        pnlTop.SendToBack();
        pnlFooter.SendToBack();
        pnlScroll.BringToFront();

        // Print Document initialization
        printDoc = new PrintDocument();
        printDoc.DocumentName = $"Clinic_Pass_{_visit.VisitCode}";
        printDoc.PrintPage += PrintDoc_PrintPage;
    }

    private void BuildSlipCardContent(Panel card)
    {
        int y = 20;

        // Institution Title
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

        // Dark Badge Banner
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

        // Divider
        var pnlDiv = new Panel { Size = new Size(640, 2), Location = new Point(40, y), BackColor = Color.FromArgb(20, 20, 20) };
        card.Controls.Add(pnlDiv);
        y += 10;

        // 2-Column Info Grid
        int leftColX = 45;
        int rightColX = 380;
        int rowH = 26;

        string passDateStr = _visit.VisitDate.ToString("dddd, MMMM dd, yyyy");
        string tOutStr = string.IsNullOrWhiteSpace(_visit.TimeOut) ? "Ongoing in Clinic" : _visit.TimeOut;

        // Row 1: Pass Code & Date
        AddGridRow(card, leftColX, rightColX, y, "Pass Code:", _visit.VisitCode, "Date:", passDateStr);
        y += rowH;

        // Row 2: Patient Name & ID Number
        AddGridRow(card, leftColX, rightColX, y, "Patient Name:", _visit.PatientName, "ID Number:", _visit.PatientCode);
        y += rowH;

        // Row 3: Grade / Dept & Time In / Out
        string gradeDept = $"{_visit.PatientType} - {_visit.GradeAndSection}".Trim(' ', '-');
        AddGridRow(card, leftColX, rightColX, y, "Grade / Dept:", gradeDept, "Time In:", $"{_visit.TimeIn}  |  Time Out: {tOutStr}");
        y += rowH + 6;

        // BOX 1: Clinical Assessment & Chief Complaint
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

        // BOX 2: Treatment & Nursing Interventions Administered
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

        // DISPOSITION CHECKBOXES (INTERACTIVE & SELECTABLE)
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

        // SIGNATURES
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

    private void PrintSlip()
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
                MessageBox.Show($"Failed to print: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        // Border card
        using var borderPen = new Pen(Color.FromArgb(15, 23, 42), 2);
        g.DrawRectangle(borderPen, marginX, marginY, docW, 680);

        // School Title
        using var titleFont = new Font("Arial", 15f, FontStyle.Bold);
        using var centerFormat = new StringFormat { Alignment = StringAlignment.Center };
        curY += 24;
        g.DrawString("CITY COLLEGE OF TAGAYTAY CLINIC", titleFont, Brushes.Black, new RectangleF(marginX, curY, docW, 26), centerFormat);
        curY += 26;

        using var subFont = new Font("Arial", 9f, FontStyle.Regular);
        g.DrawString("College Health Services Center • Tagaytay City, Cavite", subFont, Brushes.DimGray, new RectangleF(marginX, curY, docW, 18), centerFormat);
        curY += 24;

        // Dark Badge
        int badgeW = 340;
        int badgeH = 26;
        int badgeX = marginX + (docW - badgeW) / 2;
        using var badgeBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
        g.FillRectangle(badgeBrush, badgeX, curY, badgeW, badgeH);
        using var badgeFont = new Font("Arial", 9f, FontStyle.Bold);
        g.DrawString("OFFICIAL CLINIC PASS / EXCUSE SLIP", badgeFont, Brushes.White, new RectangleF(badgeX, curY + 3, badgeW, badgeH), centerFormat);
        curY += 38;

        // Divider
        using var linePen = new Pen(Color.Black, 1.5f);
        g.DrawLine(linePen, marginX + 30, curY, marginX + docW - 30, curY);
        curY += 14;

        // Info Grid
        using var boldFont = new Font("Arial", 9.5f, FontStyle.Bold);
        using var regularFont = new Font("Arial", 9.5f, FontStyle.Regular);

        int col1X = marginX + 35;
        int col2X = marginX + (docW / 2) + 15;
        int rowH = 28;

        g.DrawString("Pass Code:", boldFont, Brushes.Black, col1X, curY);
        g.DrawString(_visit.VisitCode, regularFont, Brushes.Black, col1X + 90, curY);
        g.DrawString("Date:", boldFont, Brushes.Black, col2X, curY);
        g.DrawString(_visit.VisitDate.ToString("dddd, MMMM dd, yyyy"), regularFont, Brushes.Black, col2X + 80, curY);
        curY += rowH;

        g.DrawString("Patient Name:", boldFont, Brushes.Black, col1X, curY);
        g.DrawString(_visit.PatientName, regularFont, Brushes.Black, col1X + 95, curY);
        g.DrawString("ID Number:", boldFont, Brushes.Black, col2X, curY);
        g.DrawString(_visit.PatientCode, regularFont, Brushes.Black, col2X + 80, curY);
        curY += rowH;

        string gradeDept = $"{_visit.PatientType} - {_visit.GradeAndSection}".Trim(' ', '-');
        string tOutStr = string.IsNullOrWhiteSpace(_visit.TimeOut) ? "In Clinic" : _visit.TimeOut;
        g.DrawString("Grade / Dept:", boldFont, Brushes.Black, col1X, curY);
        g.DrawString(gradeDept, regularFont, Brushes.Black, col1X + 90, curY);
        g.DrawString("Time In:", boldFont, Brushes.Black, col2X, curY);
        g.DrawString($"{_visit.TimeIn}  |  Time Out: {tOutStr}", regularFont, Brushes.Black, col2X + 70, curY);
        curY += rowH + 8;

        // Box 1
        int boxW = docW - 60;
        using var boxPen = new Pen(Color.FromArgb(200, 200, 200), 1);
        g.DrawRectangle(boxPen, marginX + 30, curY, boxW, 72);
        using var boxTitleFont = new Font("Arial", 8f, FontStyle.Bold);
        g.DrawString("CLINICAL ASSESSMENT & CHIEF COMPLAINT", boxTitleFont, Brushes.Gray, marginX + 42, curY + 6);
        g.DrawString($"Chief Complaint: {_visit.ChiefComplaint}", boldFont, Brushes.Black, marginX + 42, curY + 24);
        string assess = string.IsNullOrWhiteSpace(_visit.PhysicalAssessment) ? "Patient evaluated by attending nurse." : _visit.PhysicalAssessment;
        g.DrawString($"Assessment / Findings: {assess}", regularFont, Brushes.DarkSlateGray, marginX + 42, curY + 44);
        curY += 84;

        // Box 2
        g.DrawRectangle(boxPen, marginX + 30, curY, boxW, 72);
        g.DrawString("TREATMENT & NURSING INTERVENTIONS ADMINISTERED", boxTitleFont, Brushes.Gray, marginX + 42, curY + 6);
        string treat = string.IsNullOrWhiteSpace(_visit.TreatmentGiven) ? "Rest and first aid evaluation administered." : _visit.TreatmentGiven;
        g.DrawString($"Action Taken: {treat}", boldFont, Brushes.Black, marginX + 42, curY + 24);
        string med = string.IsNullOrWhiteSpace(_visit.MedicineName) ? "None (First Aid / Assessment Only)" : $"{_visit.MedicineQuantity}x {_visit.MedicineName}";
        g.DrawString($"Medication Dispensed: {med}", regularFont, Brushes.DarkSlateGray, marginX + 42, curY + 44);
        curY += 90;

        // Checkboxes based on user's active choice
        DrawPrintCheckbox(g, marginX + 35, curY, chkCleared.Checked, "Cleared to Return to Class", regularFont);
        DrawPrintCheckbox(g, marginX + 240, curY, chkRest.Checked, "Excused for Bed Rest", regularFont);
        DrawPrintCheckbox(g, marginX + 430, curY, chkHome.Checked, "Sent Home for Medical Attention", regularFont);
        curY += 60;

        // Signatures
        int sigCol1 = marginX + 40;
        int sigCol2 = marginX + docW - 300;
        int sigW = 260;

        string nurse = _nurseName;
        g.DrawString(nurse, boldFont, Brushes.Black, new RectangleF(sigCol1, curY, sigW, 20), centerFormat);
        g.DrawLine(linePen, sigCol1, curY + 22, sigCol1 + sigW, curY + 22);
        g.DrawString("Attending School Nurse Signature", subFont, Brushes.Gray, new RectangleF(sigCol1, curY + 25, sigW, 20), centerFormat);

        g.DrawLine(linePen, sigCol2, curY + 22, sigCol2 + sigW, curY + 22);
        g.DrawString("Subject Teacher / Adviser Acknowledgment", subFont, Brushes.Gray, new RectangleF(sigCol2, curY + 25, sigW, 20), centerFormat);

        e.HasMorePages = false;
    }

    private void DrawPrintCheckbox(Graphics g, int x, int y, bool isChecked, string label, Font font)
    {
        using var boxPen = new Pen(Color.Black, 1.5f);
        g.DrawRectangle(boxPen, x, y + 2, 14, 14);
        if (isChecked)
        {
            using var checkBrush = new SolidBrush(Color.Black);
            g.FillRectangle(checkBrush, x + 3, y + 5, 8, 8);
        }
        g.DrawString(label, font, Brushes.Black, x + 20, y);
    }
}

