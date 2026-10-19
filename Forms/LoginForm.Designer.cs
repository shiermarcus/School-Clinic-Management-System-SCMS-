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
        card = new Panel();
        label2 = new Label();
        label1 = new Label();
        lblDemo = new Label();
        btnLogin = new Button();
        lblError = new Label();
        txtPassword = new TextBox();
        lblPass = new Label();
        txtUsername = new TextBox();
        lblUser = new Label();
        pnlHeader = new Panel();
        picLogo = new PictureBox();
        lblTitle = new Label();
        lblSub = new Label();
        card.SuspendLayout();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        SuspendLayout();
        // 
        // card
        // 
        card.BackColor = Color.White;
        card.Controls.Add(label2);
        card.Controls.Add(label1);
        card.Controls.Add(lblDemo);
        card.Controls.Add(btnLogin);
        card.Controls.Add(lblError);
        card.Controls.Add(txtPassword);
        card.Controls.Add(lblPass);
        card.Controls.Add(txtUsername);
        card.Controls.Add(lblUser);
        card.Controls.Add(pnlHeader);
        card.Location = new Point(32, 25);
        card.Name = "card";
        card.Size = new Size(400, 470);
        card.TabIndex = 0;
        card.Paint += Card_Paint;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(35, 178);
        label2.Name = "label2";
        label2.Size = new Size(272, 17);
        label2.TabIndex = 9;
        label2.Text = "Sign in to access the school clinic dashboard.";
        label2.Click += label2_Click;
        // 
        // label1
        // 
        label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        label1.Location = new Point(35, 145);
        label1.Name = "label1";
        label1.Size = new Size(180, 28);
        label1.TabIndex = 8;
        label1.Text = "Welcome Back";
        label1.Click += label1_Click;
        // 
        // lblDemo
        // 
        lblDemo.Font = new Font("Segoe UI", 8.5F);
        lblDemo.ForeColor = Color.FromArgb(112, 90, 98);
        lblDemo.Location = new Point(35, 434);
        lblDemo.Name = "lblDemo";
        lblDemo.Size = new Size(330, 20);
        lblDemo.TabIndex = 7;
        lblDemo.Text = "Default: admin / admin123  •  nurse / nurse123";
        lblDemo.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(136, 14, 30);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(35, 384);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(330, 42);
        btnLogin.TabIndex = 6;
        btnLogin.Text = "Log In";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += BtnLogin_Click;
        // 
        // lblError
        // 
        lblError.Font = new Font("Segoe UI", 8.5F);
        lblError.ForeColor = Color.FromArgb(220, 38, 38);
        lblError.Location = new Point(35, 359);
        lblError.Name = "lblError";
        lblError.Size = new Size(330, 20);
        lblError.TabIndex = 5;
        lblError.TextAlign = ContentAlignment.MiddleCenter;
        lblError.Visible = false;
        // 
        // txtPassword
        // 
        txtPassword.Font = new Font("Segoe UI", 11F);
        txtPassword.Location = new Point(35, 303);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(330, 27);
        txtPassword.TabIndex = 4;
        txtPassword.Text = "admin123";
        txtPassword.UseSystemPasswordChar = true;
        // 
        // lblPass
        // 
        lblPass.AutoSize = true;
        lblPass.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPass.ForeColor = Color.FromArgb(26, 10, 15);
        lblPass.Location = new Point(35, 279);
        lblPass.Name = "lblPass";
        lblPass.Size = new Size(73, 19);
        lblPass.TabIndex = 3;
        lblPass.Text = "Password";
        // 
        // txtUsername
        // 
        txtUsername.Font = new Font("Segoe UI", 11F);
        txtUsername.Location = new Point(35, 234);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(330, 27);
        txtUsername.TabIndex = 2;
        txtUsername.Text = "admin";
        // 
        // lblUser
        // 
        lblUser.AutoSize = true;
        lblUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblUser.ForeColor = Color.FromArgb(26, 10, 15);
        lblUser.Location = new Point(35, 210);
        lblUser.Name = "lblUser";
        lblUser.Size = new Size(76, 19);
        lblUser.TabIndex = 1;
        lblUser.Text = "Username";
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(36, 12, 18);
        pnlHeader.Controls.Add(picLogo);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(400, 130);
        pnlHeader.TabIndex = 0;
        // 
        // picLogo
        // 
        picLogo.BackColor = Color.Transparent;
        picLogo.Location = new Point(175, 10);
        picLogo.Name = "picLogo";
        picLogo.Size = new Size(50, 50);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabIndex = 0;
        picLogo.TabStop = false;
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Bottom;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(0, 73);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(400, 32);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "SCMS PORTAL";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblSub
        // 
        lblSub.Dock = DockStyle.Bottom;
        lblSub.Font = new Font("Segoe UI", 9F);
        lblSub.ForeColor = Color.FromArgb(160, 140, 148);
        lblSub.Location = new Point(0, 105);
        lblSub.Name = "lblSub";
        lblSub.Size = new Size(400, 25);
        lblSub.TabIndex = 2;
        lblSub.Text = "City College of Tagaytay Clinic Management";
        lblSub.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(250, 248, 249);
        ClientSize = new Size(464, 521);
        Controls.Add(card);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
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
    private Label label1;
    private Label label2;
}
