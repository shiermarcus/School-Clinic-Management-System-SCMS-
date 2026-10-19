namespace SCMS_WinForms.Forms;

partial class LoginForm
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
        card = new System.Windows.Forms.Panel();
        lblDemo = new System.Windows.Forms.Label();
        btnLogin = new System.Windows.Forms.Button();
        lblError = new System.Windows.Forms.Label();
        txtPassword = new System.Windows.Forms.TextBox();
        lblPass = new System.Windows.Forms.Label();
        txtUsername = new System.Windows.Forms.TextBox();
        lblUser = new System.Windows.Forms.Label();
        pnlHeader = new System.Windows.Forms.Panel();
        picLogo = new System.Windows.Forms.PictureBox();
        lblTitle = new System.Windows.Forms.Label();
        lblSub = new System.Windows.Forms.Label();
        card.SuspendLayout();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        SuspendLayout();
        // 
        // card
        // 
        card.BackColor = System.Drawing.Color.White;
        card.Controls.Add(lblDemo);
        card.Controls.Add(btnLogin);
        card.Controls.Add(lblError);
        card.Controls.Add(txtPassword);
        card.Controls.Add(lblPass);
        card.Controls.Add(txtUsername);
        card.Controls.Add(lblUser);
        card.Controls.Add(pnlHeader);
        card.Location = new System.Drawing.Point(32, 25);
        card.Name = "card";
        card.Size = new System.Drawing.Size(400, 470);
        card.TabIndex = 0;
        card.Paint += Card_Paint;
        // 
        // lblDemo
        // 
        lblDemo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblDemo.ForeColor = System.Drawing.Color.FromArgb(112, 90, 98);
        lblDemo.Location = new System.Drawing.Point(35, 414);
        lblDemo.Name = "lblDemo";
        lblDemo.Size = new System.Drawing.Size(330, 20);
        lblDemo.TabIndex = 7;
        lblDemo.Text = "Default: admin / admin123  •  nurse / nurse123";
        lblDemo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = System.Drawing.Color.FromArgb(136, 14, 30);
        btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnLogin.ForeColor = System.Drawing.Color.White;
        btnLogin.Location = new System.Drawing.Point(35, 364);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new System.Drawing.Size(330, 42);
        btnLogin.TabIndex = 6;
        btnLogin.Text = "Log In";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += BtnLogin_Click;
        // 
        // lblError
        // 
        lblError.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblError.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        lblError.Location = new System.Drawing.Point(35, 339);
        lblError.Name = "lblError";
        lblError.Size = new System.Drawing.Size(330, 20);
        lblError.TabIndex = 5;
        lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        lblError.Visible = false;
        // 
        // txtPassword
        // 
        txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
        txtPassword.Location = new System.Drawing.Point(35, 283);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new System.Drawing.Size(330, 27);
        txtPassword.TabIndex = 4;
        txtPassword.Text = "admin123";
        txtPassword.UseSystemPasswordChar = true;
        // 
        // lblPass
        // 
        lblPass.AutoSize = true;
        lblPass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        lblPass.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblPass.Location = new System.Drawing.Point(35, 259);
        lblPass.Name = "lblPass";
        lblPass.Size = new System.Drawing.Size(73, 19);
        lblPass.TabIndex = 3;
        lblPass.Text = "Password";
        // 
        // txtUsername
        // 
        txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F);
        txtUsername.Location = new System.Drawing.Point(35, 214);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new System.Drawing.Size(330, 27);
        txtUsername.TabIndex = 2;
        txtUsername.Text = "admin";
        // 
        // lblUser
        // 
        lblUser.AutoSize = true;
        lblUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        lblUser.ForeColor = System.Drawing.Color.FromArgb(26, 10, 15);
        lblUser.Location = new System.Drawing.Point(35, 190);
        lblUser.Name = "lblUser";
        lblUser.Size = new System.Drawing.Size(76, 19);
        lblUser.TabIndex = 1;
        lblUser.Text = "Username";
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(36, 12, 18);
        pnlHeader.Controls.Add(picLogo);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(400, 130);
        pnlHeader.TabIndex = 0;
        // 
        // picLogo
        // 
        picLogo.BackColor = System.Drawing.Color.Transparent;
        picLogo.Location = new System.Drawing.Point(175, 10);
        picLogo.Name = "picLogo";
        picLogo.Size = new System.Drawing.Size(50, 50);
        picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        picLogo.TabIndex = 0;
        picLogo.TabStop = false;
        // 
        // lblTitle
        // 
        lblTitle.Dock = System.Windows.Forms.DockStyle.Bottom;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        lblTitle.ForeColor = System.Drawing.Color.White;
        lblTitle.Location = new System.Drawing.Point(0, 73);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new System.Drawing.Size(400, 32);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "SCMS PORTAL";
        lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblSub
        // 
        lblSub.Dock = System.Windows.Forms.DockStyle.Bottom;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(160, 140, 148);
        lblSub.Location = new System.Drawing.Point(0, 105);
        lblSub.Name = "lblSub";
        lblSub.Size = new System.Drawing.Size(400, 25);
        lblSub.TabIndex = 2;
        lblSub.Text = "School Clinic Management System";
        lblSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(250, 248, 249);
        ClientSize = new System.Drawing.Size(464, 521);
        Controls.Add(card);
        Font = new System.Drawing.Font("Segoe UI", 9.5F);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Login - School Clinic Management System";
        card.ResumeLayout(false);
        card.PerformLayout();
        pnlHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel card;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSub;
    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.Label lblPass;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Label lblError;
    private System.Windows.Forms.Button btnLogin;
    private System.Windows.Forms.Label lblDemo;
}
