using System;
using System.Drawing;
using System.Windows.Forms;
using SCMS_WinForms.Helpers;

namespace SCMS_WinForms.Forms;

public class AboutForm : Form
{
    public AboutForm()
    {
        Text = "About Us";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(800, 620);   // window size: raise these to make it bigger
        BackColor = Color.White;
        Font = new Font("Segoe UI", 10f);

        var title = new Label
        {
            Text = "Clinic Management System",
            Font = new Font("Segoe UI Semibold", 16f, FontStyle.Bold),
            ForeColor = AppColors.Primary,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(0, 22),
            Size = new Size(ClientSize.Width, 40)
        };

        var body = new Label
        {
            Text = "Developed by:\n\n"
                 + "Francis Cayabyab\n"
                 + "Vaughn Maranan\n"
                 + "Marcus Santos\n\n"
                 + "BSIT 3-3\n\n"
                 + "Version 1.0",
            Font = new Font("Segoe UI", 15f),
            TextAlign = ContentAlignment.TopCenter,
            ForeColor = AppColors.TextMain,
            Location = new Point(26, 80),
            Size = new Size(ClientSize.Width - 52, 300)
        };

        var btnClose = new Button
        {
            Text = "Close",
            Size = new Size(100, 36),
            Location = new Point(ClientSize.Width - 124, ClientSize.Height - 56),
            DialogResult = DialogResult.OK
        };
        AppColors.StylePrimaryButton(btnClose);

        Controls.Add(title);
        Controls.Add(body);
        Controls.Add(btnClose);
        AcceptButton = btnClose;
    }
}
