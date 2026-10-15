using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public class TransactionsForm : UserControl
{
    private readonly ClinicService _service;
    private ComboBox cmbMedFilter = null!;
    private DataGridView gridTrans = null!;
    private Button btnRefresh = null!;
    private Label lblCount = null!;

    public TransactionsForm(ClinicService service)
    {
        _service = service;
        InitializeComponent();
        LoadMedicinesAndTransactions();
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
            Text = "Stock Movement & Dispensing Audit Trail",
            Font = AppColors.HeaderFont,
            ForeColor = AppColors.TextMain,
            Location = new Point(0, 4),
            AutoSize = true
        };

        var lblSub = new Label
        {
            Text = "Complete accountability log for restocked medicines and dispensed supplies",
            Font = AppColors.SmallFont,
            ForeColor = AppColors.TextMuted,
            Location = new Point(2, 34),
            AutoSize = true
        };

        lblCount = new Label
        {
            Text = "Total: 0 logs",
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

        // 2. FILTER TOOLBAR PANEL
        var pnlToolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 54,
            BackColor = AppColors.BgMain,
            Padding = new Padding(0, 6, 0, 10)
        };

        var lblFilter = new Label
        {
            Text = "Filter by Medicine:",
            Location = new Point(0, 13),
            AutoSize = true,
            Font = AppColors.BodyBoldFont,
            ForeColor = AppColors.TextMain
        };

        cmbMedFilter = new ComboBox
        {
            Location = new Point(140, 8),
            Size = new Size(320, 32),
            Font = new Font("Segoe UI", 9.5f),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbMedFilter.SelectedIndexChanged += (s, e) => FilterTransactions();

        btnRefresh = new Button
        {
            Text = "🔄 Refresh",
            Location = new Point(475, 7),
            Size = new Size(88, 33)
        };
        AppColors.StyleSecondaryButton(btnRefresh);
        btnRefresh.Click += (s, e) => LoadMedicinesAndTransactions();

        pnlToolbar.Controls.Add(lblFilter);
        pnlToolbar.Controls.Add(cmbMedFilter);
        pnlToolbar.Controls.Add(btnRefresh);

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

        gridTrans = new DataGridView
        {
            Dock = DockStyle.Fill
        };
        AppColors.StyleGrid(gridTrans);
        pnlGridCard.Controls.Add(gridTrans);

        // CRITICAL DOCKING SEQUENCE
        this.Controls.Add(pnlGridCard);
        this.Controls.Add(pnlToolbar);
        this.Controls.Add(pnlHeader);

        pnlHeader.SendToBack();
        pnlToolbar.SendToBack();
        pnlGridCard.BringToFront();

        SetupColumns();
    }

    private void SetupColumns()
    {
        gridTrans.Columns.Clear();
        gridTrans.Columns.Add(new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "Date & Timestamp", FillWeight = 110, MinimumWidth = 100 });
        gridTrans.Columns.Add(new DataGridViewTextBoxColumn { Name = "Medicine", HeaderText = "Medicine Item", FillWeight = 160, MinimumWidth = 140 });
        gridTrans.Columns.Add(new DataGridViewTextBoxColumn { Name = "Type", HeaderText = "Movement Type", FillWeight = 95, MinimumWidth = 85 });
        gridTrans.Columns.Add(new DataGridViewTextBoxColumn { Name = "Qty", HeaderText = "Quantity", FillWeight = 75, MinimumWidth = 65 });
        gridTrans.Columns.Add(new DataGridViewTextBoxColumn { Name = "Balance", HeaderText = "Balance After", FillWeight = 85, MinimumWidth = 75 });
        gridTrans.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ref", HeaderText = "Reference / Visit Code", FillWeight = 120, MinimumWidth = 100 });
        gridTrans.Columns.Add(new DataGridViewTextBoxColumn { Name = "Staff", HeaderText = "Authorized Nurse", FillWeight = 120, MinimumWidth = 100 });
        gridTrans.Columns.Add(new DataGridViewTextBoxColumn { Name = "Notes", HeaderText = "Notes / Batch Details", FillWeight = 150, MinimumWidth = 120 });

        gridTrans.AllowUserToResizeRows = false;
        gridTrans.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        gridTrans.RowTemplate.Height = 50;
    }

    public void LoadMedicinesAndTransactions()
    {
        try
        {
            var meds = _service.GetAllMedicines();
            var items = new System.Collections.Generic.List<object>();
            items.Add(new { Id = 0, DisplayName = "All Medicines" });
            foreach (var m in meds)
            {
                items.Add(new { Id = m.Id, DisplayName = $"{m.BrandName} ({m.GenericName})" });
            }
            cmbMedFilter.DisplayMember = "DisplayName";
            cmbMedFilter.ValueMember = "Id";
            cmbMedFilter.DataSource = items;

            FilterTransactions();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading audit trail: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FilterTransactions()
    {
        try
        {
            int medId = 0;
            if (cmbMedFilter.SelectedValue is int idVal)
                medId = idVal;

            var list = _service.GetStockTransactions(medId > 0 ? medId : null);
            gridTrans.Rows.Clear();

            foreach (var t in list)
            {
                string qtyStr = t.Quantity > 0 ? $"+{t.Quantity}" : t.Quantity.ToString();
                int idx = gridTrans.Rows.Add(
                    t.TransactionDate.ToString("yyyy-MM-dd hh:mm tt"),
                    t.MedicineName,
                    t.TransactionType,
                    qtyStr,
                    t.BalanceAfter,
                    string.IsNullOrWhiteSpace(t.Reference) ? "-" : t.Reference,
                    t.PerformedBy,
                    t.Notes
                );

                if (t.TransactionType == "Restock" || t.TransactionType == "Stock-In")
                {
                    gridTrans.Rows[idx].DefaultCellStyle.ForeColor = AppColors.SuccessText;
                    gridTrans.Rows[idx].DefaultCellStyle.BackColor = AppColors.SuccessLight;
                }
                else if (t.TransactionType == "Dispensed")
                {
                    gridTrans.Rows[idx].DefaultCellStyle.ForeColor = AppColors.PrimaryDark;
                }
            }
            lblCount.Text = $"Total: {list.Count} transaction(s)";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to filter transactions: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
