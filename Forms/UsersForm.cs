using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class UsersForm : UserControl
{
    private readonly ClinicService? _service;

    public UsersForm()
    {
        InitializeComponent();
    }

    public UsersForm(ClinicService service) : this()
    {
        _service = service;
        ConfigureRuntime();
        LoadUsers();
    }

    private void ConfigureRuntime()
    {
        this.Dock = DockStyle.Fill;
        this.BackColor = AppColors.BgMain;
        this.Font = AppColors.BodyFont;
        this.Padding = new Padding(28, 24, 28, 24);

        pnlHeader.BackColor = AppColors.BgMain;
        lblTitle.Font = AppColors.HeaderFont;
        lblTitle.ForeColor = AppColors.TextMain;
        lblSub.Font = AppColors.SmallFont;
        lblSub.ForeColor = AppColors.TextMuted;
        lblCount.ForeColor = AppColors.Primary;
        lblCount.BackColor = AppColors.PrimaryLight;

        pnlToolbar.BackColor = AppColors.BgMain;
        pnlActionsRight.BackColor = AppColors.BgMain;

        AppColors.StyleDangerButton(btnDelete);
        AppColors.StyleSecondaryButton(btnEdit);
        AppColors.StylePrimaryButton(btnAdd);
        btnAdd.Height = 36;
        btnEdit.Height = 36;
        btnDelete.Height = 36;

        gridUsers.SelectionChanged += (s, e) =>
        {
            if (gridUsers.SelectedRows.Count > 0 && gridUsers.SelectedRows[0].Tag is UserAccount u)
                btnDelete.Enabled = !u.Username.Equals("admin", StringComparison.OrdinalIgnoreCase);
            else
                btnDelete.Enabled = true;
        };

        pnlGridCard.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlGridCard.Width - 1, pnlGridCard.Height - 1);
        };

        AppColors.StyleGrid(gridUsers);

        txtSearch.TextChanged += (s, e) => FilterData();
        cmbRoleFilter.SelectedIndex = 0;
        cmbRoleFilter.SelectedIndexChanged += (s, e) => FilterData();

        btnAdd.Click += BtnAdd_Click;
        btnEdit.Click += BtnEdit_Click;
        btnDelete.Click += BtnDelete_Click;

        gridUsers.CellFormatting += GridUsers_CellFormatting;

        pnlHeader.SendToBack();
        pnlToolbar.SendToBack();
        pnlGridCard.BringToFront();
    }

    private void GridUsers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;

        // Color role column
        if (gridUsers.Columns[e.ColumnIndex].Name == "colRole" && e.Value != null)
        {
            var role = e.Value.ToString() ?? "";
            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle!.ForeColor = AppColors.Primary;
                e.CellStyle!.Font = new Font(gridUsers.Font, FontStyle.Bold);
            }
            else if (role.Equals("Nurse", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle!.ForeColor = AppColors.Success;
                e.CellStyle!.Font = new Font(gridUsers.Font, FontStyle.Bold);
            }
        }

        // Color status column
        if (gridUsers.Columns[e.ColumnIndex].Name == "colStatus" && e.Value != null)
        {
            var status = e.Value.ToString() ?? "";
            if (status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle!.ForeColor = AppColors.Success;
                e.CellStyle!.Font = new Font(gridUsers.Font, FontStyle.Bold);
            }
            else
            {
                e.CellStyle!.ForeColor = AppColors.Danger;
                e.CellStyle!.Font = new Font(gridUsers.Font, FontStyle.Bold);
            }
        }
    }

    public void LoadUsers()
    {
        FilterData();
    }

    private void FilterData()
    {
        if (_service == null) return;

        string? search = string.IsNullOrWhiteSpace(txtSearch.Text) ? null : txtSearch.Text.Trim();
        string? role = cmbRoleFilter.SelectedItem?.ToString();

        var users = _service.GetAllUsers(search, role);

        var data = users.Select(u => new
        {
            u.Id,
            u.Username,
            u.FullName,
            u.Role,
            StatusText = u.IsActive ? "Active" : "Inactive",
            CreatedAtText = u.CreatedAt.ToString("yyyy-MM-dd")
        }).ToList();

        gridUsers.DataSource = data;
        lblCount.Text = $"Total: {data.Count} account(s)";
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;

        using var dlg = new UserAccountDialog();
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            // Check username uniqueness
            var existing = _service.GetUserByUsername(dlg.Account.Username);
            if (existing != null)
            {
                MessageBox.Show($"The username '{dlg.Account.Username}' is already taken. Please choose another.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _service.CreateUser(dlg.Account);
            MessageBox.Show($"Account for '{dlg.Account.FullName}' ({dlg.Account.Role}) has been created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;

        if (gridUsers.CurrentRow == null)
        {
            MessageBox.Show("Please select an account to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int userId = Convert.ToInt32(gridUsers.CurrentRow.Cells["colId"].Value);
        var user = _service.GetUserById(userId);
        if (user == null) return;

        using var dlg = new UserAccountDialog(user);
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            // Check username uniqueness if changed
            var existing = _service.GetUserByUsername(dlg.Account.Username);
            if (existing != null && existing.Id != user.Id)
            {
                MessageBox.Show($"The username '{dlg.Account.Username}' is already in use by another account.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _service.UpdateUser(dlg.Account);
            MessageBox.Show("Account details have been updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;

        if (gridUsers.CurrentRow == null)
        {
            MessageBox.Show("Please select an account to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int userId = Convert.ToInt32(gridUsers.CurrentRow.Cells["colId"].Value);
        string username = gridUsers.CurrentRow.Cells["colUsername"].Value?.ToString() ?? "";
        string fullName = gridUsers.CurrentRow.Cells["colFullName"].Value?.ToString() ?? "";

        if (username.Equals("admin", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("The primary 'admin' system account cannot be deleted.", "Action Restricted", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var res = MessageBox.Show($"Are you sure you want to delete the account for '{fullName}' (@{username})?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (res == DialogResult.Yes)
        {
            _service.DeleteUser(userId);
            MessageBox.Show("Account removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }
    }
}
