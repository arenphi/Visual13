using System;
using System.Windows.Forms;
using TugasPertemuan13.Forms;

namespace TugasPertemuan13
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmMain());
        }
    }
}
