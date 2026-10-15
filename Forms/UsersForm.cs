using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class UsersForm : UserControl
{
    private readonly ClinicService _service;
    private TextBox txtSearch = null!;
    private ComboBox cmbRoleFilter = null!;
    private Button btnRefresh = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnDelete = null!;
    private Label lblCount = null!;
    private DataGridView gridUsers = null!;

    public UsersForm(ClinicService service)
    {
        _service = service;
        InitializeComponent();
        LoadUsers();
    }

    private void InitializeComponent()
    {
        this.Dock = DockStyle.Fill;
        this.BackColor = AppColors.BgMain;
        this.Font = AppColors.BodyFont;
        this.Padding = new Padding(28, 24, 28, 24);

        // 1. TOP HEADER PANEL
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 65,
            BackColor = AppColors.BgMain
        };

        var lblTitle = new Label
        {
            Text = "Staff & Nurse Accounts Management",
            Font = AppColors.HeaderFont,
            ForeColor = AppColors.TextMain,
            Location = new Point(0, 4),
            AutoSize = true
        };

        var lblSub = new Label
        {
            Text = "Manage school clinic staff logins, nurse accounts, roles, and access credentials",
            Font = AppColors.SmallFont,
            ForeColor = AppColors.TextMuted,
            Location = new Point(2, 34),
            AutoSize = true
        };

        lblCount = new Label
        {
            Text = "Total: 0 accounts",
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            ForeColor = AppColors.Primary,
            BackColor = AppColors.PrimaryLight,
            Padding = new Padding(12, 6, 12, 6),
            Location = new Point(pnlHeader.Width - 160, 10),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            AutoSize = true
        };

        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(lblSub);
        pnlHeader.Controls.Add(lblCount);

        // 2. TOOLBAR
        var pnlToolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 54,
            BackColor = AppColors.BgMain,
            Padding = new Padding(0, 6, 0, 10)
        };

        txtSearch = new TextBox
        {
            Location = new Point(0, 8),
            Size = new Size(220, 32),
            Font = new Font("Segoe UI", 10f),
            PlaceholderText = "🔍  Search username, name..."
        };
        txtSearch.TextChanged += (s, e) => FilterData();

        cmbRoleFilter = new ComboBox
        {
            Location = new Point(230, 8),
            Size = new Size(135, 32),
            Font = new Font("Segoe UI", 9.5f),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbRoleFilter.Items.AddRange(new object[] { "All Roles", "Admin", "Nurse", "Staff" });
        cmbRoleFilter.SelectedIndex = 0;
        cmbRoleFilter.SelectedIndexChanged += (s, e) => FilterData();

        btnRefresh = new Button
        {
            Text = "🔄 Refresh",
            Location = new Point(375, 7),
            Size = new Size(88, 33)
        };
        AppColors.StyleSecondaryButton(btnRefresh);
        btnRefresh.Click += (s, e) => LoadUsers();

        pnlToolbar.Controls.Add(txtSearch);
        pnlToolbar.Controls.Add(cmbRoleFilter);
        pnlToolbar.Controls.Add(btnRefresh);

        // Right Action Buttons
        var pnlActionsRight = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Height = 44,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = AppColors.BgMain
        };

        btnDelete = new Button { Text = "🗑️ Delete", Size = new Size(88, 33), Margin = new Padding(4, 7, 0, 0) };
        AppColors.StyleDangerButton(btnDelete);
        btnDelete.Click += BtnDelete_Click;

        btnEdit = new Button { Text = "✏️ Edit Account", Size = new Size(115, 33), Margin = new Padding(4, 7, 0, 0) };
        AppColors.StyleSecondaryButton(btnEdit);
        btnEdit.Click += BtnEdit_Click;

        btnAdd = new Button { Text = "➕ Add Account", Size = new Size(130, 33), Margin = new Padding(4, 7, 0, 0) };
        AppColors.StylePrimaryButton(btnAdd);
        btnAdd.Click += BtnAdd_Click;

        pnlActionsRight.Controls.Add(btnDelete);
        pnlActionsRight.Controls.Add(btnEdit);
        pnlActionsRight.Controls.Add(btnAdd);
        pnlToolbar.Controls.Add(pnlActionsRight);

        // 3. TABLE CARD CONTAINER
        var pnlGridCard = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(1)
        };
        pnlGridCard.Paint += (s, e) =>
        {
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, pnlGridCard.Width - 1, pnlGridCard.Height - 1);
        };

        gridUsers = new DataGridView
        {
            Dock = DockStyle.Fill
        };
        AppColors.StyleGrid(gridUsers);
        SetupGridColumns();
        pnlGridCard.Controls.Add(gridUsers);

        // CRITICAL DOCKING SEQUENCE
        this.Controls.Add(pnlGridCard);
        this.Controls.Add(pnlToolbar);
        this.Controls.Add(pnlHeader);

        pnlHeader.SendToBack();
        pnlToolbar.SendToBack();
        pnlGridCard.BringToFront();
    }

    private void SetupGridColumns()
    {
        gridUsers.AllowUserToResizeRows = false;
        gridUsers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        gridUsers.RowTemplate.Height = 50;
        gridUsers.Columns.Clear();

        gridUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColId",
            HeaderText = "ID",
            DataPropertyName = "Id",
            Width = 60,
            Visible = false
        });

        gridUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColUsername",
            HeaderText = "Username",
            DataPropertyName = "Username",
            FillWeight = 110,
            MinimumWidth = 100
        });

        gridUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColFullName",
            HeaderText = "Full Name / Title",
            DataPropertyName = "FullName",
            FillWeight = 180,
            MinimumWidth = 140
        });

        gridUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColRole",
            HeaderText = "Role",
            DataPropertyName = "Role",
            FillWeight = 90,
            MinimumWidth = 80
        });

        gridUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColStatus",
            HeaderText = "Account Status",
            DataPropertyName = "StatusText",
            FillWeight = 100,
            MinimumWidth = 90
        });

        gridUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColCreatedAt",
            HeaderText = "Date Created",
            DataPropertyName = "CreatedAtText",
            FillWeight = 110,
            MinimumWidth = 100
        });

        gridUsers.CellFormatting += GridUsers_CellFormatting;
    }

    private void GridUsers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;

        // Color role column
        if (gridUsers.Columns[e.ColumnIndex].Name == "ColRole" && e.Value != null)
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
        if (gridUsers.Columns[e.ColumnIndex].Name == "ColStatus" && e.Value != null)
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
        if (gridUsers.CurrentRow == null)
        {
            MessageBox.Show("Please select an account to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int userId = Convert.ToInt32(gridUsers.CurrentRow.Cells["ColId"].Value);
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
        if (gridUsers.CurrentRow == null)
        {
            MessageBox.Show("Please select an account to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int userId = Convert.ToInt32(gridUsers.CurrentRow.Cells["ColId"].Value);
        string username = gridUsers.CurrentRow.Cells["ColUsername"].Value?.ToString() ?? "";
        string fullName = gridUsers.CurrentRow.Cells["ColFullName"].Value?.ToString() ?? "";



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

public class UserAccountDialog : Form
{
    public UserAccount Account { get; private set; }
    private readonly bool _isEdit;

    private TextBox txtFullName = null!;
    private TextBox txtUsername = null!;
    private TextBox txtPassword = null!;
    private ComboBox cmbRole = null!;
    private CheckBox chkActive = null!;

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
    }

    private void InitializeComponent()
    {
        this.Text = _isEdit ? "Edit Staff / Nurse Account" : "Add New Staff / Nurse Account";
        this.Size = new Size(460, 480);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = AppColors.BgMain;
        this.Font = AppColors.BodyFont;
        AppColors.ApplyAppIcon(this);

        var pnlContainer = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 20, 24, 20),
            BackColor = Color.White
        };

        int y = 15;

        // Full Name
        var lblFullName = new Label { Text = "Full Name & Title *", Location = new Point(24, y), AutoSize = true, Font = AppColors.TitleFont };
        y += 24;
        txtFullName = new TextBox
        {
            Location = new Point(24, y),
            Size = new Size(395, 30),
            Font = new Font("Segoe UI", 10f),
            PlaceholderText = "e.g. Nurse Sarah Dela Cruz, RN",
            Text = Account.FullName
        };
        y += 42;

        // Username
        var lblUser = new Label { Text = "Username *", Location = new Point(24, y), AutoSize = true, Font = AppColors.TitleFont };
        y += 24;
        txtUsername = new TextBox
        {
            Location = new Point(24, y),
            Size = new Size(395, 30),
            Font = new Font("Segoe UI", 10f),
            PlaceholderText = "e.g. nurse_sarah",
            Text = Account.Username
        };
        y += 42;

        // Password
        var lblPass = new Label
        {
            Text = _isEdit ? "Password (leave blank to keep current)" : "Password *",
            Location = new Point(24, y),
            AutoSize = true,
            Font = AppColors.TitleFont
        };
        y += 24;
        txtPassword = new TextBox
        {
            Location = new Point(24, y),
            Size = new Size(395, 30),
            Font = new Font("Segoe UI", 10f),
            UseSystemPasswordChar = true,
            PlaceholderText = _isEdit ? "•••••••• (Unchanged)" : "Enter password"
        };
        y += 42;

        // Role
        var lblRole = new Label { Text = "Role / Permission Level *", Location = new Point(24, y), AutoSize = true, Font = AppColors.TitleFont };
        y += 24;
        cmbRole = new ComboBox
        {
            Location = new Point(24, y),
            Size = new Size(200, 30),
            Font = new Font("Segoe UI", 9.5f),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbRole.Items.AddRange(new object[] { "Nurse", "Admin", "Staff" });
        cmbRole.SelectedItem = Account.Role;
        if (cmbRole.SelectedIndex < 0) cmbRole.SelectedIndex = 0;

        chkActive = new CheckBox
        {
            Text = "Account is Active",
            Location = new Point(245, y + 4),
            AutoSize = true,
            Checked = Account.IsActive,
            Font = AppColors.BodyBoldFont
        };
        y += 55;

        // Bottom Action Buttons
        var btnSave = new Button { Text = "💾 Save Account", Location = new Point(285, y), Size = new Size(134, 38) };
        AppColors.StylePrimaryButton(btnSave);
        btnSave.Click += BtnSave_Click;

        var btnCancel = new Button { Text = "Cancel", Location = new Point(185, y), Size = new Size(90, 38) };
        AppColors.StyleSecondaryButton(btnCancel);
        btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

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

        this.Controls.Add(pnlContainer);
        this.AcceptButton = btnSave;
        this.CancelButton = btnCancel;
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        string fn = txtFullName.Text.Trim();
        string u = txtUsername.Text.Trim();
        string p = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(fn))
        {
            MessageBox.Show("Please enter the user's Full Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtFullName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(u))
        {
            MessageBox.Show("Please enter a Username.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtUsername.Focus();
            return;
        }

        if (!_isEdit && string.IsNullOrWhiteSpace(p))
        {
            MessageBox.Show("Please enter a Password for the new account.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
}
