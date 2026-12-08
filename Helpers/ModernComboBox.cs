using System;
using System.Drawing;
using System.Windows.Forms;

namespace SCMS_WinForms.Helpers;

// A drop-down that is created already styled (see ComboBoxStyler for the look).
// Existing ComboBox controls get the same look through ComboBoxStyler.ApplyAll.
public class ModernComboBox : ComboBox
{
    private const int WM_PAINT = 0x000F;
    private bool _hover;

    public ModernComboBox()
    {
        DropDownStyle = ComboBoxStyle.DropDownList;
        DrawMode = DrawMode.OwnerDrawFixed;
        FlatStyle = FlatStyle.Flat;
        ItemHeight = ComboBoxStyler.ListItemHeight;
        Font = AppColors.BodyFont;
        BackColor = Color.White;
        ForeColor = AppColors.TextMain;
        IntegralHeight = false;
        MaxDropDownItems = 10;
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnDropDownClosed(EventArgs e) { base.OnDropDownClosed(e); Invalidate(); }

    protected override void OnDrawItem(DrawItemEventArgs e) => ComboBoxStyler.DrawItem(this, e);

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg == WM_PAINT && IsHandleCreated && Width > 20 && Height > 20)
        {
            using var g = Graphics.FromHwnd(Handle);
            ComboBoxStyler.PaintBox(this, g, _hover);
        }
    }
}
