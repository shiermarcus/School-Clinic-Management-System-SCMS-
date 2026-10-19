namespace SCMS_WinForms.Forms;

partial class UserAccountDialog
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
        pnlContainer = new Panel();
        lblFullName = new Label();
        txtFullName = new TextBox();
        lblUser = new Label();
        txtUsername = new TextBox();
        lblPass = new Label();
        txtPassword = new TextBox();
        lblRole = new Label();
        cmbRole = new ComboBox();
        chkActive = new CheckBox();
        btnCancel = new Button();
        btnSave = new Button();
        pnlContainer.SuspendLayout();
        SuspendLayout();
        // 
        // pnlContainer
        // 
        pnlContainer.BackColor = Color.White;
        pnlContainer.Controls.Add(lblFullName);
        pnlContainer.Controls.Add(txtFullName);
        pnlContainer.Controls.Add(lblUser);
        pnlContainer.Controls.Add(txtUsername);
        pnlContainer.Controls.Add(lblPass);
        pnlContainer.Controls.Add(txtPassword);
        pnlContainer.Controls.Add(lblRole);
        pnlContainer.Controls.Add(cmbRole);
        pnlContainer.Controls.Add(chkActive);
        pnlContainer.Controls.Add(btnCancel);
        pnlContainer.Controls.Add(btnSave);
        pnlContainer.Dock = DockStyle.Fill;
        pnlContainer.Location = new Point(0, 0);
        pnlContainer.Name = "pnlContainer";
        pnlContainer.Padding = new Padding(24, 20, 24, 20);
        pnlContainer.Size = new Size(444, 441);
        pnlContainer.TabIndex = 0;
        // 
        // lblFullName
        // 
        lblFullName.AutoSize = true;
        lblFullName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblFullName.Location = new Point(24, 15);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(121, 17);
        lblFullName.TabIndex = 0;
        lblFullName.Text = "Full Name , Title *";
        lblFullName.Click += lblFullName_Click;
        // 
        // txtFullName
        // 
        txtFullName.Font = new Font("Segoe UI", 10F);
        txtFullName.Location = new Point(24, 39);
        txtFullName.Name = "txtFullName";
        txtFullName.PlaceholderText = "e.g. Nurse Sarah Dela Cruz, RN";
        txtFullName.Size = new Size(395, 25);
        txtFullName.TabIndex = 1;
        // 
        // lblUser
        // 
        lblUser.AutoSize = true;
        lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblUser.Location = new Point(24, 81);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(79, 17);
        lblUser.TabIndex = 2;
        lblUser.Text = "Username *";
        // 
        // txtUsername
        // 
        txtUsername.Font = new Font("Segoe UI", 10F);
        txtUsername.Location = new Point(24, 105);
        txtUsername.Name = "txtUsername";
        txtUsername.PlaceholderText = "e.g. nurse_sarah";
        txtUsername.Size = new Size(395, 25);
        txtUsername.TabIndex = 3;
        // 
        // lblPass
        // 
        lblPass.AutoSize = true;
        lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblPass.Location = new Point(24, 147);
        lblPass.Name = "lblPass";
        lblPass.Size = new Size(76, 17);
        lblPass.TabIndex = 4;
        lblPass.Text = "Password *";
        // 
        // txtPassword
        // 
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(24, 171);
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "Enter password";
        txtPassword.Size = new Size(395, 25);
        txtPassword.TabIndex = 5;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // lblRole
        // 
        lblRole.AutoSize = true;
        lblRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblRole.Location = new Point(24, 213);
        lblRole.Name = "lblRole";
        lblRole.Size = new Size(163, 17);
        lblRole.TabIndex = 6;
        lblRole.Text = "Role / Permission Level *";
        // 
        // cmbRole
        // 
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.Font = new Font("Segoe UI", 9.5F);
        cmbRole.FormattingEnabled = true;
        cmbRole.Items.AddRange(new object[] { "Nurse", "Admin", "Staff" });
        cmbRole.Location = new Point(24, 237);
        cmbRole.Name = "cmbRole";
        cmbRole.Size = new Size(200, 25);
        cmbRole.TabIndex = 7;
        // 
        // chkActive
        // 
        chkActive.AutoSize = true;
        chkActive.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        chkActive.Location = new Point(245, 241);
        chkActive.Name = "chkActive";
        chkActive.Size = new Size(122, 19);
        chkActive.TabIndex = 8;
        chkActive.Text = "Account is Active";
        chkActive.UseVisualStyleBackColor = true;
        // 
        // btnCancel
        // 
        btnCancel.BackColor = Color.White;
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
        btnCancel.Location = new Point(185, 296);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 38);
        btnCancel.TabIndex = 10;
        btnCancel.Text = "Cancel";
        btnCancel.UseMnemonic = false;
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // btnSave
        // 
        btnSave.BackColor = Color.FromArgb(37, 99, 235);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(285, 296);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(134, 38);
        btnSave.TabIndex = 9;
        btnSave.Text = "💾 Save Account";
        btnSave.UseMnemonic = false;
        btnSave.UseVisualStyleBackColor = false;
        // 
        // UserAccountDialog
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        CancelButton = btnCancel;
        ClientSize = new Size(444, 441);
        Controls.Add(pnlContainer);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "UserAccountDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "User Account";
        pnlContainer.ResumeLayout(false);
        pnlContainer.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlContainer;
    private System.Windows.Forms.Label lblFullName;
    private System.Windows.Forms.TextBox txtFullName;
    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.Label lblPass;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Label lblRole;
    private System.Windows.Forms.ComboBox cmbRole;
    private System.Windows.Forms.CheckBox chkActive;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnSave;
}
