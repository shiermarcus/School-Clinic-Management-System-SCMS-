namespace SCMS_WinForms.Forms;

partial class ReportsForm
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

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlHeader = new System.Windows.Forms.Panel();
        lblTitle = new System.Windows.Forms.Label();
        lblSub = new System.Windows.Forms.Label();
        pnlBody = new System.Windows.Forms.Panel();
        lblSec1 = new System.Windows.Forms.Label();
        pnlCards = new System.Windows.Forms.FlowLayoutPanel();
        lblSec2 = new System.Windows.Forms.Label();
        pnlExports = new System.Windows.Forms.FlowLayoutPanel();
        cardVisits = new System.Windows.Forms.Panel();
        lblVisitsTitle = new System.Windows.Forms.Label();
        lblVisitsDesc = new System.Windows.Forms.Label();
        btnExportVisits = new System.Windows.Forms.Button();
        cardInv = new System.Windows.Forms.Panel();
        lblInvTitle = new System.Windows.Forms.Label();
        lblInvDesc = new System.Windows.Forms.Label();
        btnExportInventory = new System.Windows.Forms.Button();
        pnlHeader.SuspendLayout();
        pnlBody.SuspendLayout();
        pnlExports.SuspendLayout();
        cardVisits.SuspendLayout();
        cardInv.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(28, 24);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(944, 65);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblTitle.Location = new System.Drawing.Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new System.Drawing.Size(418, 31);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Clinic Analytics & Data Export Reports";
        lblTitle.UseMnemonic = false;
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(112, 90, 98);
        lblSub.Location = new System.Drawing.Point(2, 34);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(445, 15);
        lblSub.TabIndex = 1;
        lblSub.Text = "Download official CSV reports and review overall healthcare facility statistics";
        lblSub.UseMnemonic = false;
        // 
        // pnlBody
        // 
        pnlBody.AutoScroll = true;
        pnlBody.BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        pnlBody.Controls.Add(pnlExports);
        pnlBody.Controls.Add(lblSec2);
        pnlBody.Controls.Add(pnlCards);
        pnlBody.Controls.Add(lblSec1);
        pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlBody.Location = new System.Drawing.Point(28, 89);
        pnlBody.Name = "pnlBody";
        pnlBody.Size = new System.Drawing.Size(944, 587);
        pnlBody.TabIndex = 1;
        // 
        // lblSec1
        // 
        lblSec1.AutoSize = true;
        lblSec1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblSec1.ForeColor = System.Drawing.Color.FromArgb(136, 14, 30);
        lblSec1.Location = new System.Drawing.Point(0, 10);
        lblSec1.Name = "lblSec1";
        lblSec1.Size = new System.Drawing.Size(225, 17);
        lblSec1.TabIndex = 0;
        lblSec1.Text = "FACILITY PERFORMANCE SUMMARY";
        lblSec1.UseMnemonic = false;
        // 
        // pnlCards
        // 
        pnlCards.BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        pnlCards.Location = new System.Drawing.Point(0, 38);
        pnlCards.Name = "pnlCards";
        pnlCards.Size = new System.Drawing.Size(940, 115);
        pnlCards.TabIndex = 1;
        // 
        // lblSec2
        // 
        lblSec2.AutoSize = true;
        lblSec2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblSec2.ForeColor = System.Drawing.Color.FromArgb(136, 14, 30);
        lblSec2.Location = new System.Drawing.Point(0, 175);
        lblSec2.Name = "lblSec2";
        lblSec2.Size = new System.Drawing.Size(325, 17);
        lblSec2.TabIndex = 2;
        lblSec2.Text = "OFFICIAL DATA EXPORT (EXCEL / CSV FORMAT)";
        lblSec2.UseMnemonic = false;
        // 
        // pnlExports
        // 
        pnlExports.BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        pnlExports.Controls.Add(cardVisits);
        pnlExports.Controls.Add(cardInv);
        pnlExports.Location = new System.Drawing.Point(0, 205);
        pnlExports.Name = "pnlExports";
        pnlExports.Size = new System.Drawing.Size(940, 260);
        pnlExports.TabIndex = 3;
        // 
        // cardVisits
        // 
        cardVisits.BackColor = System.Drawing.Color.White;
        cardVisits.Controls.Add(btnExportVisits);
        cardVisits.Controls.Add(lblVisitsDesc);
        cardVisits.Controls.Add(lblVisitsTitle);
        cardVisits.Location = new System.Drawing.Point(0, 0);
        cardVisits.Margin = new System.Windows.Forms.Padding(0, 0, 20, 20);
        cardVisits.Name = "cardVisits";
        cardVisits.Padding = new System.Windows.Forms.Padding(24);
        cardVisits.Size = new System.Drawing.Size(450, 220);
        cardVisits.TabIndex = 0;
        cardVisits.Paint += CardVisits_Paint;
        // 
        // lblVisitsTitle
        // 
        lblVisitsTitle.AutoSize = true;
        lblVisitsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
        lblVisitsTitle.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblVisitsTitle.Location = new System.Drawing.Point(20, 20);
        lblVisitsTitle.Name = "lblVisitsTitle";
        lblVisitsTitle.Size = new System.Drawing.Size(262, 21);
        lblVisitsTitle.TabIndex = 0;
        lblVisitsTitle.Text = "📋  Clinic Consultations Log Export";
        lblVisitsTitle.UseMnemonic = false;
        // 
        // lblVisitsDesc
        // 
        lblVisitsDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblVisitsDesc.ForeColor = System.Drawing.Color.FromArgb(112, 90, 98);
        lblVisitsDesc.Location = new System.Drawing.Point(20, 52);
        lblVisitsDesc.Name = "lblVisitsDesc";
        lblVisitsDesc.Size = new System.Drawing.Size(410, 60);
        lblVisitsDesc.TabIndex = 1;
        lblVisitsDesc.Text = "Generates complete log of all patient visits including vitals, chief complaints, dispensed medications, outcomes, and attending nurse signatures.";
        lblVisitsDesc.UseMnemonic = false;
        // 
        // btnExportVisits
        // 
        btnExportVisits.BackColor = System.Drawing.Color.FromArgb(136, 14, 30);
        btnExportVisits.Cursor = System.Windows.Forms.Cursors.Hand;
        btnExportVisits.FlatAppearance.BorderSize = 0;
        btnExportVisits.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnExportVisits.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnExportVisits.ForeColor = System.Drawing.Color.White;
        btnExportVisits.Location = new System.Drawing.Point(20, 140);
        btnExportVisits.Name = "btnExportVisits";
        btnExportVisits.Size = new System.Drawing.Size(260, 40);
        btnExportVisits.TabIndex = 2;
        btnExportVisits.Text = "⬇️ Download Consultations CSV";
        btnExportVisits.UseMnemonic = false;
        btnExportVisits.UseVisualStyleBackColor = false;
        btnExportVisits.Click += BtnExportVisits_Click;
        // 
        // cardInv
        // 
        cardInv.BackColor = System.Drawing.Color.White;
        cardInv.Controls.Add(btnExportInventory);
        cardInv.Controls.Add(lblInvDesc);
        cardInv.Controls.Add(lblInvTitle);
        cardInv.Location = new System.Drawing.Point(470, 0);
        cardInv.Margin = new System.Windows.Forms.Padding(0, 0, 20, 20);
        cardInv.Name = "cardInv";
        cardInv.Padding = new System.Windows.Forms.Padding(24);
        cardInv.Size = new System.Drawing.Size(450, 220);
        cardInv.TabIndex = 1;
        cardInv.Paint += CardInv_Paint;
        // 
        // lblInvTitle
        // 
        lblInvTitle.AutoSize = true;
        lblInvTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
        lblInvTitle.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblInvTitle.Location = new System.Drawing.Point(20, 20);
        lblInvTitle.Name = "lblInvTitle";
        lblInvTitle.Size = new System.Drawing.Size(306, 21);
        lblInvTitle.TabIndex = 0;
        lblInvTitle.Text = "💊  Pharmacy & Supplies Inventory Export";
        lblInvTitle.UseMnemonic = false;
        // 
        // lblInvDesc
        // 
        lblInvDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblInvDesc.ForeColor = System.Drawing.Color.FromArgb(112, 90, 98);
        lblInvDesc.Location = new System.Drawing.Point(20, 52);
        lblInvDesc.Name = "lblInvDesc";
        lblInvDesc.Size = new System.Drawing.Size(410, 60);
        lblInvDesc.TabIndex = 1;
        lblInvDesc.Text = "Generates current stock balances, reorder alert levels, lot/batch numbers, expiration dates, suppliers, and shelf locations for audit and compliance.";
        lblInvDesc.UseMnemonic = false;
        // 
        // btnExportInventory
        // 
        btnExportInventory.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
        btnExportInventory.Cursor = System.Windows.Forms.Cursors.Hand;
        btnExportInventory.FlatAppearance.BorderSize = 0;
        btnExportInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnExportInventory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnExportInventory.ForeColor = System.Drawing.Color.White;
        btnExportInventory.Location = new System.Drawing.Point(20, 140);
        btnExportInventory.Name = "btnExportInventory";
        btnExportInventory.Size = new System.Drawing.Size(260, 40);
        btnExportInventory.TabIndex = 2;
        btnExportInventory.Text = "⬇️ Download Inventory CSV";
        btnExportInventory.UseMnemonic = false;
        btnExportInventory.UseVisualStyleBackColor = false;
        btnExportInventory.Click += BtnExportInventory_Click;
        // 
        // ReportsForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        Controls.Add(pnlBody);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        Name = "ReportsForm";
        Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
        Size = new System.Drawing.Size(1000, 700);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlBody.ResumeLayout(false);
        pnlBody.PerformLayout();
        pnlExports.ResumeLayout(false);
        cardVisits.ResumeLayout(false);
        cardVisits.PerformLayout();
        cardInv.ResumeLayout(false);
        cardInv.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Panel pnlBody;
    private System.Windows.Forms.Label lblSec1;
    private System.Windows.Forms.FlowLayoutPanel pnlCards;
    private System.Windows.Forms.Label lblSec2;
    private System.Windows.Forms.FlowLayoutPanel pnlExports;
    private System.Windows.Forms.Panel cardVisits;
    private System.Windows.Forms.Label lblVisitsTitle;
    private System.Windows.Forms.Label lblVisitsDesc;
    private System.Windows.Forms.Button btnExportVisits;
    private System.Windows.Forms.Panel cardInv;
    private System.Windows.Forms.Label lblInvTitle;
    private System.Windows.Forms.Label lblInvDesc;
    private System.Windows.Forms.Button btnExportInventory;
}
