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

        // Rounded search box that matches the Inventory page, centered on the role dropdown
        StyleSearchBox();
        cmbRoleFilter.SizeChanged += (s, e) => SyncSearchHolder();
        cmbRoleFilter.LocationChanged += (s, e) => SyncSearchHolder();
        this.Load += (s, e) => SyncSearchHolder();
        this.VisibleChanged += (s, e) => SyncSearchHolder();

        // Docked panels stack from the back of the z-order to the front.
        // Header must be sent to the back LAST so the title sits above the search row.
        pnlToolbar.SendToBack();
        pnlHeader.SendToBack();
        pnlGridCard.BringToFront();
    }

    // ---------- rounded search box (same look as the Inventory page) ----------

    private Panel? _searchHolder;

    private static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private void StyleSearchBox()
    {
        var parent = txtSearch.Parent;
        if (parent == null) return;

        // Hide the old stand-alone magnifier picture (if the designer placed one next to the box)
        foreach (var pb in parent.Controls.OfType<PictureBox>().ToList())
            pb.Visible = false;

        const int iconW = 36;
        var oldLocation = txtSearch.Location;
        int tabIndex = txtSearch.TabIndex;

        var holder = new Panel
        {
            BackColor = Color.White,
            Size = new Size(260, 36),
            Location = oldLocation,
            Anchor = AnchorStyles.Top | AnchorStyles.Left,
            TabIndex = tabIndex
        };

        parent.Controls.Remove(txtSearch);
        txtSearch.BorderStyle = BorderStyle.None;
        txtSearch.BackColor = Color.White;
        txtSearch.Font = AppColors.BodyFont;
        txtSearch.PlaceholderText = "Search username, name...";
        txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;

        void LayoutInner()
        {
            txtSearch.Width = holder.Width - iconW - 12;
            txtSearch.Location = new Point(iconW + 4, Math.Max((holder.Height - txtSearch.Height) / 2, 0));
        }

        holder.Controls.Add(txtSearch);
        LayoutInner();

        holder.Resize += (s, e) =>
        {
            LayoutInner();
            using var path = RoundedRect(new Rectangle(0, 0, holder.Width, holder.Height), 10);
            var old = holder.Region;
            holder.Region = new Region(path);
            old?.Dispose();
            holder.Invalidate();
        };

        holder.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = RoundedRect(new Rectangle(0, 0, holder.Width - 1, holder.Height - 1), 10);
            using var pen = new Pen(AppColors.CardBorder, 1);
            e.Graphics.DrawPath(pen, path);

            // Magnifier icon drawn by hand (circle + handle), no icon font needed
            using var iconPen = new Pen(AppColors.TextMuted, 1.8f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            int cy = holder.Height / 2;
            var lens = new Rectangle(13, cy - 8, 11, 11);
            e.Graphics.DrawEllipse(iconPen, lens);
            e.Graphics.DrawLine(iconPen, lens.Right - 1, lens.Bottom - 1, lens.Right + 4, lens.Bottom + 4);
        };
        holder.Click += (s, e) => txtSearch.Focus();

        parent.Controls.Add(holder);
        _searchHolder = holder;

        // Apply the rounded shape now
        using (var path = RoundedRect(new Rectangle(0, 0, holder.Width, holder.Height), 10))
            holder.Region = new Region(path);

        SyncSearchHolder();
    }

    // Keeps the search box the same height as the role dropdown and centered on it
    private void SyncSearchHolder()
    {
        if (_searchHolder == null) return;

        // Role dropdown sits to the right of the search box; raise SearchGap to move it further right
        const int SearchGap = 20;
        int desiredLeft = _searchHolder.Right + SearchGap;
        if (cmbRoleFilter.Left != desiredLeft) cmbRoleFilter.Left = desiredLeft;

        int h = Math.Max(cmbRoleFilter.Height, 34);
        if (_searchHolder.Height != h) _searchHolder.Height = h;
        _searchHolder.Top = cmbRoleFilter.Top + (cmbRoleFilter.Height - h) / 2;

        // Make sure the toolbar is tall enough so the box is not cut off
        if (pnlToolbar.Dock == DockStyle.Top)
        {
            int need = Math.Max(_searchHolder.Bottom, cmbRoleFilter.Bottom) + 8;
            if (pnlToolbar.Height < need) pnlToolbar.Height = need;
        }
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
                ClinicMessage.Show($"The username '{dlg.Account.Username}' is already taken. Please choose another.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _service.CreateUser(dlg.Account);
            ClinicMessage.Show($"Account for '{dlg.Account.FullName}' ({dlg.Account.Role}) has been created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;

        if (gridUsers.CurrentRow == null)
        {
            ClinicMessage.Show("Please select an account to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                ClinicMessage.Show($"The username '{dlg.Account.Username}' is already in use by another account.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _service.UpdateUser(dlg.Account);
            ClinicMessage.Show("Account details have been updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_service == null) return;

        if (gridUsers.CurrentRow == null)
        {
            ClinicMessage.Show("Please select an account to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int userId = Convert.ToInt32(gridUsers.CurrentRow.Cells["colId"].Value);
        string username = gridUsers.CurrentRow.Cells["colUsername"].Value?.ToString() ?? "";
        string fullName = gridUsers.CurrentRow.Cells["colFullName"].Value?.ToString() ?? "";

        if (username.Equals("admin", StringComparison.OrdinalIgnoreCase))
        {
            ClinicMessage.Show("The primary 'admin' system account cannot be deleted.", "Action Restricted", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var res = ClinicMessage.Show($"Are you sure you want to delete the account for '{fullName}' (@{username})?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (res == DialogResult.Yes)
        {
            _service.DeleteUser(userId);
            ClinicMessage.Show("Account removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadUsers();
        }
    }
}
