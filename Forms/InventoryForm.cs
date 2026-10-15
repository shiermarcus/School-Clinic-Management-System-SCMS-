using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class InventoryForm : UserControl
{
    private readonly ClinicService _service;
    private TextBox txtSearch = null!;
    private ComboBox cmbCategoryFilter = null!;
    private ComboBox cmbStatusFilter = null!;
    private DataGridView gridMedicines = null!;
    private Button btnAdd = null!;
    private Button btnEdit = null!;
    private Button btnRestock = null!;
    private Button btnDelete = null!;
    private Button btnRefresh = null!;
    private Label lblCount = null!;

    public InventoryForm(ClinicService service)
    {
        _service = service;
        InitializeComponent();
        LoadMedicines();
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
            Text = "Pharmacy & Medical Supplies Inventory",
            Font = AppColors.HeaderFont,
            ForeColor = AppColors.TextMain,
            Location = new Point(0, 4),
            AutoSize = true
        };

        var lblSub = new Label
        {
            Text = "Monitor stock quantities, reorder levels, and expiration dates",
            Font = AppColors.SmallFont,
            ForeColor = AppColors.TextMuted,
            Location = new Point(2, 34),
            AutoSize = true
        };

        lblCount = new Label
        {
            Text = "Total: 0 medicines",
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

        // 2. ACTION & FILTER TOOLBAR PANEL
        var pnlToolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 54,
            BackColor = AppColors.BgMain,
            Padding = new Padding(0, 6, 0, 10)
        };

        // Left Filters (Search, Category, Status, Refresh)
        txtSearch = new TextBox
        {
            Location = new Point(0, 8),
            Size = new Size(180, 32),
            Font = new Font("Segoe UI", 10f),
            PlaceholderText = "🔍  Search SKU, name..."
        };
        txtSearch.TextChanged += (s, e) => FilterData();

        cmbCategoryFilter = new ComboBox
        {
            Location = new Point(190, 8),
            Size = new Size(155, 32),
            Font = new Font("Segoe UI", 9.5f),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbCategoryFilter.Items.AddRange(new object[] { "All Categories", "Analgesic/Antipyretic", "Antihistamine", "Antacid", "Antispasmodic", "First Aid/Antiseptic", "Ointment", "Electrolytes", "Others" });
        cmbCategoryFilter.SelectedIndex = 0;
        cmbCategoryFilter.SelectedIndexChanged += (s, e) => FilterData();

        cmbStatusFilter = new ComboBox
        {
            Location = new Point(355, 8),
            Size = new Size(125, 32),
            Font = new Font("Segoe UI", 9.5f),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbStatusFilter.Items.AddRange(new object[] { "All Status", "In Stock", "Low Stock", "Out of Stock", "Expiring", "Expired" });
        cmbStatusFilter.SelectedIndex = 0;
        cmbStatusFilter.SelectedIndexChanged += (s, e) => FilterData();

        btnRefresh = new Button
        {
            Text = "🔄 Refresh",
            Location = new Point(480, 7),
            Size = new Size(88, 33)
        };
        AppColors.StyleSecondaryButton(btnRefresh);
        btnRefresh.Click += (s, e) => LoadMedicines();

        pnlToolbar.Controls.Add(txtSearch);
        pnlToolbar.Controls.Add(cmbCategoryFilter);
        pnlToolbar.Controls.Add(cmbStatusFilter);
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

        btnEdit = new Button { Text = "✏️ Edit", Size = new Size(80, 33), Margin = new Padding(4, 7, 0, 0) };
        AppColors.StyleSecondaryButton(btnEdit);
        btnEdit.Click += BtnEdit_Click;

        btnRestock = new Button { Text = "📦 Restock", Size = new Size(100, 33), Margin = new Padding(4, 7, 0, 0) };
        AppColors.StyleSuccessButton(btnRestock);
        btnRestock.Click += BtnRestock_Click;

        btnAdd = new Button { Text = "➕ Add Medicine", Size = new Size(140, 33), Margin = new Padding(4, 7, 0, 0) };
        AppColors.StylePrimaryButton(btnAdd);
        btnAdd.Click += BtnAdd_Click;

        pnlActionsRight.Controls.Add(btnDelete);
        pnlActionsRight.Controls.Add(btnEdit);
        pnlActionsRight.Controls.Add(btnRestock);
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

        gridMedicines = new DataGridView
        {
            Dock = DockStyle.Fill
        };
        AppColors.StyleGrid(gridMedicines);
        gridMedicines.DoubleClick += (s, e) => BtnEdit_Click(s, e);
        gridMedicines.CellPainting += GridMedicines_CellPainting;

        pnlGridCard.Controls.Add(gridMedicines);

        // CRITICAL DOCKING SEQUENCE:
        // Top panels must be added and sent to back in natural top-down order
        this.Controls.Add(pnlGridCard); // Fill
        this.Controls.Add(pnlToolbar);  // Top
        this.Controls.Add(pnlHeader);   // Top

        pnlHeader.SendToBack();
        pnlToolbar.SendToBack();
        pnlGridCard.BringToFront();

        SetupColumns();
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

    // Custom badge painting for status column
    private void GridMedicines_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.Graphics != null && e.RowIndex >= 0 && e.ColumnIndex == gridMedicines.Columns["Status"].Index)
        {
            e.PaintBackground(e.CellBounds, true);

            string? status = e.Value?.ToString();
            if (!string.IsNullOrEmpty(status))
            {
                Color bgPill;
                Color textPill;

                if (status == "Out of Stock" || status == "Expired")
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
                e.Graphics.FillRectangle(brush, pillX, pillY, pillW, pillH);

                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(status, font, textBrush, new RectangleF(pillX, pillY, pillW, pillH), sf);
            }
            e.Handled = true;
        }
    }

    public void LoadMedicines()
    {
        try
        {
            var meds = _service.GetAllMedicines();
            ApplyListToGrid(meds);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading medicines: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FilterData()
    {
        string search = txtSearch.Text.Trim();
        if (search.StartsWith("🔍")) search = search.Replace("🔍", "").Trim();
        string cat = cmbCategoryFilter.SelectedItem?.ToString() ?? "All Categories";
        string status = cmbStatusFilter.SelectedItem?.ToString() ?? "All Status";

        var list = _service.GetAllMedicines(
            search: string.IsNullOrWhiteSpace(search) ? null : search,
            category: cat == "All Categories" ? null : cat
        );

        if (status == "Low Stock")
            list = list.Where(m => m.CurrentStock <= m.ReorderLevel && m.CurrentStock > 0).ToList();
        else if (status == "Out of Stock")
            list = list.Where(m => m.CurrentStock <= 0).ToList();
        else if (status == "In Stock")
            list = list.Where(m => m.CurrentStock > m.ReorderLevel).ToList();
        else if (status == "Expired")
            list = list.Where(m => DateTime.TryParse(m.ExpiryDate, out var exp) && exp.Date < DateTime.Today).ToList();
        else if (status == "Expiring")
            list = list.Where(m => DateTime.TryParse(m.ExpiryDate, out var exp) && exp.Date >= DateTime.Today && (exp.Date - DateTime.Today).TotalDays <= 14).ToList();

        ApplyListToGrid(list);
    }

    private void ApplyListToGrid(System.Collections.Generic.List<Medicine> list)
    {
        gridMedicines.Rows.Clear();
        foreach (var m in list)
        {
            string statusStr = "In Stock";
            bool hasExpiry = DateTime.TryParse(m.ExpiryDate, out var exp);
            bool isExpired  = hasExpiry && exp.Date < DateTime.Today;
            bool isExpiring = hasExpiry && !isExpired && (exp.Date - DateTime.Today).TotalDays <= 14;
            bool isOut  = m.CurrentStock <= 0;
            bool isLow  = m.CurrentStock <= m.ReorderLevel && m.CurrentStock > 0;

            if (isExpired)  statusStr = "Expired";
            else if (isOut) statusStr = "Out of Stock";
            else if (isExpiring) statusStr = "Expiring";
            else if (isLow) statusStr = "Low Stock";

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
        using var dlg = new MedicineDetailForm(_service);
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            LoadMedicines();
        }
    }

    private void BtnEdit_Click(object? sender, EventArgs e)
    {
        var selected = GetSelectedMedicine();
        if (selected == null)
        {
            MessageBox.Show("Please select a medicine from the list to edit.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            MessageBox.Show("Please select a medicine from the list to restock.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        var selected = GetSelectedMedicine();
        if (selected == null)
        {
            MessageBox.Show("Please select a medicine to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var res = MessageBox.Show(
            $"Are you sure you want to delete '{selected.BrandName}' ({selected.GenericName})?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (res == DialogResult.Yes)
        {
            try
            {
                _service.DeleteMedicine(selected.Id);
                LoadMedicines();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete medicine: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

