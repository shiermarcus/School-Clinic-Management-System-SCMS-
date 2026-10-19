namespace SCMS_WinForms.Forms;

partial class UsersForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new System.Windows.Forms.Panel();
        lblTitle = new System.Windows.Forms.Label();
        lblSub = new System.Windows.Forms.Label();
        lblCount = new System.Windows.Forms.Label();
        pnlToolbar = new System.Windows.Forms.Panel();
        txtSearch = new System.Windows.Forms.TextBox();
        cmbRoleFilter = new System.Windows.Forms.ComboBox();
        pnlActionsRight = new System.Windows.Forms.FlowLayoutPanel();
        btnAdd = new System.Windows.Forms.Button();
        btnEdit = new System.Windows.Forms.Button();
        btnDelete = new System.Windows.Forms.Button();
        pnlGridCard = new System.Windows.Forms.Panel();
        gridUsers = new System.Windows.Forms.DataGridView();
        colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colCreatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
        pnlHeader.SuspendLayout();
        pnlToolbar.SuspendLayout();
        pnlActionsRight.SuspendLayout();
        pnlGridCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridUsers).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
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
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblTitle.Location = new System.Drawing.Point(0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new System.Drawing.Size(406, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Staff & Nurse Accounts Management";
        // 
        // lblSub
        // 
        lblSub.AutoSize = true;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        lblSub.Location = new System.Drawing.Point(2, 34);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(457, 15);
        lblSub.TabIndex = 1;
        lblSub.Text = "Manage school clinic staff logins, nurse accounts, roles, and access credentials";
        // 
        // lblCount
        // 
        lblCount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        lblCount.AutoSize = true;
        lblCount.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
        lblCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblCount.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
        lblCount.Location = new System.Drawing.Point(784, 10);
        lblCount.Name = "lblCount";
        lblCount.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
        lblCount.Size = new System.Drawing.Size(126, 27);
        lblCount.TabIndex = 2;
        lblCount.Text = "Total: 0 accounts";
        // 
        // pnlToolbar
        // 
        pnlToolbar.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        pnlToolbar.Controls.Add(txtSearch);
        pnlToolbar.Controls.Add(cmbRoleFilter);
        pnlToolbar.Controls.Add(pnlActionsRight);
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
        txtSearch.PlaceholderText = "🔍  Search username, name...";
        txtSearch.Size = new System.Drawing.Size(220, 25);
        txtSearch.TabIndex = 0;
        // 
        // cmbRoleFilter
        // 
        cmbRoleFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbRoleFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        cmbRoleFilter.FormattingEnabled = true;
        cmbRoleFilter.Items.AddRange(new object[] { "All Roles", "Admin", "Nurse", "Staff" });
        cmbRoleFilter.Location = new System.Drawing.Point(230, 8);
        cmbRoleFilter.Name = "cmbRoleFilter";
        cmbRoleFilter.Size = new System.Drawing.Size(135, 25);
        cmbRoleFilter.TabIndex = 1;
        // 
        // pnlActionsRight
        // 
        pnlActionsRight.AutoSize = true;
        pnlActionsRight.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        pnlActionsRight.Controls.Add(btnDelete);
        pnlActionsRight.Controls.Add(btnEdit);
        pnlActionsRight.Controls.Add(btnAdd);
        pnlActionsRight.Dock = System.Windows.Forms.DockStyle.Right;
        pnlActionsRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        pnlActionsRight.Location = new System.Drawing.Point(574, 6);
        pnlActionsRight.Name = "pnlActionsRight";
        pnlActionsRight.Size = new System.Drawing.Size(370, 38);
        pnlActionsRight.TabIndex = 2;
        pnlActionsRight.WrapContents = false;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = System.Drawing.Color.FromArgb(239, 68, 68);
        btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnDelete.ForeColor = System.Drawing.Color.White;
        btnDelete.Location = new System.Drawing.Point(271, 3);
        btnDelete.Margin = new System.Windows.Forms.Padding(4, 3, 0, 0);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new System.Drawing.Size(95, 33);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "🗑️ Delete";
        btnDelete.UseMnemonic = false;
        btnDelete.UseVisualStyleBackColor = false;
        // 
        // btnEdit
        // 
        btnEdit.BackColor = System.Drawing.Color.White;
        btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
        btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnEdit.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnEdit.Location = new System.Drawing.Point(137, 3);
        btnEdit.Margin = new System.Windows.Forms.Padding(4, 3, 0, 0);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new System.Drawing.Size(130, 33);
        btnEdit.TabIndex = 1;
        btnEdit.Text = "✏️ Edit Account";
        btnEdit.UseMnemonic = false;
        btnEdit.UseVisualStyleBackColor = false;
        // 
        // btnAdd
        // 
        btnAdd.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnAdd.ForeColor = System.Drawing.Color.White;
        btnAdd.Location = new System.Drawing.Point(0, 3);
        btnAdd.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new System.Drawing.Size(133, 33);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "➕ Add Account";
        btnAdd.UseMnemonic = false;
        btnAdd.UseVisualStyleBackColor = false;
        // 
        // pnlGridCard
        // 
        pnlGridCard.BackColor = System.Drawing.Color.White;
        pnlGridCard.Controls.Add(gridUsers);
        pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlGridCard.Location = new System.Drawing.Point(28, 143);
        pnlGridCard.Name = "pnlGridCard";
        pnlGridCard.Padding = new System.Windows.Forms.Padding(1);
        pnlGridCard.Size = new System.Drawing.Size(944, 433);
        pnlGridCard.TabIndex = 2;
        // 
        // gridUsers
        // 
        gridUsers.AllowUserToAddRows = false;
        gridUsers.AllowUserToDeleteRows = false;
        gridUsers.AllowUserToResizeRows = false;
        gridUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        gridUsers.BackgroundColor = System.Drawing.Color.White;
        gridUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
        gridUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId, colUsername, colFullName, colRole, colStatus, colCreatedAt });
        gridUsers.Dock = System.Windows.Forms.DockStyle.Fill;
        gridUsers.Location = new System.Drawing.Point(1, 1);
        gridUsers.MultiSelect = false;
        gridUsers.Name = "gridUsers";
        gridUsers.ReadOnly = true;
        gridUsers.RowHeadersVisible = false;
        gridUsers.RowTemplate.Height = 50;
        gridUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        gridUsers.Size = new System.Drawing.Size(942, 431);
        gridUsers.TabIndex = 0;
        // 
        // colId
        // 
        colId.DataPropertyName = "Id";
        colId.HeaderText = "ID";
        colId.Name = "colId";
        colId.ReadOnly = true;
        colId.Visible = false;
        colId.Width = 60;
        // 
        // colUsername
        // 
        colUsername.DataPropertyName = "Username";
        colUsername.FillWeight = 110F;
        colUsername.HeaderText = "Username";
        colUsername.MinimumWidth = 100;
        colUsername.Name = "colUsername";
        colUsername.ReadOnly = true;
        // 
        // colFullName
        // 
        colFullName.DataPropertyName = "FullName";
        colFullName.FillWeight = 180F;
        colFullName.HeaderText = "Full Name / Title";
        colFullName.MinimumWidth = 140;
        colFullName.Name = "colFullName";
        colFullName.ReadOnly = true;
        // 
        // colRole
        // 
        colRole.DataPropertyName = "Role";
        colRole.FillWeight = 90F;
        colRole.HeaderText = "Role";
        colRole.MinimumWidth = 80;
        colRole.Name = "colRole";
        colRole.ReadOnly = true;
        // 
        // colStatus
        // 
        colStatus.DataPropertyName = "StatusText";
        colStatus.FillWeight = 100F;
        colStatus.HeaderText = "Account Status";
        colStatus.MinimumWidth = 90;
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        // 
        // colCreatedAt
        // 
        colCreatedAt.DataPropertyName = "CreatedAtText";
        colCreatedAt.FillWeight = 110F;
        colCreatedAt.HeaderText = "Date Created";
        colCreatedAt.MinimumWidth = 100;
        colCreatedAt.Name = "colCreatedAt";
        colCreatedAt.ReadOnly = true;
        // 
        // UsersForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        Controls.Add(pnlGridCard);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlHeader);
        Font = new System.Drawing.Font("Segoe UI", 9F);
        Name = "UsersForm";
        Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
        Size = new System.Drawing.Size(1000, 600);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        pnlActionsRight.ResumeLayout(false);
        pnlGridCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridUsers).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.Panel pnlToolbar;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.ComboBox cmbRoleFilter;
    private System.Windows.Forms.FlowLayoutPanel pnlActionsRight;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Panel pnlGridCard;
    private System.Windows.Forms.DataGridView gridUsers;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
    private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedAt;
}
