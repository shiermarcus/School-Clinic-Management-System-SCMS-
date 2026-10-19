namespace SCMS_WinForms.Forms;

partial class MainForm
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
        pnlSidebar = new System.Windows.Forms.Panel();
        pnlNav = new System.Windows.Forms.Panel();
        pnlProfile = new System.Windows.Forms.Panel();
        lblNurseRole = new System.Windows.Forms.Label();
        lblNurseName = new System.Windows.Forms.Label();
        pnlLogout = new System.Windows.Forms.Panel();
        btnLogout = new System.Windows.Forms.Button();
        pnlBrand = new System.Windows.Forms.Panel();
        lblBrandSub = new System.Windows.Forms.Label();
        lblBrandTitle = new System.Windows.Forms.Label();
        picLogo = new System.Windows.Forms.PictureBox();
        pnlContent = new System.Windows.Forms.Panel();
        pnlSidebar.SuspendLayout();
        pnlProfile.SuspendLayout();
        pnlLogout.SuspendLayout();
        pnlBrand.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        SuspendLayout();
        // 
        // pnlSidebar
        // 
        pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        pnlSidebar.Controls.Add(pnlNav);
        pnlSidebar.Controls.Add(pnlProfile);
        pnlSidebar.Controls.Add(pnlLogout);
        pnlSidebar.Controls.Add(pnlBrand);
        pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
        pnlSidebar.Location = new System.Drawing.Point(0, 0);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new System.Drawing.Size(260, 729);
        pnlSidebar.TabIndex = 0;
        // 
        // pnlNav
        // 
        pnlNav.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        pnlNav.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlNav.Location = new System.Drawing.Point(0, 85);
        pnlNav.Name = "pnlNav";
        pnlNav.Padding = new System.Windows.Forms.Padding(12, 14, 12, 14);
        pnlNav.Size = new System.Drawing.Size(260, 504);
        pnlNav.TabIndex = 3;
        // 
        // pnlProfile
        // 
        pnlProfile.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        pnlProfile.Controls.Add(lblNurseRole);
        pnlProfile.Controls.Add(lblNurseName);
        pnlProfile.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlProfile.Location = new System.Drawing.Point(0, 589);
        pnlProfile.Name = "pnlProfile";
        pnlProfile.Padding = new System.Windows.Forms.Padding(15, 12, 15, 12);
        pnlProfile.Size = new System.Drawing.Size(260, 75);
        pnlProfile.TabIndex = 1;
        // 
        // lblNurseRole
        // 
        lblNurseRole.AutoSize = true;
        lblNurseRole.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblNurseRole.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblNurseRole.Location = new System.Drawing.Point(15, 42);
        lblNurseRole.Name = "lblNurseRole";
        lblNurseRole.Size = new System.Drawing.Size(127, 15);
        lblNurseRole.TabIndex = 1;
        lblNurseRole.Text = "       On Duty  •  Admin";
        // 
        // lblNurseName
        // 
        lblNurseName.AutoSize = true;
        lblNurseName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblNurseName.ForeColor = System.Drawing.Color.White;
        lblNurseName.Location = new System.Drawing.Point(15, 14);
        lblNurseName.Name = "lblNurseName";
        lblNurseName.Size = new System.Drawing.Size(95, 17);
        lblNurseName.TabIndex = 0;
        lblNurseName.Text = "Administrator";
        // 
        // pnlLogout
        // 
        pnlLogout.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        pnlLogout.Controls.Add(btnLogout);
        pnlLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlLogout.Location = new System.Drawing.Point(0, 664);
        pnlLogout.Name = "pnlLogout";
        pnlLogout.Padding = new System.Windows.Forms.Padding(16, 10, 16, 14);
        pnlLogout.Size = new System.Drawing.Size(260, 65);
        pnlLogout.TabIndex = 2;
        // 
        // btnLogout
        // 
        btnLogout.BackColor = System.Drawing.Color.FromArgb(24, 34, 58);
        btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLogout.Dock = System.Windows.Forms.DockStyle.Fill;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnLogout.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        btnLogout.Location = new System.Drawing.Point(16, 10);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new System.Drawing.Size(228, 41);
        btnLogout.TabIndex = 0;
        btnLogout.Text = "🚪   Sign Out";
        btnLogout.UseMnemonic = false;
        btnLogout.UseVisualStyleBackColor = false;
        // 
        // pnlBrand
        // 
        pnlBrand.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        pnlBrand.Controls.Add(lblBrandSub);
        pnlBrand.Controls.Add(lblBrandTitle);
        pnlBrand.Controls.Add(picLogo);
        pnlBrand.Dock = System.Windows.Forms.DockStyle.Top;
        pnlBrand.Location = new System.Drawing.Point(0, 0);
        pnlBrand.Name = "pnlBrand";
        pnlBrand.Padding = new System.Windows.Forms.Padding(20, 16, 20, 10);
        pnlBrand.Size = new System.Drawing.Size(260, 85);
        pnlBrand.TabIndex = 0;
        // 
        // lblBrandSub
        // 
        lblBrandSub.AutoSize = true;
        lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblBrandSub.Location = new System.Drawing.Point(67, 43);
        lblBrandSub.Name = "lblBrandSub";
        lblBrandSub.Size = new System.Drawing.Size(155, 15);
        lblBrandSub.TabIndex = 2;
        lblBrandSub.Text = "School Clinic Management";
        // 
        // lblBrandTitle
        // 
        lblBrandTitle.AutoSize = true;
        lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        lblBrandTitle.ForeColor = System.Drawing.Color.White;
        lblBrandTitle.Location = new System.Drawing.Point(66, 20);
        lblBrandTitle.Name = "lblBrandTitle";
        lblBrandTitle.Size = new System.Drawing.Size(130, 25);
        lblBrandTitle.TabIndex = 1;
        lblBrandTitle.Text = "SCMS PORTAL";
        // 
        // picLogo
        // 
        picLogo.BackColor = System.Drawing.Color.Transparent;
        picLogo.Location = new System.Drawing.Point(20, 22);
        picLogo.Name = "picLogo";
        picLogo.Size = new System.Drawing.Size(38, 38);
        picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        picLogo.TabIndex = 0;
        picLogo.TabStop = false;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlContent.Location = new System.Drawing.Point(260, 0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new System.Drawing.Size(1090, 729);
        pnlContent.TabIndex = 1;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        ClientSize = new System.Drawing.Size(1350, 729);
        Controls.Add(pnlContent);
        Controls.Add(pnlSidebar);
        Font = new System.Drawing.Font("Segoe UI", 9F);
        MinimumSize = new System.Drawing.Size(1150, 720);
        Name = "MainForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "School Clinic Management System (SCMS)";
        WindowState = System.Windows.Forms.FormWindowState.Maximized;
        pnlSidebar.ResumeLayout(false);
        pnlProfile.ResumeLayout(false);
        pnlProfile.PerformLayout();
        pnlLogout.ResumeLayout(false);
        pnlBrand.ResumeLayout(false);
        pnlBrand.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlSidebar;
    private System.Windows.Forms.Panel pnlBrand;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblBrandTitle;
    private System.Windows.Forms.Label lblBrandSub;
    private System.Windows.Forms.Panel pnlNav;
    private System.Windows.Forms.Panel pnlProfile;
    private System.Windows.Forms.Label lblNurseName;
    private System.Windows.Forms.Label lblNurseRole;
    private System.Windows.Forms.Panel pnlLogout;
    private System.Windows.Forms.Button btnLogout;
    private System.Windows.Forms.Panel pnlContent;
}
