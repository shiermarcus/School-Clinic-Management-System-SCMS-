namespace SCMS_WinForms.Forms;

partial class VisitsForm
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
        txtSearch = new System.Windows.Forms.TextBox();
        cmbDispositionFilter = new System.Windows.Forms.ComboBox();
        pnlActionsRight = new System.Windows.Forms.FlowLayoutPanel();
        btnNewVisit = new System.Windows.Forms.Button();
        btnUpdateStatus = new System.Windows.Forms.Button();
        btnSlip = new System.Windows.Forms.Button();
        btnArchive = new System.Windows.Forms.Button();
        pnlGridCard = new System.Windows.Forms.Panel();
        gridVisits = new System.Windows.Forms.DataGridView();
        pnlHeader.SuspendLayout();
        pnlToolbar.SuspendLayout();
        pnlActionsRight.SuspendLayout();
        pnlGridCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridVisits).BeginInit();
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
        lblTitle.Size = new System.Drawing.Size(350, 31);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Clinic Consultations & Visits Log";
        lblTitle.UseMnemonic = false;
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(112, 90, 98);
        lblSub.Location = new System.Drawing.Point(2, 34);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(434, 15);
        lblSub.TabIndex = 1;
        lblSub.Text = "Track patient symptoms, vital signs, dispensed medicine, and clinic stays";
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
        lblCount.Size = new System.Drawing.Size(102, 27);
        lblCount.TabIndex = 2;
        lblCount.Text = "Total: 0 visits";
        // 
        // pnlToolbar
        // 
        pnlToolbar.BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        pnlToolbar.Controls.Add(pnlActionsRight);
        pnlToolbar.Controls.Add(cmbDispositionFilter);
        pnlToolbar.Controls.Add(txtSearch);
        pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
        pnlToolbar.Location = new System.Drawing.Point(28, 89);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Padding = new System.Windows.Forms.Padding(0, 6, 0, 10);
        pnlToolbar.Size = new System.Drawing.Size(944, 54);
        pnlToolbar.TabIndex = 1;
        // 
        // txtSearch
        // 
        txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
        txtSearch.Location = new System.Drawing.Point(0, 8);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "🔍  Search visit ID...";
        txtSearch.Size = new System.Drawing.Size(200, 25);
        txtSearch.TabIndex = 0;
        // 
        // cmbDispositionFilter
        // 
        cmbDispositionFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbDispositionFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbDispositionFilter.FormattingEnabled = true;
        cmbDispositionFilter.Items.AddRange(new object[] { "All Dispositions", "Returned to Class", "Sent Home", "Resting in Clinic", "Referred to Hospital", "Observation" });
        cmbDispositionFilter.Location = new System.Drawing.Point(210, 8);
        cmbDispositionFilter.Name = "cmbDispositionFilter";
        cmbDispositionFilter.Size = new System.Drawing.Size(150, 24);
        cmbDispositionFilter.TabIndex = 1;
        // 
        // pnlActionsRight
        // 
        pnlActionsRight.AutoSize = true;
        pnlActionsRight.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        pnlActionsRight.BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        pnlActionsRight.Controls.Add(btnNewVisit);
        pnlActionsRight.Controls.Add(btnUpdateStatus);
        pnlActionsRight.Controls.Add(btnSlip);
        pnlActionsRight.Controls.Add(btnArchive);
        pnlActionsRight.Dock = System.Windows.Forms.DockStyle.Right;
        pnlActionsRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        pnlActionsRight.Location = new System.Drawing.Point(409, 6);
        pnlActionsRight.Name = "pnlActionsRight";
        pnlActionsRight.Size = new System.Drawing.Size(535, 38);
        pnlActionsRight.TabIndex = 2;
        pnlActionsRight.WrapContents = false;
        // 
        // btnNewVisit
        // 
        btnNewVisit.BackColor = System.Drawing.Color.FromArgb(136, 14, 30);
        btnNewVisit.Cursor = System.Windows.Forms.Cursors.Hand;
        btnNewVisit.FlatAppearance.BorderSize = 0;
        btnNewVisit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnNewVisit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnNewVisit.ForeColor = System.Drawing.Color.White;
        btnNewVisit.Location = new System.Drawing.Point(4, 3);
        btnNewVisit.Margin = new System.Windows.Forms.Padding(4, 3, 0, 0);
        btnNewVisit.Name = "btnNewVisit";
        btnNewVisit.Size = new System.Drawing.Size(145, 33);
        btnNewVisit.TabIndex = 0;
        btnNewVisit.Text = "➕ Record Visit";
        btnNewVisit.UseMnemonic = false;
        btnNewVisit.UseVisualStyleBackColor = false;
        btnNewVisit.Click += BtnNewVisit_Click;
        // 
        // btnUpdateStatus
        // 
        btnUpdateStatus.BackColor = System.Drawing.Color.White;
        btnUpdateStatus.Cursor = System.Windows.Forms.Cursors.Hand;
        btnUpdateStatus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 225, 228);
        btnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnUpdateStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnUpdateStatus.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        btnUpdateStatus.Location = new System.Drawing.Point(153, 3);
        btnUpdateStatus.Margin = new System.Windows.Forms.Padding(4, 3, 0, 0);
        btnUpdateStatus.Name = "btnUpdateStatus";
        btnUpdateStatus.Size = new System.Drawing.Size(145, 33);
        btnUpdateStatus.TabIndex = 1;
        btnUpdateStatus.Text = "⏱️ Update Status";
        btnUpdateStatus.UseMnemonic = false;
        btnUpdateStatus.UseVisualStyleBackColor = false;
        btnUpdateStatus.Click += BtnUpdateStatus_Click;
        // 
        // btnSlip
        // 
        btnSlip.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
        btnSlip.Cursor = System.Windows.Forms.Cursors.Hand;
        btnSlip.FlatAppearance.BorderSize = 0;
        btnSlip.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnSlip.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnSlip.ForeColor = System.Drawing.Color.White;
        btnSlip.Location = new System.Drawing.Point(302, 3);
        btnSlip.Margin = new System.Windows.Forms.Padding(4, 3, 0, 0);
        btnSlip.Name = "btnSlip";
        btnSlip.Size = new System.Drawing.Size(135, 33);
        btnSlip.TabIndex = 2;
        btnSlip.Text = "📄 Official Pass";
        btnSlip.UseMnemonic = false;
        btnSlip.UseVisualStyleBackColor = false;
        btnSlip.Click += BtnSlip_Click;
        // 
        // btnArchive
        // 
        btnArchive.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnArchive.Cursor = System.Windows.Forms.Cursors.Hand;
        btnArchive.FlatAppearance.BorderSize = 0;
        btnArchive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnArchive.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnArchive.ForeColor = System.Drawing.Color.White;
        btnArchive.Location = new System.Drawing.Point(441, 3);
        btnArchive.Margin = new System.Windows.Forms.Padding(4, 3, 0, 0);
        btnArchive.Name = "btnArchive";
        btnArchive.Size = new System.Drawing.Size(100, 33);
        btnArchive.TabIndex = 3;
        btnArchive.Text = "📁 Archive";
        btnArchive.UseMnemonic = false;
        btnArchive.UseVisualStyleBackColor = false;
        btnArchive.Click += BtnArchive_Click;
        // 
        // pnlGridCard
        // 
        pnlGridCard.BackColor = System.Drawing.Color.White;
        pnlGridCard.Controls.Add(gridVisits);
        pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlGridCard.Location = new System.Drawing.Point(28, 143);
        pnlGridCard.Name = "pnlGridCard";
        pnlGridCard.Padding = new System.Windows.Forms.Padding(1);
        pnlGridCard.Size = new System.Drawing.Size(944, 533);
        pnlGridCard.TabIndex = 2;
        pnlGridCard.Paint += PnlGridCard_Paint;
        // 
        // gridVisits
        // 
        gridVisits.BackgroundColor = System.Drawing.Color.White;
        gridVisits.BorderStyle = System.Windows.Forms.BorderStyle.None;
        gridVisits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        gridVisits.Dock = System.Windows.Forms.DockStyle.Fill;
        gridVisits.Location = new System.Drawing.Point(1, 1);
        gridVisits.Name = "gridVisits";
        gridVisits.Size = new System.Drawing.Size(942, 531);
        gridVisits.TabIndex = 0;
        // 
        // VisitsForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        Controls.Add(pnlGridCard);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        Name = "VisitsForm";
        Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
        Size = new System.Drawing.Size(1000, 700);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        pnlActionsRight.ResumeLayout(false);
        pnlGridCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridVisits).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.Panel pnlToolbar;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.ComboBox cmbDispositionFilter;
    private System.Windows.Forms.FlowLayoutPanel pnlActionsRight;
    private System.Windows.Forms.Button btnNewVisit;
    private System.Windows.Forms.Button btnUpdateStatus;
    private System.Windows.Forms.Button btnSlip;
    private System.Windows.Forms.Button btnArchive;
    private System.Windows.Forms.Panel pnlGridCard;
    private System.Windows.Forms.DataGridView gridVisits;
}
