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
        pnlSidebar = new Panel();
        pnlNav = new Panel();
        pnlProfile = new Panel();
        lblNurseRole = new Label();
        lblNurseName = new Label();
        pnlLogout = new Panel();
        btnLogout = new Button();
        pnlBrand = new Panel();
        lblBrandSub = new Label();
        lblBrandTitle = new Label();
        picLogo = new PictureBox();
        pnlContent = new Panel();
        pnlSidebar.SuspendLayout();
        pnlProfile.SuspendLayout();
        pnlLogout.SuspendLayout();
        pnlBrand.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        SuspendLayout();
        // 
        // pnlSidebar
        // 
        pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
        pnlSidebar.Controls.Add(pnlNav);
        pnlSidebar.Controls.Add(pnlProfile);
        pnlSidebar.Controls.Add(pnlLogout);
        pnlSidebar.Controls.Add(pnlBrand);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Location = new Point(0, 0);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new Size(260, 729);
        pnlSidebar.TabIndex = 0;
        // 
        // pnlNav
        // 
        pnlNav.BackColor = Color.FromArgb(15, 23, 42);
        pnlNav.Dock = DockStyle.Fill;
        pnlNav.Location = new Point(0, 85);
        pnlNav.Name = "pnlNav";
        pnlNav.Padding = new Padding(12, 14, 12, 14);
        pnlNav.Size = new Size(260, 504);
        pnlNav.TabIndex = 3;
        // 
        // pnlProfile
        // 
        pnlProfile.BackColor = Color.FromArgb(30, 41, 59);
        pnlProfile.Controls.Add(lblNurseRole);
        pnlProfile.Controls.Add(lblNurseName);
        pnlProfile.Dock = DockStyle.Bottom;
        pnlProfile.Location = new Point(0, 589);
        pnlProfile.Name = "pnlProfile";
        pnlProfile.Padding = new Padding(15, 12, 15, 12);
        pnlProfile.Size = new Size(260, 75);
        pnlProfile.TabIndex = 1;
        // 
        // lblNurseRole
        // 
        lblNurseRole.AutoSize = true;
        lblNurseRole.Font = new Font("Segoe UI", 8.5F);
        lblNurseRole.ForeColor = Color.FromArgb(148, 163, 184);
        lblNurseRole.Location = new Point(15, 42);
        lblNurseRole.Name = "lblNurseRole";
        lblNurseRole.Size = new Size(125, 15);
        lblNurseRole.TabIndex = 1;
        lblNurseRole.Text = "       On Duty  •  Admin";
        // 
        // lblNurseName
        // 
        lblNurseName.AutoSize = true;
        lblNurseName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblNurseName.ForeColor = Color.White;
        lblNurseName.Location = new Point(15, 14);
        lblNurseName.Name = "lblNurseName";
        lblNurseName.Size = new Size(94, 17);
        lblNurseName.TabIndex = 0;
        lblNurseName.Text = "Administrator";
        // 
        // pnlLogout
        // 
        pnlLogout.BackColor = Color.FromArgb(15, 23, 42);
        pnlLogout.Controls.Add(btnLogout);
        pnlLogout.Dock = DockStyle.Bottom;
        pnlLogout.Location = new Point(0, 664);
        pnlLogout.Name = "pnlLogout";
        pnlLogout.Padding = new Padding(16, 10, 16, 14);
        pnlLogout.Size = new Size(260, 65);
        pnlLogout.TabIndex = 2;
        // 
        // btnLogout
        // 
        btnLogout.BackColor = Color.FromArgb(24, 34, 58);
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.Dock = DockStyle.Fill;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLogout.ForeColor = Color.FromArgb(148, 163, 184);
        btnLogout.Location = new Point(16, 10);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(228, 41);
        btnLogout.TabIndex = 0;
        btnLogout.Text = "🚪   Sign Out";
        btnLogout.UseMnemonic = false;
        btnLogout.UseVisualStyleBackColor = false;
        // 
        // pnlBrand
        // 
        pnlBrand.BackColor = Color.FromArgb(15, 23, 42);
        pnlBrand.Controls.Add(lblBrandSub);
        pnlBrand.Controls.Add(lblBrandTitle);
        pnlBrand.Controls.Add(picLogo);
        pnlBrand.Dock = DockStyle.Top;
        pnlBrand.Location = new Point(0, 0);
        pnlBrand.Name = "pnlBrand";
        pnlBrand.Padding = new Padding(20, 16, 20, 10);
        pnlBrand.Size = new Size(260, 85);
        pnlBrand.TabIndex = 0;
        // 
        // lblBrandSub
        // 
        lblBrandSub.AutoSize = true;
        lblBrandSub.Font = new Font("Segoe UI", 8.5F);
        lblBrandSub.ForeColor = Color.FromArgb(148, 163, 184);
        lblBrandSub.Location = new Point(67, 43);
        lblBrandSub.Name = "lblBrandSub";
        lblBrandSub.Size = new Size(150, 15);
        lblBrandSub.TabIndex = 2;
        lblBrandSub.Text = "School Clinic Management";
        // 
        // lblBrandTitle
        // 
        lblBrandTitle.AutoSize = true;
        lblBrandTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblBrandTitle.ForeColor = Color.White;
        lblBrandTitle.Location = new Point(66, 20);
        lblBrandTitle.Name = "lblBrandTitle";
        lblBrandTitle.Size = new Size(134, 25);
        lblBrandTitle.TabIndex = 1;
        lblBrandTitle.Text = "SCMS PORTAL";
        // 
        // picLogo
        // 
        picLogo.BackColor = Color.Transparent;
        picLogo.Location = new Point(20, 22);
        picLogo.Name = "picLogo";
        picLogo.Size = new Size(38, 38);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabIndex = 0;
        picLogo.TabStop = false;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(248, 250, 252);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(260, 0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1090, 729);
        pnlContent.TabIndex = 1;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(1350, 729);
        Controls.Add(pnlContent);
        Controls.Add(pnlSidebar);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1150, 720);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "School Clinic Management System (SCMS)";
        WindowState = FormWindowState.Maximized;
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
