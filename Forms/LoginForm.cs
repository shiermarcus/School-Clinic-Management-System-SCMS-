using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SCMS_WinForms.Data;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class LoginForm : Form
{
    private readonly ClinicService _service;
    private TextBox txtUsername = null!;
    private TextBox txtPassword = null!;
    private Button btnLogin = null!;
    private Label lblError = null!;

    public UserAccount? CurrentUser { get; private set; }

    public LoginForm(ClinicService? service = null)
    {
        _service = service ?? new ClinicService(new ClinicDatabase());
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Text = "Login - School Clinic Management System";
        this.Size = new Size(480, 560);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = AppColors.BgMain;
        this.Font = AppColors.BodyFont;

        // Set window icon (title bar top-left corner)
        AppColors.ApplyAppIcon(this);

        // Card Container
        var card = new Panel
        {
            Size = new Size(400, 470),
            Location = new Point(32, 25),
            BackColor = Color.White
        };
        card.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        // Header Icon & Title
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 130,
            BackColor = AppColors.SidebarBg
        };

        var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo-web.png");
        Control headerIcon;
        if (File.Exists(logoPath))
        {
            var picLogo = new PictureBox
            {
                Size = new Size(50, 50),
                Location = new Point(175, 10),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            picLogo.Image = Image.FromFile(logoPath);
            headerIcon = picLogo;
        }
        else
        {
            headerIcon = new Label
            {
                Text = "+",
                Font = new Font("Segoe UI", 28f, FontStyle.Bold),
                ForeColor = AppColors.Primary,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(50, 45),
                Location = new Point(175, 12)
            };
        }

        var lblTitle = new Label
        {
            Text = "SCMS PORTAL",
            Font = new Font("Segoe UI", 15f, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Bottom,
            Height = 32
        };

        var lblSub = new Label
        {
            Text = "School Clinic Management System",
            Font = new Font("Segoe UI", 9f, FontStyle.Regular),
            ForeColor = AppColors.TextLight,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Bottom,
            Height = 25
        };

        pnlHeader.Controls.Add(headerIcon);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        card.Controls.Add(pnlHeader);

        // Body Elements
        int y = 150;

        var lblUser = new Label
        {
            Text = "Username",
            Font = AppColors.TitleFont,
            ForeColor = AppColors.TextMain,
            Location = new Point(35, y),
            AutoSize = true
        };
        card.Controls.Add(lblUser);

        y += 24;
        txtUsername = new TextBox
        {
            Location = new Point(35, y),
            Size = new Size(330, 32),
            Font = new Font("Segoe UI", 11f),
            Text = "admin"
        };
        card.Controls.Add(txtUsername);

        y += 45;
        var lblPass = new Label
        {
            Text = "Password",
            Font = AppColors.TitleFont,
            ForeColor = AppColors.TextMain,
            Location = new Point(35, y),
            AutoSize = true
        };
        card.Controls.Add(lblPass);

        y += 24;
        txtPassword = new TextBox
        {
            Location = new Point(35, y),
            Size = new Size(330, 32),
            Font = new Font("Segoe UI", 11f),
            UseSystemPasswordChar = true,
            Text = "admin123"
        };
        card.Controls.Add(txtPassword);

        y += 40;
        lblError = new Label
        {
            Text = "",
            ForeColor = AppColors.Danger,
            Font = AppColors.SmallFont,
            Location = new Point(35, y),
            Size = new Size(330, 20),
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false
        };
        card.Controls.Add(lblError);

        y += 25;
        btnLogin = new Button
        {
            Text = "Log In",
            Location = new Point(35, y),
            Size = new Size(330, 42)
        };
        AppColors.StylePrimaryButton(btnLogin);
        btnLogin.Click += BtnLogin_Click;
        card.Controls.Add(btnLogin);

        y += 50;
        var lblDemo = new Label
        {
            Text = "Default: admin / admin123  •  nurse / nurse123",
            Font = AppColors.SmallFont,
            ForeColor = AppColors.TextMuted,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(35, y),
            Size = new Size(330, 20)
        };
        card.Controls.Add(lblDemo);

        this.Controls.Add(card);
        this.AcceptButton = btnLogin;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        string u = txtUsername.Text.Trim();
        string p = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
        {
            lblError.Text = "Please enter username and password.";
            lblError.Visible = true;
            return;
        }

        var user = _service.Authenticate(u, p);
        if (user != null)
        {
            if (!user.IsActive)
            {
                lblError.Text = "This account is inactive. Please contact Admin.";
                lblError.Visible = true;
                return;
            }

            CurrentUser = user;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        else
        {
            lblError.Text = "Invalid username or password.";
            lblError.Visible = true;
            txtPassword.SelectAll();
            txtPassword.Focus();
        }
    }
}
