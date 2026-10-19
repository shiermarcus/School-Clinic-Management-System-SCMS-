namespace SCMS_WinForms.Forms;

partial class UpdateDispositionForm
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
        pnlHeader = new System.Windows.Forms.Panel();
        pnlIcon = new System.Windows.Forms.Panel();
        lblTitle = new System.Windows.Forms.Label();
        lblSub = new System.Windows.Forms.Label();
        pnlFooter = new System.Windows.Forms.Panel();
        btnUpdate = new System.Windows.Forms.Button();
        btnCancel = new System.Windows.Forms.Button();
        pnlBody = new System.Windows.Forms.Panel();
        card = new System.Windows.Forms.Panel();
        lblTimeOut = new System.Windows.Forms.Label();
        txtTimeOut = new System.Windows.Forms.TextBox();
        lblDisp = new System.Windows.Forms.Label();
        cmbDisposition = new System.Windows.Forms.ComboBox();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        pnlBody.SuspendLayout();
        card.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(36, 12, 18);
        pnlHeader.Controls.Add(pnlIcon);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
        pnlHeader.Size = new System.Drawing.Size(504, 70);
        pnlHeader.TabIndex = 0;
        // 
        // pnlIcon
        // 
        pnlIcon.BackColor = System.Drawing.Color.FromArgb(136, 14, 30);
        pnlIcon.Location = new System.Drawing.Point(18, 14);
        pnlIcon.Name = "pnlIcon";
        pnlIcon.Size = new System.Drawing.Size(42, 42);
        pnlIcon.TabIndex = 0;
        pnlIcon.Paint += PnlIcon_Paint;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.White;
        lblTitle.Location = new System.Drawing.Point(68, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new System.Drawing.Size(120, 25);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Update Visit";
        lblTitle.UseMnemonic = false;
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(200, 170, 178);
        lblSub.Location = new System.Drawing.Point(70, 38);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(125, 15);
        lblSub.TabIndex = 2;
        lblSub.Text = "Pass Code Information";
        lblSub.UseMnemonic = false;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = System.Drawing.Color.White;
        pnlFooter.Controls.Add(btnUpdate);
        pnlFooter.Controls.Add(btnCancel);
        pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlFooter.Location = new System.Drawing.Point(0, 286);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
        pnlFooter.Size = new System.Drawing.Size(504, 65);
        pnlFooter.TabIndex = 1;
        pnlFooter.Paint += PnlFooter_Paint;
        // 
        // btnUpdate
        // 
        btnUpdate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnUpdate.BackColor = System.Drawing.Color.FromArgb(136, 14, 30);
        btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
        btnUpdate.FlatAppearance.BorderSize = 0;
        btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnUpdate.ForeColor = System.Drawing.Color.White;
        btnUpdate.Location = new System.Drawing.Point(204, 13);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new System.Drawing.Size(180, 38);
        btnUpdate.TabIndex = 0;
        btnUpdate.Text = "⏱️ Update Consultation";
        btnUpdate.UseMnemonic = false;
        btnUpdate.UseVisualStyleBackColor = false;
        btnUpdate.Click += BtnUpdate_Click;
        // 
        // btnCancel
        // 
        btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnCancel.BackColor = System.Drawing.Color.White;
        btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 225, 228);
        btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnCancel.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        btnCancel.Location = new System.Drawing.Point(394, 13);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new System.Drawing.Size(100, 38);
        btnCancel.TabIndex = 1;
        btnCancel.Text = "Cancel";
        btnCancel.UseMnemonic = false;
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Click += BtnCancel_Click;
        // 
        // pnlBody
        // 
        pnlBody.AutoScroll = true;
        pnlBody.BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        pnlBody.Controls.Add(card);
        pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlBody.Location = new System.Drawing.Point(0, 70);
        pnlBody.Name = "pnlBody";
        pnlBody.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
        pnlBody.Size = new System.Drawing.Size(504, 216);
        pnlBody.TabIndex = 2;
        // 
        // card
        // 
        card.BackColor = System.Drawing.Color.White;
        card.Controls.Add(lblTimeOut);
        card.Controls.Add(txtTimeOut);
        card.Controls.Add(lblDisp);
        card.Controls.Add(cmbDisposition);
        card.Location = new System.Drawing.Point(20, 15);
        card.Name = "card";
        card.Padding = new System.Windows.Forms.Padding(15);
        card.Size = new System.Drawing.Size(460, 190);
        card.TabIndex = 0;
        card.Paint += Card_Paint;
        // 
        // lblTimeOut
        // 
        lblTimeOut.AutoSize = true;
        lblTimeOut.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblTimeOut.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblTimeOut.Location = new System.Drawing.Point(15, 15);
        lblTimeOut.Name = "lblTimeOut";
        lblTimeOut.Size = new System.Drawing.Size(182, 17);
        lblTimeOut.TabIndex = 0;
        lblTimeOut.Text = "Time Out / Discharge Time";
        lblTimeOut.UseMnemonic = false;
        // 
        // txtTimeOut
        // 
        txtTimeOut.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtTimeOut.Location = new System.Drawing.Point(15, 37);
        txtTimeOut.Name = "txtTimeOut";
        txtTimeOut.Size = new System.Drawing.Size(430, 24);
        txtTimeOut.TabIndex = 1;
        // 
        // lblDisp
        // 
        lblDisp.AutoSize = true;
        lblDisp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblDisp.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblDisp.Location = new System.Drawing.Point(15, 73);
        lblDisp.Name = "lblDisp";
        lblDisp.Size = new System.Drawing.Size(206, 17);
        lblDisp.TabIndex = 2;
        lblDisp.Text = "Updated Outcome / Disposition";
        lblDisp.UseMnemonic = false;
        // 
        // cmbDisposition
        // 
        cmbDisposition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbDisposition.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbDisposition.FormattingEnabled = true;
        cmbDisposition.Items.AddRange(new object[] { "Returned to Class", "Sent Home", "Referred to Hospital", "Resting in Clinic", "Observation" });
        cmbDisposition.Location = new System.Drawing.Point(15, 95);
        cmbDisposition.Name = "cmbDisposition";
        cmbDisposition.Size = new System.Drawing.Size(430, 24);
        cmbDisposition.TabIndex = 3;
        // 
        // UpdateDispositionForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        ClientSize = new System.Drawing.Size(504, 351);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "UpdateDispositionForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Update Status";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        card.ResumeLayout(false);
        card.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Panel pnlIcon;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Panel pnlFooter;
    private System.Windows.Forms.Button btnUpdate;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Panel pnlBody;
    private System.Windows.Forms.Panel card;
    private System.Windows.Forms.Label lblTimeOut;
    private System.Windows.Forms.TextBox txtTimeOut;
    private System.Windows.Forms.Label lblDisp;
    private System.Windows.Forms.ComboBox cmbDisposition;
}
