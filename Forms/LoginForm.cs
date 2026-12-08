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
        AddAboutLink();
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

    // Finds a label anywhere on the form whose text contains the given text
    private static Label? FindLabelContaining(Control root, string text)
    {
        foreach (Control c in root.Controls)
        {
            if (c is Label l && l.Text.Contains(text, StringComparison.OrdinalIgnoreCase))
                return l;

            var found = FindLabelContaining(c, text);
            if (found != null) return found;
        }
        return null;
    }

    // "About Us" text link, placed where the "Default: admin / ..." line used to be
    private void AddAboutLink()
    {
        var defaults = FindLabelContaining(this, "Default:");

        Control host;
        int top;
        if (defaults != null)
        {
            host = defaults.Parent ?? this;
            top = defaults.Top;
            host.Controls.Remove(defaults);   // remove the default accounts text
            defaults.Dispose();
        }
        else
        {
            host = btnLogin.Parent ?? this;
            top = btnLogin.Bottom + 12;
        }

        var link = new Label
        {
            Text = "About Us",
            AutoSize = true,
            Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            ForeColor = AppColors.Primary,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand,
            Anchor = AnchorStyles.Top
        };

        link.MouseEnter += (s, e) => link.Font = new Font(link.Font, FontStyle.Bold | FontStyle.Underline);
        link.MouseLeave += (s, e) => link.Font = new Font(link.Font, FontStyle.Bold);
        link.Click += (s, e) =>
        {
            using var about = new AboutForm();
            about.ShowDialog(this);
        };

        host.Controls.Add(link);

        // Center it under the Login button
        link.Top = top;
        link.Left = btnLogin.Left + (btnLogin.Width - link.PreferredWidth) / 2;
        link.BringToFront();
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

    private void lblPass_Click(object sender, EventArgs e)
    {

    }

    private void txtPassword_TextChanged(object sender, EventArgs e)
    {

    }

    private void lblUser_Click(object sender, EventArgs e)
    {

    }
}
