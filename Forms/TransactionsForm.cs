using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms.Forms;

public partial class TransactionsForm : UserControl
{
    private readonly ClinicService _service;
    private TextBox? _txtSearch;

    public TransactionsForm(ClinicService service)
    {
        _service = service;
        InitializeComponent();
        ConfigureRuntimeElements();
        LoadMedicinesAndTransactions();
    }

    private void ConfigureRuntimeElements()
    {
        lblCount = RoundedLabel.Upgrade(lblCount);   // rounded "Total: N" badge, slightly larger text
        AppColors.StyleGrid(gridTrans);
        SetupColumns();
        UpgradeMedicineFilter();
        AddSearchBox();
        cmbMedFilter.SelectedIndexChanged += (s, e) => FilterTransactions();
    }

    // Swaps the plain drop-down for the rounded one and lines it up with the table's edge
    private void UpgradeMedicineFilter()
    {
        var old = cmbMedFilter;
        var parent = old.Parent;
        if (parent == null) return;

        var modern = new ModernComboBox
        {
            Name = old.Name,
            Anchor = old.Anchor,
            TabIndex = old.TabIndex,
            Location = old.Location,
            Width = Math.Max(old.Width, 300)
        };

        int index = parent.Controls.GetChildIndex(old);
        parent.Controls.Add(modern);
        parent.Controls.SetChildIndex(modern, index);
        parent.Controls.Remove(old);
        old.Dispose();
        cmbMedFilter = modern;

        // Move toward the table's left edge
        if (ReferenceEquals(parent, pnlGridCard.Parent))
            modern.Left = pnlGridCard.Left;
        else
            modern.Left = Math.Max(0, modern.Left - 16);

        modern.DropDownWidth = Math.Max(modern.Width, 360);
    }

    // Adds the search bar (same look, size and row as the dropdown; see SearchBoxStyler)
    private void AddSearchBox()
    {
        Control? parent = cmbMedFilter.Parent;
        if (parent == null) return;

        _txtSearch = new TextBox();
        parent.Controls.Add(_txtSearch);
        SearchBoxStyler.Apply(_txtSearch, cmbMedFilter, "Search stock audit...", pnlGridCard, removeOldIcons: false);
        _txtSearch.TextChanged += (s, e) => FilterTransactions();
    }

    private void PnlGridCard_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(AppColors.CardBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, pnlGridCard.Width - 1, pnlGridCard.Height - 1);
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
            ClinicMessage.Show($"Error loading audit trail: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            // Text search across the visible columns
            string q = _txtSearch?.Text.Trim() ?? string.Empty;
            if (q.Length > 0)
            {
                list = list.Where(t =>
                    Contains(t.TransactionDate.ToString("yyyy-MM-dd hh:mm tt"), q) ||
                    Contains(t.MedicineName, q) ||
                    Contains(t.TransactionType, q) ||
                    Contains(t.Quantity.ToString(), q) ||
                    Contains(t.BalanceAfter.ToString(), q) ||
                    Contains(t.Reference, q) ||
                    Contains(t.PerformedBy, q) ||
                    Contains(t.Notes, q)).ToList();
            }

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
            ClinicMessage.Show($"Failed to filter transactions: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static bool Contains(string? value, string query) =>
        value != null && value.Contains(query, StringComparison.OrdinalIgnoreCase);
}
