using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using SCMS_WinForms.Data;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

[System.ComponentModel.DesignerCategory("Form")]
public partial class LoginForm : Form
{
    private readonly ClinicService _service;

    public UserAccount? CurrentUser { get; private set; }

    // Parameterless ctor required by the WinForms designer at design-time
    public LoginForm() : this(null)
    {
    }

    public LoginForm(ClinicService? service)
    {
        _service = service ?? new ClinicService(new ClinicDatabase());
        InitializeComponent();
        ConfigureRuntimeElements();
    }

    private void ConfigureRuntimeElements()
    {
        AppColors.ApplyAppIcon(this);

        // Load logo dynamically if present
        var logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo-web.png");
        if (File.Exists(logoPath))
        {
            try
            {
                picLogo.Image = Image.FromFile(logoPath);
            }
            catch
            {
                // Fallback to empty if file lock/issue
            }
        }
    }

    private void Card_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(AppColors.CardBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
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

    private void label1_Click(object sender, EventArgs e)
    {

    }

    private void label2_Click(object sender, EventArgs e)
    {

    }
}
