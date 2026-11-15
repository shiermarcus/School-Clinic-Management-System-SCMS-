namespace SCMS_WinForms.Forms;

partial class PatientsForm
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
        cmbTypeFilter = new System.Windows.Forms.ComboBox();
        pnlActionsRight = new System.Windows.Forms.FlowLayoutPanel();
        btnDelete = new System.Windows.Forms.Button();
        btnEdit = new System.Windows.Forms.Button();
        btnAdd = new System.Windows.Forms.Button();
        btnRecordVisit = new System.Windows.Forms.Button();
        pnlGridCard = new System.Windows.Forms.Panel();
        gridPatients = new System.Windows.Forms.DataGridView();
        pnlHeader.SuspendLayout();
        pnlToolbar.SuspendLayout();
        pnlActionsRight.SuspendLayout();
        pnlGridCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridPatients).BeginInit();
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
        lblTitle.Size = new System.Drawing.Size(315, 31);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Patients & Student Directory";
        lblTitle.UseMnemonic = false;
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(112, 90, 98);
        lblSub.Location = new System.Drawing.Point(2, 34);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(332, 15);
        lblSub.TabIndex = 1;
        lblSub.Text = "Manage student, faculty, and school staff medical profiles";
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
        lblCount.Size = new System.Drawing.Size(120, 27);
        lblCount.TabIndex = 2;
        lblCount.Text = "Total: 0 patients";
        // 
        // pnlToolbar
        // 
        pnlToolbar.BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        pnlToolbar.Controls.Add(pnlActionsRight);
        pnlToolbar.Controls.Add(cmbTypeFilter);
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
        txtSearch.PlaceholderText = "🔍  Search patient...";
        txtSearch.Size = new System.Drawing.Size(220, 25);
        txtSearch.TabIndex = 0;
        // 
        // cmbTypeFilter
        // 
        cmbTypeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbTypeFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbTypeFilter.FormattingEnabled = true;
        cmbTypeFilter.Items.AddRange(new object[] { "All Types", "Student", "Faculty", "Staff", "Visitor" });
        cmbTypeFilter.Location = new System.Drawing.Point(230, 8);
        cmbTypeFilter.Name = "cmbTypeFilter";
        cmbTypeFilter.Size = new System.Drawing.Size(135, 24);
        cmbTypeFilter.TabIndex = 1;
        // 
        // pnlActionsRight
        // 
        pnlActionsRight.AutoSize = true;
        pnlActionsRight.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        pnlActionsRight.BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        pnlActionsRight.Controls.Add(btnRecordVisit);
        pnlActionsRight.Controls.Add(btnAdd);
        pnlActionsRight.Controls.Add(btnEdit);
        pnlActionsRight.Controls.Add(btnDelete);
        pnlActionsRight.Dock = System.Windows.Forms.DockStyle.Right;
        pnlActionsRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        pnlActionsRight.Location = new System.Drawing.Point(467, 6);
        pnlActionsRight.Name = "pnlActionsRight";
        pnlActionsRight.Size = new System.Drawing.Size(477, 38);
        pnlActionsRight.TabIndex = 2;
        pnlActionsRight.WrapContents = false;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
        btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnDelete.ForeColor = System.Drawing.Color.White;
        btnDelete.Location = new System.Drawing.Point(4, 3);
        btnDelete.Margin = new System.Windows.Forms.Padding(4, 3, 0, 0);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new System.Drawing.Size(100, 33);
        btnDelete.TabIndex = 0;
        btnDelete.Text = "📁 Archive";
        btnDelete.UseMnemonic = false;
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += BtnDelete_Click;
        // 
        // btnEdit
        // 
        btnEdit.BackColor = System.Drawing.Color.White;
        btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
        btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(232, 225, 228);
        btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnEdit.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnEdit.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        btnEdit.Location = new System.Drawing.Point(103, 3);
        btnEdit.Margin = new System.Windows.Forms.Padding(4, 3, 0, 0);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new System.Drawing.Size(90, 33);
        btnEdit.TabIndex = 1;
        btnEdit.Text = "✏️ Edit";
        btnEdit.UseMnemonic = false;
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Click += BtnEdit_Click;
        // 
        // btnAdd
        // 
        btnAdd.BackColor = System.Drawing.Color.FromArgb(136, 14, 30);
        btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnAdd.ForeColor = System.Drawing.Color.White;
        btnAdd.Location = new System.Drawing.Point(197, 3);
        btnAdd.Margin = new System.Windows.Forms.Padding(4, 3, 0, 0);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new System.Drawing.Size(140, 33);
        btnAdd.TabIndex = 2;
        btnAdd.Text = "➕ Add Patient";
        btnAdd.UseMnemonic = false;
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += BtnAdd_Click;
        // 
        // btnRecordVisit
        // 
        btnRecordVisit.BackColor = System.Drawing.Color.FromArgb(136, 14, 30);
        btnRecordVisit.Cursor = System.Windows.Forms.Cursors.Hand;
        btnRecordVisit.FlatAppearance.BorderSize = 0;
        btnRecordVisit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnRecordVisit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnRecordVisit.ForeColor = System.Drawing.Color.White;
        btnRecordVisit.Location = new System.Drawing.Point(341, 3);
        btnRecordVisit.Margin = new System.Windows.Forms.Padding(4, 3, 0, 0);
        btnRecordVisit.Name = "btnRecordVisit";
        btnRecordVisit.Size = new System.Drawing.Size(145, 33);
        btnRecordVisit.TabIndex = 3;
        btnRecordVisit.Text = "🩺 Record Visit";
        btnRecordVisit.UseMnemonic = false;
        btnRecordVisit.UseVisualStyleBackColor = false;
        btnRecordVisit.Click += BtnRecordVisit_Click;
        // 
        // pnlGridCard
        // 
        pnlGridCard.BackColor = System.Drawing.Color.White;
        pnlGridCard.Controls.Add(gridPatients);
        pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlGridCard.Location = new System.Drawing.Point(28, 143);
        pnlGridCard.Name = "pnlGridCard";
        pnlGridCard.Padding = new System.Windows.Forms.Padding(1);
        pnlGridCard.Size = new System.Drawing.Size(944, 533);
        pnlGridCard.TabIndex = 2;
        pnlGridCard.Paint += PnlGridCard_Paint;
        // 
        // gridPatients
        // 
        gridPatients.BackgroundColor = System.Drawing.Color.White;
        gridPatients.BorderStyle = System.Windows.Forms.BorderStyle.None;
        gridPatients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        gridPatients.Dock = System.Windows.Forms.DockStyle.Fill;
        gridPatients.Location = new System.Drawing.Point(1, 1);
        gridPatients.Name = "gridPatients";
        gridPatients.Size = new System.Drawing.Size(942, 531);
        gridPatients.TabIndex = 0;
        // 
        // PatientsForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        Controls.Add(pnlGridCard);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        Name = "PatientsForm";
        Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
        Size = new System.Drawing.Size(1000, 700);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        pnlActionsRight.ResumeLayout(false);
        pnlGridCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridPatients).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.Panel pnlToolbar;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.ComboBox cmbTypeFilter;
    private System.Windows.Forms.FlowLayoutPanel pnlActionsRight;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnRecordVisit;
    private System.Windows.Forms.Panel pnlGridCard;
    private System.Windows.Forms.DataGridView gridPatients;
}
