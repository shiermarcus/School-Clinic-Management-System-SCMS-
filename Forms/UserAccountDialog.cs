using System;
using System.Drawing;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;

namespace SCMS_WinForms.Forms;

public partial class UserAccountDialog : Form
{
    public UserAccount Account { get; private set; }
    private readonly bool _isEdit;

    public UserAccountDialog() : this(null)
    {
    }

    public UserAccountDialog(UserAccount? existing = null)
    {
        _isEdit = existing != null;
        Account = existing != null
            ? new UserAccount
            {
                Id = existing.Id,
                Username = existing.Username,
                Password = existing.Password,
                FullName = existing.FullName,
                Role = existing.Role,
                IsActive = existing.IsActive,
                CreatedAt = existing.CreatedAt
            }
            : new UserAccount { Role = "Nurse", IsActive = true };

        InitializeComponent();
        ConfigureRuntime();
    }

    private void ConfigureRuntime()
    {
        this.Text = _isEdit ? "Edit Staff / Nurse Account" : "Add New Staff / Nurse Account";
        this.BackColor = AppColors.BgMain;
        this.Font = AppColors.BodyFont;
        AppColors.ApplyAppIcon(this);

        lblFullName.Font = AppColors.TitleFont;
        lblUser.Font = AppColors.TitleFont;
        lblPass.Font = AppColors.TitleFont;
        lblRole.Font = AppColors.TitleFont;
        chkActive.Font = AppColors.BodyBoldFont;

        lblPass.Text = _isEdit ? "Password (leave blank to keep current)" : "Password *";
        txtFullName.Text = Account.FullName;
        txtUsername.Text = Account.Username;
        txtPassword.PlaceholderText = _isEdit ? "•••••••• (Unchanged)" : "Enter password";

        if (_isEdit && Account.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            if (!cmbRole.Items.Contains("Admin")) cmbRole.Items.Add("Admin");
        }

        cmbRole.SelectedItem = Account.Role;
        if (cmbRole.SelectedIndex < 0) cmbRole.SelectedIndex = 0;
        chkActive.Checked = Account.IsActive;

        // --- Protect the Admin (Administrator/Doctor) account ---
        // Hide Role and Active controls so the primary admin cannot be downgraded/deactivated
        bool isAdminAccount = _isEdit && Account.Username.Equals("admin", StringComparison.OrdinalIgnoreCase);
        if (isAdminAccount)
        {
            lblRole.Visible  = false;
            cmbRole.Visible  = false;
            chkActive.Visible = false;
        }

        AppColors.StylePrimaryButton(btnSave);
        AppColors.StyleSecondaryButton(btnCancel);

        btnSave.Click += BtnSave_Click;
        btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        string fn = txtFullName.Text.Trim();
        string u = txtUsername.Text.Trim();
        string p = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(fn))
        {
            ClinicMessage.Show("Please enter the user's Full Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFullName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(u))
        {
            ClinicMessage.Show("Please enter a Username.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtUsername.Focus();
            return;
        }

        if (!_isEdit && string.IsNullOrWhiteSpace(p))
        {
            ClinicMessage.Show("Please enter a Password for the new account.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Focus();
            return;
        }

        Account.FullName = fn;
        Account.Username = u;
        if (!string.IsNullOrWhiteSpace(p))
        {
            Account.Password = p;
        }
        Account.Role = cmbRole.SelectedItem?.ToString() ?? "Nurse";
        Account.IsActive = chkActive.Checked;

        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private void lblFullName_Click(object sender, EventArgs e)
    {

    }
}
