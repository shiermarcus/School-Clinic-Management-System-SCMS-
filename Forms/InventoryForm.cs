using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class InventoryForm : UserControl
{
    private readonly ClinicService _service;
    private bool _isArchivedView = false;

    public InventoryForm(ClinicService service)
    {
        _service = service;
        InitializeComponent();
        ConfigureRuntimeElements();
        LoadMedicines();
    }

    private void ConfigureRuntimeElements()
    {
        lblCount = RoundedLabel.Upgrade(lblCount);   // rounded "Total: N" badge, slightly larger text
        SetupColumns();
        StyleSearchBox();

        bool isStaff = string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase);

        AppColors.StyleGrid(gridMedicines);
        if (!isStaff)
        {
            gridMedicines.DoubleClick += (s, e) => BtnEdit_Click(s, e);
        }
        gridMedicines.CellPainting += GridMedicines_CellPainting;

        // Add "Archived" to the status dropdown
        if (!cmbStatusFilter.Items.Contains("Archived"))
            cmbStatusFilter.Items.Add("Archived");

        if (cmbCategoryFilter.SelectedIndex < 0)
            cmbCategoryFilter.SelectedIndex = 0;
        if (cmbStatusFilter.SelectedIndex < 0)
            cmbStatusFilter.SelectedIndex = 0;

        txtSearch.TextChanged += (s, e) => FilterData();
        cmbCategoryFilter.SelectedIndexChanged += (s, e) => FilterData();
        cmbStatusFilter.SelectedIndexChanged += (s, e) =>
        {
            _isArchivedView = cmbStatusFilter.SelectedItem?.ToString() == "Archived";
            UpdateButtonModes();
            FilterData();
        };

        ApplyRoleRestrictions();
    }

    // Search bar: same size/row as the dropdown, aligned with the table (see SearchBoxStyler)
    private void StyleSearchBox() =>
        SearchBoxStyler.Apply(txtSearch, cmbCategoryFilter, "Search medicine...", pnlGridCard);

    private void ApplyRoleRestrictions()
    {
        bool isStaff = string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase);
        bool isNurse = string.Equals(ClinicSession.CurrentUser?.Role, "Nurse", StringComparison.OrdinalIgnoreCase);
        if (isStaff)
        {
            btnAdd.Visible = false;
            btnEdit.Visible = false;
            btnDelete.Visible = false;
            btnRestock.Visible = false;
        }
        else if (isNurse)
        {
            // Nurse can Add, Edit, and Restock; Archive/Restore is restricted to Doctor (Admin)
            btnDelete.Visible = false;
        }
    }

    /// <summary>Switches Archive/Restore button and hides Restock when viewing archived records.</summary>
    private void UpdateButtonModes()
    {
        bool isStaff = string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase);
        if (isStaff)
        {
            btnAdd.Visible = false;
            btnEdit.Visible = false;
            btnDelete.Visible = false;
            btnRestock.Visible = false;
            return;
        }

        if (_isArchivedView)
        {
            btnDelete.Text = "♻️ Restore";
            btnDelete.BackColor = Color.FromArgb(37, 99, 235);   // blue
            btnEdit.Enabled = false;
            btnRestock.Visible = false;
        }
        else
        {
            btnDelete.Text = "📦 Archive";
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);   // red
            btnEdit.Enabled = true;
            btnRestock.Visible = true;
        }
    }

    private void PnlGridCard_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppColors.CardBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, pnlGridCard.Width - 1, pnlGridCard.Height - 1);
    }

    private void SetupColumns()
    {
        gridMedicines.Columns.Clear();
        gridMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Visible = false });
        gridMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Code", HeaderText = "SKU Code", FillWeight = 85, MinimumWidth = 80 });
        gridMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Brand", HeaderText = "Brand Name", FillWeight = 140, MinimumWidth = 120 });
        gridMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Generic", HeaderText = "Generic & Strength", FillWeight = 160, MinimumWidth = 140 });
        gridMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Category", HeaderText = "Therapeutic Class", FillWeight = 120, MinimumWidth = 100 });
        gridMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Stock", HeaderText = "Stock on Hand", FillWeight = 95, MinimumWidth = 85 });
        gridMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Reorder", HeaderText = "Min. Reorder", FillWeight = 90, MinimumWidth = 80 });
        gridMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Expiry", HeaderText = "Expiration", FillWeight = 95, MinimumWidth = 85 });
        gridMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Location", HeaderText = "Storage Location", FillWeight = 105, MinimumWidth = 90 });
        gridMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Inventory Status", FillWeight = 110, MinimumWidth = 100 });

        gridMedicines.AllowUserToResizeRows = false;
        gridMedicines.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        gridMedicines.RowTemplate.Height = 50;
    }

    private void GridMedicines_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.Graphics != null && e.RowIndex >= 0 && e.ColumnIndex == gridMedicines.Columns["Status"].Index)
        {
            AppColors.PaintRowBackground(gridMedicines, e);   // Keeps the row rounded

            string? status = e.Value?.ToString();
            if (!string.IsNullOrEmpty(status))
            {
                Color bgPill;
                Color textPill;

                if (status == "Archived")
                {
                    bgPill = Color.FromArgb(226, 232, 240);
                    textPill = Color.FromArgb(71, 85, 105);
                }
                else if (status == "Out of Stock" || status == "Expired")
                {
                    bgPill = AppColors.DangerLight;
                    textPill = AppColors.DangerText;
                }
                else if (status == "Low Stock" || status == "Expiring")
                {
                    bgPill = AppColors.WarningLight;
                    textPill = AppColors.WarningText;
                }
                else
                {
                    bgPill = AppColors.SuccessLight;
                    textPill = AppColors.SuccessText;
                }

                int pillW = 100;
                int pillH = 24;
                int pillX = e.CellBounds.X + 6;
                int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillH) / 2;

                using var brush = new SolidBrush(bgPill);
                using var textBrush = new SolidBrush(textPill);
                using var font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // Fully rounded ends
                using var pill = new GraphicsPath();
                pill.AddArc(pillX, pillY, pillH, pillH, 90, 180);
                pill.AddArc(pillX + pillW - pillH, pillY, pillH, pillH, 270, 180);
                pill.CloseFigure();
                e.Graphics.FillPath(brush, pill);

                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(status, font, textBrush, new RectangleF(pillX, pillY, pillW, pillH), sf);
            }
            e.Handled = true;
        }
    }

    public void LoadMedicines()
    {
        FilterData();
    }

    private void FilterData()
    {
        string search = txtSearch.Text.Trim();
        string cat = cmbCategoryFilter.SelectedItem?.ToString() ?? "All Categories";
        string stat = cmbStatusFilter.SelectedItem?.ToString() ?? "All Status";

        bool archivedOnly = stat == "Archived";

        try
        {
            var list = _service.GetAllMedicines(
                category: cat == "All Categories" ? null : cat,
                search: string.IsNullOrWhiteSpace(search) ? null : search,
                archivedOnly: archivedOnly
            );

            if (!archivedOnly && stat != "All Status")
            {
                list = list.Where(m =>
                {
                    bool hasExp = DateTime.TryParse(m.ExpiryDate, out var expDate);
                    bool isExp = hasExp && expDate.Date < DateTime.Today;
                    bool isNearExp = hasExp && !isExp && (expDate.Date - DateTime.Today).TotalDays <= 14;
                    bool isOut = m.CurrentStock <= 0;
                    bool isLow = m.CurrentStock <= m.ReorderLevel && m.CurrentStock > 0;

                    return stat switch
                    {
                        "Out of Stock" => isOut,
                        "Low Stock" => isLow,
                        "In Stock" => !isOut && !isLow,
                        "Expiring" => isNearExp,
                        "Expired" => isExp,
                        _ => true
                    };
                }).ToList();
            }

            ApplyListToGrid(list);
        }
        catch (Exception ex)
        {
            ClinicMessage.Show($"Error filtering medicines: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyListToGrid(System.Collections.Generic.List<Medicine> list)
    {
        gridMedicines.Rows.Clear();
        foreach (var m in list)
        {
            string statusStr;
            if (m.IsArchived)
            {
                statusStr = "Archived";
            }
            else
            {
                statusStr = "In Stock";
                bool hasExpiry = DateTime.TryParse(m.ExpiryDate, out var exp);
                bool isExpired = hasExpiry && exp.Date < DateTime.Today;
                bool isExpiring = hasExpiry && !isExpired && (exp.Date - DateTime.Today).TotalDays <= 14;
                bool isOut = m.CurrentStock <= 0;
                bool isLow = m.CurrentStock <= m.ReorderLevel && m.CurrentStock > 0;

                if (isExpired) statusStr = "Expired";
                else if (isOut) statusStr = "Out of Stock";
                else if (isExpiring) statusStr = "Expiring";
                else if (isLow) statusStr = "Low Stock";
            }

            int idx = gridMedicines.Rows.Add(
                m.Id,
                m.ItemCode,
                m.BrandName,
                $"{m.GenericName} ({m.Dosage})",
                m.Category,
                $"{m.CurrentStock} {m.Unit}",
                $"{m.ReorderLevel} {m.Unit}",
                m.ExpiryDate,
                m.StorageLocation,
                statusStr
            );
            gridMedicines.Rows[idx].Tag = m;
        }
        lblCount.Text = $"Total: {list.Count} medicine(s)";
    }

    private Medicine? GetSelectedMedicine()
    {
        if (gridMedicines.SelectedRows.Count == 0) return null;
        return gridMedicines.SelectedRows[0].Tag as Medicine;
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            ClinicMessage.Show("Staff accounts do not have permission to add medicines.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dlg = new MedicineDetailForm(_service);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadMedicines();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            ClinicMessage.Show("Staff accounts do not have permission to edit medicines.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selected = GetSelectedMedicine();
        if (selected == null)
        {
            ClinicMessage.Show("Please select a medicine from the list to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new MedicineDetailForm(_service, selected);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadMedicines();
        }
    }

    private void BtnRestock_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedMedicine();
        if (selected == null)
        {
            ClinicMessage.Show("Please select a medicine from the list to restock.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new RestockForm(_service, selected);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadMedicines();
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (string.Equals(ClinicSession.CurrentUser?.Role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            ClinicMessage.Show("Staff accounts do not have permission to archive or delete medicines.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var selected = GetSelectedMedicine();

        // -- RESTORE mode --
        if (_isArchivedView)
        {
            if (selected == null)
            {
                ClinicMessage.Show("Please select an archived medicine to restore.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var res = ClinicMessage.Show(
                $"Restore '{selected.BrandName}' ({selected.GenericName}) back to active inventory?",
                "Confirm Restore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                try
                {
                    _service.RestoreMedicine(selected.Id);
                    FilterData();   // stay in archived view, item disappears
                }
                catch (Exception ex)
                {
                    ClinicMessage.Show($"Failed to restore medicine: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return;
        }

        // -- ARCHIVE mode --
        if (selected == null)
        {
            ClinicMessage.Show("Please select a medicine to archive.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = ClinicMessage.Show(
            $"Archive '{selected.BrandName}' ({selected.GenericName})?\n\nIt will be hidden from the active inventory but can be restored later via the 'Archived' filter.",
            "Confirm Archive",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm == DialogResult.Yes)
        {
            try
            {
                _service.ArchiveMedicine(selected.Id);
                FilterData();
            }
            catch (Exception ex)
            {
                ClinicMessage.Show($"Failed to archive medicine: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
