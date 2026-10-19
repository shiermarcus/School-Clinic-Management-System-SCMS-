namespace SCMS_WinForms.Forms;

partial class ClinicSlipForm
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
        pnlTop = new System.Windows.Forms.Panel();
        lblHeaderTitle = new System.Windows.Forms.Label();
        btnTopPrint = new System.Windows.Forms.Button();
        pnlFooter = new System.Windows.Forms.Panel();
        btnClose = new System.Windows.Forms.Button();
        btnPrintBottom = new System.Windows.Forms.Button();
        pnlScroll = new System.Windows.Forms.Panel();
        pnlSlipCard = new System.Windows.Forms.Panel();
        pnlTop.SuspendLayout();
        pnlFooter.SuspendLayout();
        pnlScroll.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTop
        // 
        pnlTop.BackColor = System.Drawing.Color.White;
        pnlTop.Controls.Add(lblHeaderTitle);
        pnlTop.Controls.Add(btnTopPrint);
        pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        pnlTop.Location = new System.Drawing.Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
        pnlTop.Size = new System.Drawing.Size(804, 60);
        pnlTop.TabIndex = 0;
        pnlTop.Paint += PnlTop_Paint;
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblHeaderTitle.Location = new System.Drawing.Point(20, 16);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new System.Drawing.Size(345, 25);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "Official Clinic Visit Slip & Excuse Pass";
        lblHeaderTitle.UseMnemonic = false;
        // 
        // btnTopPrint
        // 
        btnTopPrint.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnTopPrint.BackColor = System.Drawing.Color.FromArgb(136, 14, 30);
        btnTopPrint.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTopPrint.FlatAppearance.BorderSize = 0;
        btnTopPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTopPrint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnTopPrint.ForeColor = System.Drawing.Color.White;
        btnTopPrint.Location = new System.Drawing.Point(644, 12);
        btnTopPrint.Name = "btnTopPrint";
        btnTopPrint.Size = new System.Drawing.Size(135, 36);
        btnTopPrint.TabIndex = 1;
        btnTopPrint.Text = "🖨️  Print Slip";
        btnTopPrint.UseMnemonic = false;
        btnTopPrint.UseVisualStyleBackColor = false;
        btnTopPrint.Click += BtnPrint_Click;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = System.Drawing.Color.White;
        pnlFooter.Controls.Add(btnClose);
        pnlFooter.Controls.Add(btnPrintBottom);
        pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlFooter.Location = new System.Drawing.Point(0, 646);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
        pnlFooter.Size = new System.Drawing.Size(804, 65);
        pnlFooter.TabIndex = 1;
        pnlFooter.Paint += PnlFooter_Paint;
        // 
        // btnClose
        // 
        btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnClose.BackColor = System.Drawing.Color.White;
        btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
        btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 225, 228);
        btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnClose.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        btnClose.Location = new System.Drawing.Point(479, 13);
        btnClose.Name = "btnClose";
        btnClose.Size = new System.Drawing.Size(100, 38);
        btnClose.TabIndex = 0;
        btnClose.Text = "Close";
        btnClose.UseMnemonic = false;
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += BtnClose_Click;
        // 
        // btnPrintBottom
        // 
        btnPrintBottom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnPrintBottom.BackColor = System.Drawing.Color.FromArgb(136, 14, 30);
        btnPrintBottom.Cursor = System.Windows.Forms.Cursors.Hand;
        btnPrintBottom.FlatAppearance.BorderSize = 0;
        btnPrintBottom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnPrintBottom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnPrintBottom.ForeColor = System.Drawing.Color.White;
        btnPrintBottom.Location = new System.Drawing.Point(589, 13);
        btnPrintBottom.Name = "btnPrintBottom";
        btnPrintBottom.Size = new System.Drawing.Size(195, 38);
        btnPrintBottom.TabIndex = 1;
        btnPrintBottom.Text = "🖨️  Print Official Slip";
        btnPrintBottom.UseMnemonic = false;
        btnPrintBottom.UseVisualStyleBackColor = false;
        btnPrintBottom.Click += BtnPrint_Click;
        // 
        // pnlScroll
        // 
        pnlScroll.AutoScroll = true;
        pnlScroll.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        pnlScroll.Controls.Add(pnlSlipCard);
        pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlScroll.Location = new System.Drawing.Point(0, 60);
        pnlScroll.Name = "pnlScroll";
        pnlScroll.Padding = new System.Windows.Forms.Padding(20);
        pnlScroll.Size = new System.Drawing.Size(804, 586);
        pnlScroll.TabIndex = 2;
        // 
        // pnlSlipCard
        // 
        pnlSlipCard.BackColor = System.Drawing.Color.White;
        pnlSlipCard.Location = new System.Drawing.Point(40, 20);
        pnlSlipCard.Name = "pnlSlipCard";
        pnlSlipCard.Size = new System.Drawing.Size(720, 550);
        pnlSlipCard.TabIndex = 0;
        pnlSlipCard.Paint += PnlSlipCard_Paint;
        // 
        // ClinicSlipForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        ClientSize = new System.Drawing.Size(804, 711);
        Controls.Add(pnlScroll);
        Controls.Add(pnlFooter);
        Controls.Add(pnlTop);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ClinicSlipForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Official Clinic Visit Slip & Excuse Pass";
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlScroll.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlTop;
    private System.Windows.Forms.Label lblHeaderTitle;
    private System.Windows.Forms.Button btnTopPrint;
    private System.Windows.Forms.Panel pnlFooter;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Button btnPrintBottom;
    private System.Windows.Forms.Panel pnlScroll;
    private System.Windows.Forms.Panel pnlSlipCard;
}
