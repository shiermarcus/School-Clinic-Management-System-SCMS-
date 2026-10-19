namespace SCMS_WinForms.Forms;

partial class RestockForm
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
        btnRestock = new System.Windows.Forms.Button();
        btnCancel = new System.Windows.Forms.Button();
        pnlBody = new System.Windows.Forms.Panel();
        card = new System.Windows.Forms.Panel();
        lblQty = new System.Windows.Forms.Label();
        numQuantity = new System.Windows.Forms.NumericUpDown();
        lblBatch = new System.Windows.Forms.Label();
        txtBatchNumber = new System.Windows.Forms.TextBox();
        lblExpiry = new System.Windows.Forms.Label();
        dtpExpiry = new System.Windows.Forms.DateTimePicker();
        lblNotes = new System.Windows.Forms.Label();
        txtNotes = new System.Windows.Forms.TextBox();
        lblPerformedBy = new System.Windows.Forms.Label();
        txtPerformedBy = new System.Windows.Forms.TextBox();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        pnlBody.SuspendLayout();
        card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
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
        pnlHeader.Size = new System.Drawing.Size(524, 70);
        pnlHeader.TabIndex = 0;
        // 
        // pnlIcon
        // 
        pnlIcon.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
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
        lblTitle.Size = new System.Drawing.Size(160, 25);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Restock Medicine";
        lblTitle.UseMnemonic = false;
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(200, 170, 178);
        lblSub.Location = new System.Drawing.Point(70, 38);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(130, 15);
        lblSub.TabIndex = 2;
        lblSub.Text = "Medicine Information";
        lblSub.UseMnemonic = false;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = System.Drawing.Color.White;
        pnlFooter.Controls.Add(btnRestock);
        pnlFooter.Controls.Add(btnCancel);
        pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlFooter.Location = new System.Drawing.Point(0, 426);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
        pnlFooter.Size = new System.Drawing.Size(524, 65);
        pnlFooter.TabIndex = 1;
        pnlFooter.Paint += PnlFooter_Paint;
        // 
        // btnRestock
        // 
        btnRestock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnRestock.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
        btnRestock.Cursor = System.Windows.Forms.Cursors.Hand;
        btnRestock.FlatAppearance.BorderSize = 0;
        btnRestock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnRestock.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnRestock.ForeColor = System.Drawing.Color.White;
        btnRestock.Location = new System.Drawing.Point(244, 13);
        btnRestock.Name = "btnRestock";
        btnRestock.Size = new System.Drawing.Size(160, 38);
        btnRestock.TabIndex = 0;
        btnRestock.Text = "📦 Confirm Restock";
        btnRestock.UseMnemonic = false;
        btnRestock.UseVisualStyleBackColor = false;
        btnRestock.Click += BtnRestock_Click;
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
        btnCancel.Location = new System.Drawing.Point(414, 13);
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
        pnlBody.Size = new System.Drawing.Size(524, 356);
        pnlBody.TabIndex = 2;
        // 
        // card
        // 
        card.BackColor = System.Drawing.Color.White;
        card.Controls.Add(lblQty);
        card.Controls.Add(numQuantity);
        card.Controls.Add(lblBatch);
        card.Controls.Add(txtBatchNumber);
        card.Controls.Add(lblExpiry);
        card.Controls.Add(dtpExpiry);
        card.Controls.Add(lblNotes);
        card.Controls.Add(txtNotes);
        card.Controls.Add(lblPerformedBy);
        card.Controls.Add(txtPerformedBy);
        card.Location = new System.Drawing.Point(20, 15);
        card.Name = "card";
        card.Padding = new System.Windows.Forms.Padding(15);
        card.Size = new System.Drawing.Size(480, 315);
        card.TabIndex = 0;
        card.Paint += Card_Paint;
        // 
        // lblQty
        // 
        lblQty.AutoSize = true;
        lblQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblQty.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblQty.Location = new System.Drawing.Point(15, 15);
        lblQty.Name = "lblQty";
        lblQty.Size = new System.Drawing.Size(130, 17);
        lblQty.TabIndex = 0;
        lblQty.Text = "Quantity to Add *";
        lblQty.UseMnemonic = false;
        // 
        // numQuantity
        // 
        numQuantity.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        numQuantity.Location = new System.Drawing.Point(15, 37);
        numQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numQuantity.Name = "numQuantity";
        numQuantity.Size = new System.Drawing.Size(450, 24);
        numQuantity.TabIndex = 1;
        numQuantity.Value = new decimal(new int[] { 50, 0, 0, 0 });
        // 
        // lblBatch
        // 
        lblBatch.AutoSize = true;
        lblBatch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblBatch.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblBatch.Location = new System.Drawing.Point(15, 73);
        lblBatch.Name = "lblBatch";
        lblBatch.Size = new System.Drawing.Size(240, 17);
        lblBatch.TabIndex = 2;
        lblBatch.Text = "New Batch / Lot Number (Optional)";
        lblBatch.UseMnemonic = false;
        // 
        // txtBatchNumber
        // 
        txtBatchNumber.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtBatchNumber.Location = new System.Drawing.Point(15, 95);
        txtBatchNumber.Name = "txtBatchNumber";
        txtBatchNumber.Size = new System.Drawing.Size(450, 24);
        txtBatchNumber.TabIndex = 3;
        // 
        // lblExpiry
        // 
        lblExpiry.AutoSize = true;
        lblExpiry.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblExpiry.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblExpiry.Location = new System.Drawing.Point(15, 131);
        lblExpiry.Name = "lblExpiry";
        lblExpiry.Size = new System.Drawing.Size(135, 17);
        lblExpiry.TabIndex = 4;
        lblExpiry.Text = "New Expiration Date";
        lblExpiry.UseMnemonic = false;
        // 
        // dtpExpiry
        // 
        dtpExpiry.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dtpExpiry.Location = new System.Drawing.Point(15, 153);
        dtpExpiry.Name = "dtpExpiry";
        dtpExpiry.Size = new System.Drawing.Size(450, 24);
        dtpExpiry.TabIndex = 5;
        // 
        // lblNotes
        // 
        lblNotes.AutoSize = true;
        lblNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblNotes.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblNotes.Location = new System.Drawing.Point(15, 189);
        lblNotes.Name = "lblNotes";
        lblNotes.Size = new System.Drawing.Size(275, 17);
        lblNotes.TabIndex = 6;
        lblNotes.Text = "Notes / Delivery Receipt / Supplier Invoice";
        lblNotes.UseMnemonic = false;
        // 
        // txtNotes
        // 
        txtNotes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtNotes.Location = new System.Drawing.Point(15, 211);
        txtNotes.Name = "txtNotes";
        txtNotes.Size = new System.Drawing.Size(450, 24);
        txtNotes.TabIndex = 7;
        txtNotes.Text = "Monthly Clinic Delivery";
        // 
        // lblPerformedBy
        // 
        lblPerformedBy.AutoSize = true;
        lblPerformedBy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblPerformedBy.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblPerformedBy.Location = new System.Drawing.Point(15, 247);
        lblPerformedBy.Name = "lblPerformedBy";
        lblPerformedBy.Size = new System.Drawing.Size(167, 17);
        lblPerformedBy.TabIndex = 8;
        lblPerformedBy.Text = "Received & Authorized By";
        lblPerformedBy.UseMnemonic = false;
        // 
        // txtPerformedBy
        // 
        txtPerformedBy.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        txtPerformedBy.Location = new System.Drawing.Point(15, 269);
        txtPerformedBy.Name = "txtPerformedBy";
        txtPerformedBy.Size = new System.Drawing.Size(450, 24);
        txtPerformedBy.TabIndex = 9;
        txtPerformedBy.Text = "Nurse Joyce Alcantara, RN";
        // 
        // RestockForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        ClientSize = new System.Drawing.Size(524, 491);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RestockForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Restock Medicine";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        card.ResumeLayout(false);
        card.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Panel pnlIcon;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Panel pnlFooter;
    private System.Windows.Forms.Button btnRestock;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Panel pnlBody;
    private System.Windows.Forms.Panel card;
    private System.Windows.Forms.Label lblQty;
    private System.Windows.Forms.NumericUpDown numQuantity;
    private System.Windows.Forms.Label lblBatch;
    private System.Windows.Forms.TextBox txtBatchNumber;
    private System.Windows.Forms.Label lblExpiry;
    private System.Windows.Forms.DateTimePicker dtpExpiry;
    private System.Windows.Forms.Label lblNotes;
    private System.Windows.Forms.TextBox txtNotes;
    private System.Windows.Forms.Label lblPerformedBy;
    private System.Windows.Forms.TextBox txtPerformedBy;
}
