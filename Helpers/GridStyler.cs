using System;
using System.Drawing;
using System.Windows.Forms;

namespace SCMS_WinForms.Helpers;

public static class GridStyler
{
    public static void Apply(DataGridView g)
    {
        // Style B. Change these five colors to switch styles.
        Color header = ColorTranslator.FromHtml("#0F766E");
        Color headerText = Color.White;
        Color alternate = ColorTranslator.FromHtml("#F0FDFA");
        Color selected = ColorTranslator.FromHtml("#CCFBF1");
        Color line = ColorTranslator.FromHtml("#D5EDE9");
        Color text = ColorTranslator.FromHtml("#1E293B");

        g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Color.White;
        g.GridColor = line;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.RowHeadersVisible = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AllowUserToResizeRows = false;

        // Header
        g.EnableHeadersVisualStyles = false;   // Required for custom header colors
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 44;
        g.ColumnHeadersDefaultCellStyle.BackColor = header;
        g.ColumnHeadersDefaultCellStyle.ForeColor = headerText;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = header;   // Stops the blue header cell
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = headerText;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

        // Rows
        g.RowTemplate.Height = 42;
        foreach (DataGridViewRow row in g.Rows) row.Height = 42;
        g.DefaultCellStyle.BackColor = Color.White;
        g.DefaultCellStyle.ForeColor = text;
        g.DefaultCellStyle.SelectionBackColor = selected;
        g.DefaultCellStyle.SelectionForeColor = text;
        g.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
        g.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
        g.AlternatingRowsDefaultCellStyle.BackColor = alternate;
    }
}