namespace SCMS_WinForms.Forms;

partial class TransactionsForm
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
        lblCount = new System.Windows.Forms.Label();
        pnlToolbar = new System.Windows.Forms.Panel();
        lblFilter = new System.Windows.Forms.Label();
        cmbMedFilter = new System.Windows.Forms.ComboBox();
        pnlGridCard = new System.Windows.Forms.Panel();
        gridTrans = new System.Windows.Forms.DataGridView();
        pnlHeader.SuspendLayout();
        pnlToolbar.SuspendLayout();
        pnlGridCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridTrans).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Controls.Add(lblCount);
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
        lblTitle.Size = new System.Drawing.Size(434, 31);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Stock Movement & Dispensing Audit Trail";
        lblTitle.UseMnemonic = false;
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(112, 90, 98);
        lblSub.Location = new System.Drawing.Point(2, 34);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(435, 15);
        lblSub.TabIndex = 1;
        lblSub.Text = "Complete accountability log for restocked medicines and dispensed supplies";
        lblSub.UseMnemonic = false;
        // 
        // lblCount
        // 
        lblCount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        lblCount.AutoSize = true;
        lblCount.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
        lblCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblCount.ForeColor = System.Drawing.Color.FromArgb(136, 14, 30);
        lblCount.Location = new System.Drawing.Point(784, 10);
        lblCount.Name = "lblCount";
        lblCount.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
        lblCount.Size = new System.Drawing.Size(100, 27);
        lblCount.TabIndex = 2;
        lblCount.Text = "Total: 0 logs";
        // 
        // pnlToolbar
        // 
        pnlToolbar.BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        pnlToolbar.Controls.Add(lblFilter);
        pnlToolbar.Controls.Add(cmbMedFilter);
        pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
        pnlToolbar.Location = new System.Drawing.Point(28, 89);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Padding = new System.Windows.Forms.Padding(0, 6, 0, 10);
        pnlToolbar.Size = new System.Drawing.Size(944, 54);
        pnlToolbar.TabIndex = 1;
        // 
        // lblFilter
        // 
        lblFilter.AutoSize = true;
        lblFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblFilter.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblFilter.Location = new System.Drawing.Point(0, 13);
        lblFilter.Name = "lblFilter";
        lblFilter.Size = new System.Drawing.Size(127, 17);
        lblFilter.TabIndex = 0;
        lblFilter.Text = "Filter by Medicine:";
        // 
        // cmbMedFilter
        // 
        cmbMedFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbMedFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbMedFilter.FormattingEnabled = true;
        cmbMedFilter.Location = new System.Drawing.Point(140, 8);
        cmbMedFilter.Name = "cmbMedFilter";
        cmbMedFilter.Size = new System.Drawing.Size(320, 24);
        cmbMedFilter.TabIndex = 1;
        // 
        // pnlGridCard
        // 
        pnlGridCard.BackColor = System.Drawing.Color.White;
        pnlGridCard.Controls.Add(gridTrans);
        pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlGridCard.Location = new System.Drawing.Point(28, 143);
        pnlGridCard.Name = "pnlGridCard";
        pnlGridCard.Padding = new System.Windows.Forms.Padding(1);
        pnlGridCard.Size = new System.Drawing.Size(944, 533);
        pnlGridCard.TabIndex = 2;
        pnlGridCard.Paint += PnlGridCard_Paint;
        // 
        // gridTrans
        // 
        gridTrans.BackgroundColor = System.Drawing.Color.White;
        gridTrans.BorderStyle = System.Windows.Forms.BorderStyle.None;
        gridTrans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        gridTrans.Dock = System.Windows.Forms.DockStyle.Fill;
        gridTrans.Location = new System.Drawing.Point(1, 1);
        gridTrans.Name = "gridTrans";
        gridTrans.Size = new System.Drawing.Size(942, 531);
        gridTrans.TabIndex = 0;
        // 
        // TransactionsForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        Controls.Add(pnlGridCard);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        Name = "TransactionsForm";
        Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
        Size = new System.Drawing.Size(1000, 700);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        pnlGridCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridTrans).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.Panel pnlToolbar;
    private System.Windows.Forms.Label lblFilter;
    private System.Windows.Forms.ComboBox cmbMedFilter;
    private System.Windows.Forms.Panel pnlGridCard;
    private System.Windows.Forms.DataGridView gridTrans;
}
