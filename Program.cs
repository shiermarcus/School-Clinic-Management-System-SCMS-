using System;
using System.Windows.Forms;
using SCMS_WinForms.Data;
using SCMS_WinForms.Forms;
using SCMS_WinForms.Models;
using SCMS_WinForms.Services;

namespace SCMS_WinForms;

static class Program
{
    /// <summary>
    ///  The main entry point for the Windows Forms application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var db = new ClinicDatabase();
        var service = new ClinicService(db);

        using var login = new LoginForm(service);
        if (login.ShowDialog() == DialogResult.OK && login.CurrentUser != null)
        {
            ClinicSession.CurrentUser = login.CurrentUser;
            Application.Run(new MainForm(db, service, login.CurrentUser));
        }
    }    
}

